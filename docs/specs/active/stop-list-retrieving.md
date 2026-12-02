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
	- after syncing Stops and creating StopGroups and TarifZones, obsolete records in these tables should be soft-deleted if they are no longer referenced by any Stop record
2.3 Create EF infrastructure to save the entities in SQL Server database
	- add saving the entities to the workflow deployed in the test window.

### Clarifications

#### Questions

- Q.2.1 [SOLVED] Does "EF data-first" mean database-first (an existing SQL Server schema is the source of truth) or Code First (EF entities define the schema)? The repository's current development requirement specifies EF6 Code First. If Code First, should the initial database and later schema changes use EF6 migrations, and should the application create/update the database automatically or require a separate deployment step?
  - *answer*: I meant code-first (already changed); for now the database should be created automatically by the application, but later we can add migrations and a separate deployment step if needed.
- Q.2.2 [PARTIALLY SOLVED] What SQL Server instance/database and authentication should development use, and how should the connection string be supplied without committing credentials? Should an existing database be reused or a new one created?
  - *answer*: for development, localhost\SQLEXPRESS with host authientication; db name ScheduleSync;
- Q.2.3 [SOLVED] Should `TarifZones` represent the API's `zoneId` municipality values as-is, despite its name suggesting fare zones? The Tristar PDF describes municipalities; GTFS describes fare zones. See the [API findings](../../resources/tristar/stop-list-endpoint-findings.md#potential-stop-relationships).
  - *answer*: it is fine from business logic point of view, as some fare regulations depend on municipality; keep as it is;
- Q.2.4 [SOLVED] How should stop groups be identified when the same derived name occurs in different municipalities? A group has only one zone, but the live response includes such collisions. Should uniqueness and lookup use `(zone, group name)` instead of group name alone, or is another rule intended? How should name matching handle case, accents, and whitespace consistently with SQL Server uniqueness?
  - *answer*: I have updated uniqueness constraint for StopGroups to be on (StopGroupName, TarifZoneInternalId) instead of StopGroupName alone; for name matching, use case-insensitive and trim whitespace from both ends of the name; comparisions should be accent-sensitive
- Q.2.5 [PARTIALLY SOLVED] What exact group-name rule is intended? Removing exactly the final three characters from `Gdynia Dworzec Główny PKP 01` yields `Gdynia Dworzec Główny PKP`, not the example's `Gdynia Dworzec Główny`. Should only a final space and two-digit suffix be removed? What happens for missing, short, or differently formatted names, and how should a renamed or regrouped stop affect existing groups and their locally generated IDs?
  - *answer*: remove only the final space and two-digit suffix; if the name is missing or too short, crash the sync and log an error; if a stop is renamed or regrouped, the existing group should be soft-deleted and a new group created with a new internal id
- Q.2.6 [PARTIALLY SOLVED] What are the nullability, length, and validation rules for the stop properties to be persisted under requirement 2.1? Properties that are always null or empty in the live API response are excluded from persistence; `StopTimezone` and `ZoneId` are also excluded as specified in 2.1.
  - *answer*: please provide full list of questions property by property; please rescan guidelines for Stops table as you can infer the properties list from there;
  - **Property-by-property clarifications:** The inferred `Stops` fields are `StopId`, `StopCode`, `StopName`, `StopLatitude`, `StopLongitude`, `StopGroupId`, `Status`, and `UpdatedAt`. `ZoneId` is used to find/create the related `TarifZone`, not stored on `Stops`. Do not persist `StopDescription` (`stopDesc`), which is always an empty string, nor `StopUrl`, `LocationType`, `ParentStation`, `WheelchairBoarding`, or `TicketZoneBorder`, which are always null in the observed JSON. `OnDemand` is absent and is not persisted. `StopTimezone` is explicitly excluded. These persistence exclusions do not require removing fields from the API DTO.

	| DTO property / derived column | Inferred treatment | Question | Clarification |
	| --- | --- | --- | --- |
	| `StopId` | Non-generated primary key. | Must IDs be positive; should missing, duplicate, non-integer, or out-of-range IDs fail the snapshot? | Yes to all. |
	| `StopCode` | Nullable string, max length 20; preserve as received, without trimming or other string normalization. | What if the source value exceeds 20 characters, given the instruction not to adjust it? | Unresolved; see Q.2.19. |
	| `StopName` | Required string, max length 20; trim whitespace; derive group name using Q.2.12. | For names over 20 characters, should suffix/group derivation use the full trimmed source name before truncation, and should the stored stop and group names then each be truncated to 20? | Truncate overlong values with a warning; do not reject the snapshot. Processing order remains open; see Q.2.19. |
	| `StopLatitude` (`stopLat`) | Nullable `double`; absent/null values are permitted. | Malformed input is saved as null. Should numeric values outside -90..90 also become null? | Save null on wrong input; numeric range behavior remains open. See Q.2.20. |
	| `StopLongitude` (`stopLon`) | Nullable `double`; absent/null values are permitted. | Malformed input is saved as null. Should numeric values outside -180..180 also become null? | As above; numeric range behavior remains open. See Q.2.20. |
	| `ZoneId` | Do not store on `Stops`; use it to identify `TarifZone`. Trim before processing; comparisons are case-insensitive and accent-sensitive. | Maximum length and handling of values longer than the limit? For values equal ignoring case, which spelling/casing should be stored? | `TarifZoneName` max length 50; truncate overlong values with a warning, do not reject the snapshot. See Q.2.18 for canonical casing. |
	| `StopGroupId` | Required FK to `StopGroups.InternalId`, including on inactive stops. | — | Mandatory; a group becomes inactive when all of its stops are inactive. |
	| `Status`, `UpdatedAt` | Required on all three tables. Status is literal `ACTV`/`INAC`; update timestamp on create or persisted-value/status change, to millisecond precision. | Which machine's local time supplies the timestamp? | Use SQL Server local time. |

	`StopGroupName` has the same maximum length as `StopName` (20). Truncate overlong values with a warning rather than rejecting the snapshot.
  - *answer*: `StopGroupName` as `StopName`, `TarifZoneName` 50, truncate overlong values and log a warning (or add TODO in code if no infrastructure), do not reject the snapshot.
- Q.2.7 [SOLVED] How should the sync handle empty API lists, missing/duplicate/invalid `stopId`, missing group names or `zoneId`, and conflicting data for a group? Should it reject the entire snapshot before changing the database? `StopId` currently defaults to zero when absent, and the DTO parses invalid coordinates as null, so validation may require changes at deserialization.
  - *answer* : if the API returns an empty list, do not change the database; if there are missing/duplicate/invalid stopId, missing group names or zoneId, or conflicting data for a group, reject the entire snapshot before changing the database; validation should be done at deserialization and any invalid data should be logged and cause the sync to fail. Per Q.2.6, malformed coordinates are stored as null rather than invalidating the snapshot; geographic-range validation is pending Q.2.20.
- Q.2.8 [SOLVED] Does "no longer referenced" mean no *active* stops reference a group, and no *active* groups reference a zone? Inactive stops must retain their group FK. Should groups and zones be reactivated when active stops reference them, and should sync preserve historical records indefinitely?
  - *answer*: yes, "no longer referenced" means no active stops reference a group, and no active groups reference a zone; inactive stops must retain their group FK; groups and zones should be reactivated when active stops reference them; sync should preserve historical records indefinitely
- Q.2.9 [SOLVED] Should `UpdatedAt` change only when persisted values or status change, or on every successful sync? What time standard and precision should be used? Should `Status` be persisted as literal `ACTV`/`INAC`, and are status and timestamps required for all records?
  - *answer*: UpdatedAt should change when record created or when persisted values or status change; use local time with precision to miliseconds; Status should be persisted as literal ACTV/INAC; status and timestamps are required for all records. Q.2.6 clarifies that use SQL Server local time.
- Q.2.10 [PARTIALLY SOLVED] Should one sync be atomic across all three tables, with no changes committed on API, validation, or database failure? How should simultaneous sync requests be prevented or resolved, including requests from multiple application instances?
  - *answer*: yes, one sync should be atomic across all three tables, with no changes committed on API, validation, or database failure; simultaneous sync requests should be prevented by locking the sync process, and if a request is made while another is in progress, it should return an error message indicating that a sync is already in progress
- Q.2.11 [PARTIALLY SOLVED] In the test window, should the existing retrieve button always fetch *and* save, or should saving be a separate action? After success or failure, should the grid show the API response or persisted records, and what Polish progress, counts, and error information should be displayed?
    - *answer*: please add additional bool param to the retrieve method to indicate whether to save or not; after success or failure, the grid should show persisted records; display Polish progress, counts, and error information in currently existing memo as for now
- Q.2.12 [SOLVED] For a nonempty stop name that does not end in a space and exactly two digits, should the whole snapshot fail, or should the name be retained unchanged? Should surrounding whitespace be trimmed before checking the suffix, and what if removing it leaves an empty group name? Is the intended example `Gdynia Dworzec Główny PKP 01` -> `Gdynia Dworzec Główny PKP`?
    - Q.2.5 specifies removing the final space and exactly two-digit suffix; missing or too-short names fail the sync and are logged. Q.2.6 specifies trimming stop names before processing. Requirement 2.1's example has been corrected to match this rule.
- Q.2.13 [OPEN] When a stop changes group or municipality, should its old group remain active if other active stops still reference it? If the destination group already exists (active or inactive), should it be reused/reactivated instead of creating a duplicate? Does a change only to the stop's two-digit suffix or case count as a regrouping? How should a group rename affect its existing identity and historical stops?
    - *answer* there is no group rename; groups can be only created and soft-deleted; unused group should be soft-deleted as per requirement 2.2
- Q.2.14 [OPEN] Does "host authientication" mean SQL Server Windows integrated authentication? If `ScheduleSync` already exists, should the application reuse it only when its schema is compatible and otherwise fail without altering or deleting data? Where should the connection string be configured for non-development environments?
    - *answer* add TODO in code for non-development questions; as for now use localhost\SQLEXPRESS with windows integrated authentication; for the time being, if ScheduleSync already exists but is not matching - please propose schema migration; this will be changed later
- Q.2.15 [OPEN] How should the test window choose the new save flag: always save, use a checkbox, or offer separate actions? When saving is disabled, should API data still be returned to the caller but never replace the persisted-data grid? On API failure or an empty response, should the grid reload the unchanged database; what should it show if the database itself cannot be read?
  - *answer* please add additional bool param to the retrieve method to indicate whether to save or not; after success or failure, the grid should show persisted records; display Polish progress, counts, and error information in currently existing memo as for now 
- Q.2.16 [OPEN] Must the sync lock cover all application instances sharing the same database, not just concurrent calls within one process? Should it include the API retrieval and validation phase, and should a failed or crashed process release the lock automatically?
  - *answer* yes, all instances; as for now no need to cover API retrieval and validation phase (add TODO in the code); failed or crashed process should release the lock automatically
- Q.2.17 [OPEN] For the empty API response, should the UI report a warning/error rather than a successful sync, and should saving disabled still run the same validation? Is an unchanged database required even if it does not yet exist?
  - *answer* for empty API do not sync, add TODO in code for warning/error
- Q.2.18 [PARTIALLY SOLVED] Should comparison and trimming rules in Q.2.4 apply to both zone and group names, and what should be stored when source values differ only by case or surrounding whitespace? Should an existing name's casing be updated, or retained to avoid unnecessary `UpdatedAt` changes?
  - Q.2.6 confirms trim-before-processing and case-insensitive, accent-sensitive comparisons for `ZoneId`, in addition to the group-name matching rule in Q.2.4. The canonical casing to store when values compare equal remains open.
- Q.2.19 [OPEN] How should a `StopCode` longer than its 20-character column limit be handled? The instruction is to preserve it unchanged, while the general overlength rule says truncate with a warning. For long `StopName` values, should the full trimmed name be used to validate/remove the two-digit suffix and derive `StopGroupName` before truncating the stored stop and group names to 20 characters? This ordering matters because truncation first could remove the suffix and change group identity.
  - *answer* put null when it is longer than 20 characters; put TODO for warining on that
- Q.2.20 [OPEN] Q.2.6 says malformed coordinate input should be stored as null. Should numerically parseable but geographically out-of-range coordinates (latitude outside -90..90 or longitude outside -180..180) also be stored as null, or should they fail the entire snapshot under Q.2.7 validation?
  - *answer* put null when it is out of range; put TODO for warining on that
- Q.2.21 [OPEN] If truncating a `StopGroupName` or `TarifZoneName` to its column limit makes two distinct source values identical under the case-insensitive, accent-sensitive unique comparison, how should sync proceed? The unique constraints prevent retaining both records, while the overlength rule says not to reject the snapshot.
  - *answer*  if truncated values are identical, treat the entities as belonging to the same group; put TODO for warning on that

#### Remarks

- R.2.1 [OPEN] The infrastructure project currently has no EF package or database configuration. Implementing 2.3 requires adding EF6; no package or project has been added during this analysis.
- R.2.2 [SOLVED] In the 2026-12-01 live snapshot, all 1,151 stop names ended in a space and two digits, but eight names derived by removing those three characters had more than one `zoneId`. This is a snapshot, not an API guarantee. See the [API findings](../../resources/tristar/stop-list-endpoint-findings.md#potential-stop-relationships). Q.2.4 resolves the collision using a composite uniqueness constraint.
- R.2.3 [PARTIALLY SOLVED] Q.2.5 confirms removal of the final space and two-digit suffix, and requirement 2.1 now has a matching example. Q.2.8 clarifies that soft deletion depends on active references, not all references; the wording in 2.2 remains to be updated once the regrouping behavior is resolved.
- R.2.4 [OPEN] Q.2.5's instruction to soft-delete an existing group when a stop is regrouped conflicts with Q.2.8 when other active stops still reference that group, and creating a new group conflicts with reusing a matching active/inactive group and the unique constraint. See Q.2.13.
- R.2.5 [OPEN] Q.2.11 specifies a save flag and a grid of persisted records, but the existing UI has a single retrieval button and no way to select the flag. See Q.2.15.









