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

Since there seems to be two levels of administration here; one being production and consumption of a bidding zone and also the flow between bidding zones then it is likely to assume that there would be two levels of Users for the system.

Administrating bidding zones is considered outside the scope of this task. A fixed set of bidding zones are made available and can be configured in the settings.json. This resembles a masterdata set of data from storage.

Security is imporant for API design but is not considered part of the REST API principles. Security is considered outside the scope of this task.

## Design

The App is designed as a POC prototype and will use a memory cache to simulate storage. This will avoid issues with setting up a database for storage. This memory storage will only persist wil the app is running but will also be a good way of 'resetting' during testing.

### Code

Code will be divided into projects responsible for business, storage and APIs. A Main project will be responsible for tying to gether business and storage as well as provided and handling data with the APIs. Each business and storage project will have its own testing project.

| Project            | Responsibility                |
| :----------------- | :---------------------------- |
| NRCC.Webapi        | Web API controllers           |
| \_\_NRCC.Main      | Top business layer            |
| \_\_NRCC.Main.Test | Top business layer unit tests |

### APIs

Endpoints will be defined from the point of view of a single bidding-zone and actions are done on this single bidding one. Only exception are the list describing the flow between bidding zones. Accounting is done in both bidding zones, plaus and minus on the units moved.

| Method | Action         | Arguments                   | Description                                                                                                     |
| :----- | :------------- | :-------------------------- | :-------------------------------------------------------------------------------------------------------------- |
| GET    | Retreives      | -none-                      | Retrieves the list on bidding zone names that can be be used in the other APIs                                  |
| POST   | Creates        | Time series ith data points | Time-series can overlaps but will result in 400 Bad Request if there are matching data-points in time           |
| GET    | Retrieves      | From and to timestamps      | Retrieves time-series for a bidding zone based on timespan between to datetimes                                 |
| PUT    | Updates        | Data point                  | Updates a single datapoint in the time series for a bidding zone. This includes the flow to other bidding zones |
| DELETE | Deletes        | From and to timestamps      | Similar to retrive but delete data points between the two timestamps for the bidding zone time-series           |
| PATCH  | Partial update | A single flow unit          | The bidding zone can request a number of units from another bidding zone for a specific time                    |

Arguments will be provided in the querystring.

#### Success

- GET returns 200 OK even when data is not available
- DELETE returns 200 OK even when data is not available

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

## Resting
