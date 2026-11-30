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
- R.1.2 [OPEN] The provisional endpoint `https://api.zdiz.gdynia.pl/gtfs/stops` returns HTTP 401. The documented public endpoint is `/pt/stops`, but the application still uses the provisional URL and its model does not match the observed JSON. Stop retrieval through the application remains unverified.

## Iteration 2

TBD






