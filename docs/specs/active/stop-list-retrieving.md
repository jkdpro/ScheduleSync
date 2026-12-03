# Stop List Retrieving functionality

## General objective

Read and store locally the stop list from the Tristar API.

## [DONE] Iteration 1

### Requirements

1.1 [DONE]Create a simple testing window to display button "Pobierz przystanki" (English: "Retrieve stops") which would be accessible from the main form.
1.2 [DONE]Create infrastructure code to retrieve the stop list from the Tristar API to relevant POCO model classes.
1.3 [DONE]Provide a simple display of the retrieved stop list in the testing window, e.g. in a ListBox or DataGridView.

### Clarifications

#### Questions

- Q.1.1 [SOLVED] Should Iteration 1 keep the retrieved stops in memory only, with database persistence deferred? The general objective says to store the list locally, but the iteration requirements only specify retrieval into POCOs and display.
	- *Answer:* Yes. Keep the retrieved stops in memory only; defer database persistence to a later iteration.
- Q.1.2 [SOLVED] Which stop fields are required in the POCO and display, and should the API's complete stop list be retrieved without filtering?
	- *Answer:* Design POCOs to mirror the API response structure 1:1, with no filtering.
- Q.1.3 [SOLVED] Which Tristar endpoint and request details should be used, and are authentication, pagination, or query parameters required?
	- *Answer:* Derive the endpoint and request details from the API documentation, and verify against the API if useful. No authentication is required.
- Q.1.4 [SOLVED] Should the testing window be opened through a new button on the main form, or through another existing navigation control?
	- *Answer:* Add a new button to the main form; rename Form1 to MainForm.
- Q.1.5 [SOLVED] What behavior should users see while retrieval is in progress or when the API request fails?
	- *Answer:* Initially, show progress such as "Wysłano zapytanie do [URL]" and display responses, statuses, and errors in Polish in a memo or similar control. Refine the details through follow-up chat and code changes.
- Q.1.6 [SOLVED] What is the correct unauthenticated request URL for retrieving the stops collection?
	- *Answer:* The local PDF lists `http://api.zdiz.gdynia.pl/pt/stops` on page 12. Its HTTPS equivalent returned the public JSON array without authentication. See the [endpoint findings](../../resources/tristar/stop-list-endpoint-findings.md).

#### Remarks

- R.1.1 [SOLVED] The API resource index link has been corrected to point to the downloaded Tristar API PDF, as confirmed by the user.
- R.1.2 [SOLVED] The provisional endpoint `https://api.zdiz.gdynia.pl/gtfs/stops` returns HTTP 401. The documented public endpoint is `/pt/stops`, but the application still uses the provisional URL and its model does not match the observed JSON. Stop retrieval through the application remains unverified.
	- *Update* : The provisional endpoint has been replaced with the documented public endpoint, and the model has been updated to match the observed JSON. Stop retrieval through the application has been verified.

## Iteration 2

### Requirements

2.1 Design POCO entities for EF code-first as per following design:
	- table Stops
	  - for properties list and types base on TristarDtoStop.cs, changes described below
	  - persist `StopName` as a trimmed string with a maximum length of 100 characters
	  - exclude all properties that are always null in the observed JSON response
	  - exclude also timezone
	  - exclude ZoneId as zones will be stored in new table TarifZones and assigned to Stops via StopGroup
	  - add a new property StopGroupId being a foreign key to the StopGroups table
	- table StopGroups
	  - int InternalId being a primary key ('internal' denotes that this id is generated locally in contrast to ids retrieved from the API)
	  - string StopGroupName being a stop name with the final space and two-digit suffix removed, e.g. "Gdynia Dworzec Główny PKP 01" becomes "Gdynia Dworzec Główny PKP"
	  - TarifZoneInternalId being a foreign key to the TarifZones table
	  - there should be a unique constraint on (StopGroupName, TarifZoneInternalId) 
	- table TarifZones
	  - int InternalId being a primary key ('internal' denotes that this id is generated locally in contrast to ids retrieved from the API)
	  - string TarifZoneName being a name of the zone, e.g. "Gdynia", "Rumia", "Sopot"
	    - this field should be unique
	- each of the tables should also have
	  - property Status allowing for now two values ACTV,INAC for soft deletions
	  - property UpdatedAt being a timestamp of the last update
2.2 Implement a method to retrieve the stop list from the Tristar API and store it in the local database
	- Stops table should be synced with the API response basing on stopId being a primary key;
	  - records can be added, columns other than PK can be updated, and records can be soft-deleted or reactivated based on the API response
	  - new records in StopGroups and TarifZones should be added as needed (or reactivated if they were soft-deleted)
	- after syncing Stops and creating StopGroups and TarifZones, soft-delete StopGroups that are not referenced by any active Stop and TarifZones that are not referenced by any active StopGroup; retain inactive Stops and preserve historical records
2.3 Create EF infrastructure to save the entities in SQL Server database
	- add saving the entities to the workflow deployed in the test window.

### Clarifications

#### Questions

- Q.2.1 [SOLVED] Does "EF data-first" mean database-first (an existing SQL Server schema is the source of truth) or Code First (EF entities define the schema)? The repository's current development requirement specifies EF6 Code First. If Code First, should the initial database and later schema changes use EF6 migrations, and should the application create/update the database automatically or require a separate deployment step?
  - *answer*: I meant code-first (already changed); for now the database should be created automatically by the application, but later we can add migrations and a separate deployment step if needed. Database creation and schema validation happen at application startup, separately from synchronization. If initialization fails, display an error and exit rather than continuing with an unavailable or incompatible database.
- Q.2.2 [SOLVED] What SQL Server instance/database and authentication should development use?
  - *answer*: For development, use `localhost\SQLEXPRESS`, Windows integrated authentication, and database `ScheduleSync`. Add a TODO for non-development configuration under Q.2.14.
- Q.2.3 [SOLVED] Should `TarifZones` represent the API's `zoneId` municipality values as-is, despite its name suggesting fare zones? The Tristar PDF describes municipalities; GTFS describes fare zones. See the [API findings](../../resources/tristar/stop-list-endpoint-findings.md#potential-stop-relationships).
  - *answer*: it is fine from business logic point of view, as some fare regulations depend on municipality; keep as it is;
- Q.2.4 [SOLVED] How should stop groups be identified when the same derived name occurs in different municipalities? A group has only one zone, but the live response includes such collisions. Should uniqueness and lookup use `(zone, group name)` instead of group name alone, or is another rule intended? How should name matching handle case, accents, and whitespace consistently with SQL Server uniqueness?
  - *answer*: I have updated uniqueness constraint for StopGroups to be on (StopGroupName, TarifZoneInternalId) instead of StopGroupName alone; for name matching, use case-insensitive and trim whitespace from both ends of the name; comparisions should be accent-sensitive
- Q.2.5 [SOLVED] What exact group-name derivation rule is intended? Should only the final space and two-digit suffix be removed, and what should happen for missing or too-short names?
  - *answer*: Remove only the final space and two-digit suffix; if the name is missing or too short, fail the sync and log an error. Handling a nonempty name without the required suffix is tracked in Q.2.12; regrouping and group IDs are tracked in Q.2.13.
- Q.2.6 [SOLVED] What are the nullability, length, and validation rules for the stop properties to be persisted under requirement 2.1? Properties that are always null or empty in the live API response are excluded from persistence; `StopTimezone` and `ZoneId` are also excluded as specified in 2.1.
  - *answer*: The property-by-property requirements below provide the inferred `Stops` fields and their persistence, nullability, length, and validation rules. Follow-up processing questions are tracked separately in Q.2.18 and Q.2.19.
  - **Property-by-property clarifications:** The inferred `Stops` fields are `StopId`, `StopCode`, `StopName`, `StopLatitude`, `StopLongitude`, `StopGroupId`, `Status`, and `UpdatedAt`. `ZoneId` is used to find/create the related `TarifZone`, not stored on `Stops`. Do not persist `StopDescription` (`stopDesc`), which is always an empty string, nor `StopUrl`, `LocationType`, `ParentStation`, `WheelchairBoarding`, or `TicketZoneBorder`, which are always null in the observed JSON. `OnDemand` is absent and is not persisted. `StopTimezone` is explicitly excluded. These persistence exclusions do not require removing fields from the API DTO.

	| DTO property / derived column | Inferred treatment | Question | Clarification |
	| --- | --- | --- | --- |
	| `StopId` | Non-generated primary key. | Must IDs be positive; should missing, duplicate, non-integer, or out-of-range IDs fail the snapshot? | Yes to all. |
	| `StopCode` | Nullable string, max length 20; preserve as received, without trimming or other string normalization. | — | Values longer than 20 characters become null; add a warning or TODO for warning support. Q.2.19. |
	| `StopName` | Required string, max length 100; trim whitespace; derive group name using Q.2.12. | — | Truncate overlength values with a warning; do not reject the snapshot. Processing order is tracked in Q.2.19. |
	| `StopLatitude` (`stopLat`) | Nullable `double`; absent/null values are permitted. | — | Malformed or out-of-range values become null; add a warning or TODO for warning support. Q.2.20. |
	| `StopLongitude` (`stopLon`) | Nullable `double`; absent/null values are permitted. | — | Malformed or out-of-range values become null; add a warning or TODO for warning support. Q.2.20. |
	| `ZoneId` | Do not store on `Stops`; use it to identify `TarifZone`. Trim before processing; comparisons are case-insensitive and accent-sensitive. | — | `TarifZoneName` max length 50; truncate overlong values with a warning, do not reject the snapshot. Canonical casing is tracked in Q.2.18. |
	| `StopGroupId` | Required FK to `StopGroups.InternalId`, including on inactive stops. | — | Mandatory; a group becomes inactive when all of its stops are inactive. |
	| `Status`, `UpdatedAt` | Required on all three tables. Status is literal `ACTV`/`INAC`; update timestamp on create or persisted-value/status change, to millisecond precision. | Which machine's local time supplies the timestamp? | Use SQL Server local time. |

	`StopGroupName` has the same maximum length as `StopName` (100). Truncate overlong values with a warning rather than rejecting the snapshot.
  - *answer*: `StopGroupName` as `StopName`, `TarifZoneName` 50, truncate overlong values and log a warning (or add TODO in code if no infrastructure), do not reject the snapshot.
- Q.2.7 [SOLVED] How should the sync handle empty API lists, missing/duplicate/invalid `stopId`, missing group names or `zoneId`, and conflicting data for a group? Should it reject the entire snapshot before changing the database? `StopId` currently defaults to zero when absent, so validation may require changes at deserialization.
  - *answer* : if the API returns an empty list, do not change the database; if there are missing/duplicate/invalid stopId, missing group names or zoneId, or conflicting data for a group, reject the entire snapshot before changing the database; validation should be done at deserialization and any invalid data should be logged and cause the sync to fail. Per Q.2.6, malformed or out-of-range coordinates are stored as null rather than invalidating the snapshot.
- Q.2.8 [SOLVED] Does "no longer referenced" mean no *active* stops reference a group, and no *active* groups reference a zone? Inactive stops must retain their group FK. Should groups and zones be reactivated when active stops reference them, and should sync preserve historical records indefinitely?
  - *answer*: yes, "no longer referenced" means no active stops reference a group, and no active groups reference a zone; inactive stops must retain their group FK; groups and zones should be reactivated when active stops reference them; sync should preserve historical records indefinitely
- Q.2.9 [SOLVED] Should `UpdatedAt` change only when persisted values or status change, or on every successful sync? What time standard and precision should be used? Should `Status` be persisted as literal `ACTV`/`INAC`, and are status and timestamps required for all records?
  - *answer*: UpdatedAt should change when record created or when persisted values or status change; use local time with precision to miliseconds; Status should be persisted as literal ACTV/INAC; status and timestamps are required for all records. Q.2.6 clarifies that use SQL Server local time.
- Q.2.10 [SOLVED] Should one sync be atomic across all three tables, with no changes committed on API, validation, or database failure? How should simultaneous sync requests be prevented or resolved, including requests from multiple application instances?
  - *answer*: One sync should be atomic across all three tables, with no changes committed on API, validation, or database failure. Prevent concurrent syncs across application instances; a request while another sync is in progress should return an error indicating a sync is already in progress. The lock need not cover API retrieval or validation for now (Q.2.16); a failed or crashed process must release it automatically.
- Q.2.11 [SOLVED] Should the retrieval workflow support choosing whether to save, and what should the test window display?
    - *answer*: Add a `bool` parameter to the retrieval method. Q.2.15 specifies a checkbox to select it, persisted records in the grid, and Polish progress, counts, and errors in the existing memo.
- Q.2.12 [SOLVED] For a nonempty stop name that does not end in a space and exactly two digits, should the whole snapshot fail, or should the name be retained unchanged? Should surrounding whitespace be trimmed before checking the suffix, and what if removing it leaves an empty group name? Is the intended example `Gdynia Dworzec Główny PKP 01` -> `Gdynia Dworzec Główny PKP`?
	- The intended example is confirmed, stop names are trimmed before processing, and missing, too-short, or nonempty names without the required suffix fail validation and are logged. A name consisting only of the suffix (for example, ` 01`) also fails because it produces an empty `StopGroupName`. Validation failure rejects the snapshot before database changes.
- Q.2.13 [SOLVED] When a stop changes group or municipality, how should old and destination groups be handled? Can groups be renamed?
	- *answer*: Groups are not renamed; they can only be created and soft-deleted. Unused groups are soft-deleted as specified in requirement 2.2. The old group remains active while any active stop references it, and an inactive group is reactivated when active stops reference it (Q.2.8). If the destination derived name/zone already has a group, reuse/reactivate it rather than creating a new `InternalId`. Matching is case-insensitive and accent-sensitive, using Polish culture (`pl-PL`) in application code and the explicit SQL Server collation `Polish_100_CI_AS` for the relevant name columns and unique constraints rather than relying on the database default. Keep the existing persisted spelling when reusing an existing group or zone; use the first trimmed API spelling in the snapshot only when creating a new group or zone.
- Q.2.14 [SOLVED] How should non-development database configuration and an incompatible existing `ScheduleSync` database be handled?
	- *answer*: Add a TODO in code for non-development configuration. For now use `localhost\SQLEXPRESS` with Windows integrated authentication. If `ScheduleSync` already exists but does not match, propose a schema migration for explicit approval; do not apply it automatically. This includes databases using the former `Latin1_General_100_CI_AS` name collation. At the current project stage, a potentially destructive or data-loss migration is acceptable, but add a TODO to handle this more safely in the future, for example by prompting the user to terminate the migration.
- Q.2.15 [SOLVED] How should the test window choose the save flag, and what should it display after retrieval/save outcomes?
	- *answer*: Add a `bool` parameter to the retrieval method and a checkbox in the test window to select its value. When saving is disabled, still retrieve and validate the API snapshot but leave the database unchanged. After success or failure, show persisted records in the grid and Polish progress, counts, and errors in the existing memo. If the database cannot be read, show an error indicating that it could not be read.
- Q.2.16 [SOLVED] Must the sync lock cover all application instances sharing the same database? Should it include API retrieval and validation, and should a failed or crashed process release the lock automatically?
    - *answer*: The lock must coordinate all application instances sharing the database. It need not cover API retrieval or validation for now; add a TODO in code. A failed or crashed process must release the lock automatically.
- Q.2.17 [SOLVED] What should happen for an empty API response, and how should the UI report it?
    - *answer*: Do not sync an empty API response; add a TODO in code for a warning/error message. The database must remain unchanged, including when saving is disabled.
- Q.2.18 [SOLVED] Which casing should be stored when source group or zone names compare equal under the case-insensitive, accent-sensitive matching rule but differ in case or surrounding whitespace?
	- Q.2.6 confirms trimming before processing `ZoneId` and case-insensitive, accent-sensitive comparisons. Trim values before matching. When a name matches an existing group or zone, retain its existing persisted spelling; do not rename the record. When creating a new group or zone, use the first trimmed spelling encountered in the API snapshot. If later values in the same snapshot compare equal but differ in casing, retain that first spelling and log a warning (or add a TODO if warning infrastructure is unavailable).
- Q.2.19 [SOLVED] How should overlength stop values be handled, and in what order should stop-group names be derived?
	- *answer*: Set `StopCode` to null when it exceeds 20 characters; add a TODO for warning support. Do not reject the snapshot for overlength values. For a `StopName` over 100 characters that ends in the required space and two-digit suffix, retain the final three characters, truncate the preceding part to 97 characters, and append the suffix to produce the 100-character stored name. Derive and validate `StopGroupName` from that truncated `StopName`. Truncate overlength `StopGroupName` and `TarifZoneName` values to their respective column limits and log a warning (or add a TODO if warning infrastructure is unavailable). Handling a name without the required suffix remains tracked in Q.2.12.
- Q.2.20 [SOLVED] How should malformed or geographically out-of-range coordinates be handled?
    - *answer*: Store null for malformed or out-of-range coordinate values; add a TODO for warning support.
- Q.2.21 [SOLVED] If truncating a `StopGroupName` or `TarifZoneName` to its column limit makes two distinct source values identical under the case-insensitive, accent-sensitive unique comparison, how should sync proceed?
    - *answer*: Treat `StopGroupName` values that are identical after truncation and comparison, within the same tariff zone, as the same group; treat identical `TarifZoneName` values as the same zone. Add a TODO for warning support.

#### Remarks

- R.2.1 [SOLVED] EF6.5.1 and the development SQL Server connection configuration have been added for Iteration 2. The application creates the Code First database if needed and validates its schema at startup; it does not automatically migrate an existing incompatible database. If initialization fails after database creation, the database may need manual investigation before a later startup.
- R.2.2 [SOLVED] In the 2026-12-01 live snapshot, all 1,151 stop names ended in a space and two digits, but eight names derived by removing those three characters had more than one `zoneId`. This is a snapshot, not an API guarantee. See the [API findings](../../resources/tristar/stop-list-endpoint-findings.md#potential-stop-relationships). Q.2.4 resolves the collision using a composite uniqueness constraint.
- R.2.3 [SOLVED] Q.2.5 confirms removal of the final space and two-digit suffix, and requirement 2.1 now has a matching example. Q.2.8 clarifies that soft deletion depends on active references, and requirement 2.2 now reflects that rule. Q.2.13 resolves regrouping by reusing/reactivating an existing matching group.
- R.2.4 [SOLVED] Q.2.13 specifies that regrouping reuses/reactivates an existing group with the destination name and zone; no separate group-regrouping ambiguity remains.
- R.2.5 [SOLVED] Q.2.15 specifies a checkbox to select the save flag and requires the grid to show persisted records.









