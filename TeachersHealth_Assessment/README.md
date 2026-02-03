# TeachersHealth_Assessment

This application is a simple web API that follows the instructions of the included `ASSESSMENT.md` file.

See also the `Assessment Sequence Diagram.md` file for the sequence diagram.

## Assumptions:
- Database is set up and connected
- Authentication/Authorization is set up, and the application is secured in the cloud with proper permissions
- As part of the database, user details are stored and provided in requests
- Logging is set up to log to external service

## Limitations:
- Ideally, the application is set up following Clean Architecture principles. This is roughly scaffolded but not fully implemented.
- Integration tests are not provided for integrations between Api and Database. This has been left out dur to limitations of scope.

## Notes:
- See `TeachersHealth_Assessment.http` for example requests.