# Guide

To run the application successfully you have to go to appsettings.Development.json and update the following: 
- OpenWeatherMap:BaseUri
- OpenWeatherMap:ApiKey

Than you can simply run the application by running the 'WebApi' project.
To run the endpoints, than you need a list of city ids, you can find them here -> https://bulk.openweathermap.org/sample/

# Description

The solution is built with Clean Code Architecture inspired from Jason Taylor.
Below is a small description of the layers and their responsibility areas:

- Domain -> Is where all domain logic lives, this layer is shared by all other layers in the solution.
- Application -> Is the layer that ochestrates everything and has the responsibility for business logic. This layer is shared by Infrastructure and WebApi 
- Infrastructure -> Is where everything that is external of the application lives, aspects that are related to this layer are functionalities concerning, External web api's, databases, caches and so on.
- WebApi -> Is the front-end of the solution, this layer has access to all other layers of the solution.

# Things still missing

There are some things missing in this solution that might come at a later point.
They are mentioned below:

- Authentication
- Parameter description
- Background Tasks/Jobs
- Behaviours (PerformanceBehaviour and so on)
- Other cache endpoints
- Internal grouping of city id's
- Tests