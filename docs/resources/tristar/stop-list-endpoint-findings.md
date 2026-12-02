# Tristar stop-list endpoint findings

Investigated on 2026-11-30. This is a snapshot of the documentation and live responses, not a guarantee of future availability or schema.

## Conclusion

The application's provisional URL `https://api.zdiz.gdynia.pl/gtfs/stops` is not the documented public stops URL. The local [Tristar API PDF](./tristar_api.pdf), page 12, explicitly lists `http://api.zdiz.gdynia.pl/pt/stops` as the current stops dataset; page 2 describes the static `stops` dataset and its GTFS-style fields. The PDF uses HTTP, but the server redirects that URL to HTTPS. Use `https://api.zdiz.gdynia.pl/pt/stops` for the public JSON stops list.

The PDF's field table uses GTFS-style snake_case names; the actual JSON response uses different names and types. GTFS compatibility does not imply a `/gtfs/stops` REST route or that the JSON uses the GTFS field names.

## Authorization diagnosis

`ScheduleSync.Infrastructure/Tristar/TristarApiClient.cs` sends an unauthenticated GET to `/gtfs/stops`; `StopListTestForm` uses the client's default constructor. On 2026-11-30 that GET returned HTTP 401, a JSON `Unauthorized` body, and `WWW-Authenticate: Basic realm="Realm"`. An arbitrary nonexistent path under `/gtfs/` also returned 401, so the challenge does not establish that `/gtfs/stops` is a valid route or that credentials are the appropriate remedy. The precise server-side security configuration is unknown. Do not infer credentials or add Basic authentication from this response.

An unauthenticated GET of `https://api.zdiz.gdynia.pl/pt/stops` returned HTTP 200, `Content-Type: application/json`, and a top-level array of 1,144 records, without query parameters. The HTTP form of this documented URL returned a 301 redirect to HTTPS. The tested response advertised a public five-minute cache. Counts, data and headers can change. Authentication and pagination are not needed for this observed request; this is not a claim about all other endpoints.

## Response compatibility

At the time of the investigation, simply replacing the URL was insufficient: the API model used snake_case `DataMember` names, while the live response used camelCase names. The model was subsequently adapted and is now named `TristarDtoStop`. The observed fields and JSON value types were:

| JSON fields | Observed types |
| --- | --- |
| `stopId` | number |
| `stopCode`, `stopName`, `stopLat`, `stopLon`, `zoneId`, `stopTimezone` | strings |
| `stopDesc` | empty string in all returned records |
| `stopURL`, `locationType`, `parentStation`, `wheelchairBoarding`, `ticketZoneBorder` | null in all returned records |

For example, `stopLat` and `stopLon` were strings rather than JSON numbers; `stopDesc` was an empty string in every returned record, and `ticketZoneBorder` was null rather than a non-nullable integer. `stopCode` was present but had no corresponding property in the model at the time of the investigation; it is now mapped by `StopCode`. Conversely, `on_demand` is listed in the PDF and present in the model but no `onDemand` field was observed in the response. These observations describe the returned snapshot; they do not prove that the fields will always be empty/null or rule out future values. The PDF's field table is not an exact JSON contract.

A future implementation should map the actual JSON field names, retain all returned fields, handle observed string coordinates and nullable values without silently manufacturing values, and explicitly decide how to represent fields absent from the response. Verify deserialization and the grid with real or representative JSON, including Polish text and nulls. The currently running application has not been changed or verified end-to-end in this investigation.

## JSON fields absent from the Tristar stops table

Comparing the observed `/pt/stops` fields above with the static `stops` field table on page 2 of the local PDF identifies one extra field: `stopCode`. It was observed as a JSON string on 2026-11-30, but neither `stopCode` nor a corresponding `stop_code` is listed in that table. The other observed fields have apparent counterparts in the table, despite differences in naming and value types. This comparison is limited to the recorded snapshot and the PDF's stops table; it is not a guarantee of the complete or future JSON schema, nor does it establish whether `stopCode` is mandatory or what all possible values mean.

The secondary [GTFS stops reference](https://gtfs.org/documentation/schedule/reference/#stopstxt) defines a `stop_code` field, but its existence there does not establish that Tristar's JSON field has identical semantics or requiredness. The current model maps `stopCode` to the `string` property `StopCode`.

## Requiredness in the documentation

The local PDF, page 2, labels `stop_id`, `stop_name`, `stop_desc`, `stop_lat` and `stop_lon` as `GTFS / tak` (required). It labels `zone_id`, `stop_url`, `location_type`, `parent_station`, `stop_timezone` and `wheelchair_boarding` as `GTFS / nie` (optional); `ticket_zone_border` and `on_demand` are labeled `GMV / tak`. In particular, the PDF supports treating the static dataset's `stop_id` as required.

In `TristarDtoStop.cs`, `StopId` is the only non-nullable value-type mapped property (`int`); the nullable coordinates and integer fields use nullable value types. The API snapshot had a numeric `stopId` in every record, consistent with the PDF's required `stop_id`. However, the PDF describes the static dataset, not a formal JSON-schema contract: the same snapshot had `ticketZoneBorder` null in every record and no `onDemand` field, despite the PDF's required labels for the corresponding static fields. Thus the document supports `stop_id` requiredness, but does not prove that every PDF-required field is always present/non-null in the live JSON response. Also, a C# `int` does not validate JSON member presence; a missing `stopId` can deserialize to the default value unless separately checked.

## Potential stop relationships

Investigated on 2026-12-01 for an EF6 persistence design. These are dataset observations, not a guarantee of referential integrity or synchronized endpoint snapshots.

- **Parent station:** The [GTFS stops reference](https://gtfs.org/documentation/schedule/reference/#stopstxt) defines `parent_station` as an optional or conditionally required reference to another `stops.stop_id`, depending on `location_type`. This would be a nullable self-reference, not a separate entity endpoint. However, the Tristar PDF, page 2, explicitly says `parent_station` and `location_type` are unused. In the 2026-12-01 `/pt/stops` response, both were null or empty in all 1,151 records; this provides no live evidence of a usable hierarchy. `parentStation` is mapped as a string while `stopId` is an integer; validate any future populated values before relating them.
- **Municipality:** The PDF, page 2, describes `zone_id` as identifying the municipality containing the stop. In the 2026-12-01 response, `zoneId` was populated for all 1,151 stops and had 10 distinct string values, including municipality names such as `Gdynia`, `Rumia` and `Sopot`. A locally maintained municipality lookup is possible, but the PDF's public transport endpoint list on page 12 does not list a municipality or zone entity endpoint, and the response does not establish a stable numeric municipality key. Do not equate this field automatically with a fare-zone FK: the current GTFS reference describes `zone_id` as a fare-zone identifier, whereas the Tristar PDF describes a municipality.
- **Names and grouping:** In another `/pt/stops` snapshot on 2026-12-01, all 1,151 names ended in a space followed by two digits. Removing the last three characters produced eight group names associated with more than one `zoneId`, including `Żeromskiego` (Rumia and Sopot) and `Pogórze Górne` (Gdynia and gmina Kosakowo). A globally unique derived name cannot by itself identify a group with exactly one municipality. This observation does not guarantee future naming patterns or establish whether similarly named stops in different municipalities represent the same group.
- **Incoming relationships:** The PDF's `stop_times` dataset, page 4, includes `stop_id`, and page 12 lists `/pt/stop_times`. A stop-time record can reference a stop; the FK belongs on the stop-time side, not on the stop. Routes and trips relate through stop times rather than a direct stop FK. The PDF also lists `/pt/delays?stopId=...`, with a stop ID request parameter; that parameter alone does not establish a persisted FK in the delay response.
- **Displays:** The PDF, page 5, describes `id_stop1` through `id_stop4`; `/pt/displays` returned `idStop1` through `idStop4` on 2026-12-01. Among 121 display records, the first slot had 121 nonzero values (one not found in the separately retrieved stops list); the second had 36 nonzero values (31 not found); the third and fourth were all zero. Zeros and unmatched values must not be blindly enforced as foreign keys; the endpoints may differ in scope or timing, and their precise meaning requires further investigation. Any display-to-stop FK would be on a display or association table, not on stops.

The observed stop fields do not establish a direct FK to an agency, route, trip, display, or separately returned municipality entity. Avoid introducing a hard FK based only on a field name or GTFS conventions; retain source values and validate relationships against actual responses before enforcing constraints.

## Alternative feed

The producer also serves `https://api.zdiz.gdynia.pl/pt/gtfs.zip`, independently listed by [Transitland](https://www.transit.land/data/feeds/f-ztm~gdynia/versions/c5cbdcfd78d11b69210e04434964eea55211949c). An unauthenticated download on 2026-11-30 contained `stops.txt` with 1,144 records; this is a ZIP of GTFS text files, not the JSON response required by the present client. It is an alternative data source, not a drop-in URL replacement.
