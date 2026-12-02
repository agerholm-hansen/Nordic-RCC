# Nordic-RCC

Nordic RCC – Electricity Market Time Series API

## Business requirements

Small REST API using C# and ASP.NET for managing electricity market time series data. This is important for systems supporting regional electricity coordination.

Data should contain information for:
• production
• consumption
• cross-border electricity flows between bidding zones

The REST API should support the following operations:
• Create new time series
• Retrieve time series
• Update existing data
• Delete data

Additionally, the API should support filtering by bidding zone and time interval.

Technical requirements:
• .NET 8+ and C#
• Follow REST API principles
• Include basic validation and error handling
• Include a few automated tests

Design freedoms:
• Definition of the data model
• API structure
• Type of data storage (both in-memory or database is acceptable)

### Assumptions

Data will be time-series containing

1. Production
2. Consumption
3. Calculation of available amount
4. List of units moved between bidding zones
5. To make timestamp simple to work with they will be in whole hours, e.g. 2026-11-28 13:00:00

Since there seems to be two levels of administration here; one being production and consumption of a bidding zone and also the flow between bidding zones then it is likely to assume that there would be two levels of Users for the system. The trding of units between flows will be on the level of the individual data points in the time series. Both reference bidding zone and source of units will have an accounting for units added and removed. Also, the following simplifications in regards to the state of the data:

- Warnings will not be issues due to unit shortage for bidding zones - only the account being negative.
- Surplus for bidding zones are not mnages. It is expected that another bidding zone would request this through the APIs.
- Ensure the bidding zones requesting units from another bidding zone cannot exceed available amount here.
- Bidding zones request units cannot request more than they need.

Administrating bidding zones themselves (creating, updating and more) is considered outside the scope of this task. A fixed set of bidding zones are made available and can be configured in the settings.json. This resembles a masterdata set of data from storage.

Security is imporant for API design but is not considered part of the REST API principles. Security is considered outside the scope of this task.

## Design

The App is designed as a POC prototype and will use a memory cache to simulate storage. This will avoid issues with setting up a database for storage. This memory storage will only persist wil the app is running but will also be a good way of 'resetting' during testing.

### Code

Code will be divided into projects responsible for business, storage and APIs. A Main project will be responsible for tying to gether business and storage as well as provided and handling data with the APIs. Each business and storage project will have its own testing project.

| Project                                          | Responsibility                                     |
| :----------------------------------------------- | :------------------------------------------------- |
| NRCC.Webapi                                      | Web API controllers                                |
| &nbsp; &nbsp; NRCC.Main                          | Top business layer                                 |
| &nbsp; &nbsp; NRCC.Main.Test                     | Top business layer unit tests                      |
| &nbsp; &nbsp; &nbsp; &nbsp; NRCC.MarketFlow      | Electricity Market Flow business feature           |
| &nbsp; &nbsp; &nbsp; &nbsp; NRCC.MarketFlow.Test | Electricity Market Flow business feature unit test |
| &nbsp; &nbsp; &nbsp; &nbsp; NRCC.Storage         | Memory caching                                     |
| &nbsp; &nbsp; &nbsp; &nbsp; NRCC.Storage.Test    | Memory caching unit and integration testing        |

A chain-of-responsibility approach is take for the to business level (NRCC.Main) since all endpoints follow a similar pattern. This is to break the coe into smaller piece as well as creating a standard flow in the director of the handlers. Initialization (passing request), Validation and Perform will be the main part of the process (This will be on a prototype state - I am not entirely sure how well the pattern will be in the end). The main point if to have code to support the APIs.

### Storage

This will be based in a MemoryCache (with Singleton lifetime) so it will persist across requests.

### APIs

The APIs will be as "dumb" as possible and call a service in the NRCC.Main project.

Endpoints will be defined from the point of view of a single bidding zone and actions are done on this single bidding zone. Only exception are the masterdata and list describing the flow between bidding zones. Accounting is done in both bidding zones, plus and minus on the units moved.

| Method | Action         | Arguments                    | Description                                                                                                      |
| :----- | :------------- | :--------------------------- | :--------------------------------------------------------------------------------------------------------------- |
| GET    | Retreives      | -none-                       | Retrieves the list on bidding zone names that can be be used in the other APIs.                                  |
|        |                |                              | 200 OK. Data time series added successfully.                                                                     |
| POST   | Creates        | Time series with data points | Time-series can overlaps but will result in 400 Bad Request if there are matching data-points in time.           |
|        |                |                              | 200 OK. Data time series added successfully.                                                                     |
|        |                |                              | 400 Bad Request. Validation on arguments and data point collision with storage.                                  |
|        |                |                              | 404 Found. Bidding zone not found in masterdata.                                                                 |
| GET    | Retrieves      | From- and to-timestamps      | Retrieves time-series for a bidding zone based on timespan between to datetimes.                                 |
|        |                |                              | 200 OK. Data time series added successfully even if no data is found.                                            |
|        |                |                              | 400 Bad Request. Validation on arguments.                                                                        |
|        |                |                              | 404 Found. Bidding zone not found in masteedata.                                                                 |
| PUT    | Updates        | Single data point            | Updates a single datapoint in the time series for a bidding zone. This includes the flow to other bidding zones. |
|        |                |                              | 200 OK. Data point updated successfully.                                                                         |
|        |                |                              | 400 Bad Request. Validation on arguments on body and data for flow between bidding zones.                        |
|        |                |                              | 404 Found. Bidding zone not found in masteedata.                                                                 |
| DELETE | Deletes        | From- and to-timestamps      | Similar to retrive but delete data points between the two timestamps for the bidding zone time-series.           |
|        |                |                              | 200 OK.                                                                                                          |
|        |                |                              | 400 Bad Request. Validation on arguments.                                                                        |
|        |                |                              | 404 Found. Bidding zone not found in masterdata                                                                  |
| PATCH  | Partial update | A single flow unit           | The bidding zone can request a number of units from another bidding zone for a specific time.                    |
|        |                |                              | 200 OK.                                                                                                          |
|        |                |                              | 400 Bad Request. Validation on arguments and data for flow between bidding zones.                                |
|        |                |                              | 404 Found. Bidding zone not found in masterdata                                                                  |

Current bidding zone is the only argument part of the parameterized endpoints since all operations are done on this bidding one. The remain arguments will be in the querysting for GET and DELETE and in the body for POST, PUT and PATCH.

#### Validation errors (400 Bad Request)

These will return a 400 Bad Request which will be done in the following situations (may vary on the endpoint depending on relevans)

- Arguments (querystring)
  - Bidding zone missing
  - Time zone not by whole hours
- Time series and data points
  - Time zone not by whole hours
  - For POST if data points in the provided time series matches any in the time series stored
- Flow between bidding zones
  - Bidding zone source for units does not exists (since this is in the body and not the URL)
  - Data for one or both bidding zones is not available for same the point of time
  - Source bidding zone that provides units does not have enogh units for the demand
  - Target (current) bidding zone asks for more units that needed

#### Unknown (404 Not Found)

- Bidding zone does not match any from masterdata
