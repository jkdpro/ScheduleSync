# Tristar API resources to retrieve public transport schedules and traffic info

## Resources

### Primary resource - Tristar API documentation

The Tristar API description has been downloaded locally to [Gdynia Tristar API documentation](./tristar_api.pdf).
The file comes from [Gdynia Open Data Portal](https://otwartedane.gdynia.pl/pl/dataset/dokumentacja-tristar-api) - but do not check upstream online resource for changes until specifically requested.
API description is provided in Polish language.
API is based on GTFS (General Transit Feed Specification) - yet there may be some differences in the implementation. The API is RESTful and uses JSON format for data exchange.

### Secondary resource

As a supplementary resource you can use GTFS reference documentation available at [GTFS reference](https://gtfs.org/documentation/schedule/reference/).

## Guidelines for working with the resources

To avoid duplicating research, document relevant findings in English-language Markdown files in the `docs/resources/tristar` directory.
Add links to these files in the `## Supplementary files list` section below. Agents must not modify any other part of this file.

Provided documentation is not fully accurate.
Undocumented JSON fields may be returned by the API or required values may be missing from the response.
When coding, please assume real JSON responses as the source of truth and use documentation to grab additional context.
Please log in supplementary files any discrepancies between the documentation and the observed JSON responses or between primary and supplementary documentation.

## Supplementary files list

- [Stop-list endpoint and authorization findings](./stop-list-endpoint-findings.md)
