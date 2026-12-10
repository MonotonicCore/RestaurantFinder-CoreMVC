# RestaurantFinder - ASP.NET Core MVC

RestaurantFinder is a full-stack restaurant review and discovery web application developed for CIS 3342 (Server-Side Web Application Development) at Temple University.

The project was originally developed using ASP.NET Web Forms and later migrated to ASP.NET Core MVC. The third version of the project focuses on MVC conversion, component-based software design, RESTful Web APIs, database implementation, application security, and real-time communication.

The application provides functionality for both restaurant reviewers and restaurant representatives.

## Technologies and Tools

### Backend
- C#
- .NET 8
- ASP.NET Core MVC
- ASP.NET Core RESTful Web APIs
- Dependency Injection
- ADO.NET
- LINQ
- JSON Serialization and Deserialization

### Frontend
- Razor Views (CSHTML)
- HTML5
- CSS3
- JavaScript
- AJAX and Fetch API
- Bootstrap
- Bootstrap Icons
- SVG and CSS animations

### Database
- Microsoft SQL Server
- SQL Server Management Studio (SSMS)
- Relational database design
- Stored procedures
- Parameterized SQL commands
- Database transactions

### Additional Technologies
- Ably Realtime API
- WebSockets
- SMTP
- ASP.NET Core User Secrets
- Microsoft IIS
- Git and GitHub
- Visual Studio

## Application Functionality

### Restaurant Search and Discovery

- Dynamic restaurant search results retrieved from SQL Server.
- Restaurant filtering by city, state, and cuisine.
- Asynchronous search and filtering without requiring a full page refresh.
- Partial Razor Views for dynamically updating search results.
- Individual restaurant cards containing restaurant information, cuisine, location, average ratings, price level, and number of reviews.
- Dynamic restaurant profiles with detailed restaurant information.
- Restaurant photo galleries with circular navigation.
- Restaurant reservation functionality.
- Responsive layouts for different screen sizes.

### Restaurant Review System

- Creation, retrieval, modification, and deletion of restaurant reviews.
- RESTful Web API integration for review operations.
- Individual ratings for food quality, service, and atmosphere.
- Automatic calculation of overall review ratings.
- Decimal-based rating calculations.
- Separate price-level ratings.
- Dynamic calculation of average restaurant ratings based on existing customer reviews.
- Review history for individual users.
- Helpful and Not Helpful voting functionality.
- Ability to change or remove an existing review vote.
- Asynchronous updates of review vote counts and voting states.
- Expandable review content.
- Restaurant representative responses to customer reviews.

### Restaurant Representative Functionality

- Separate dashboard functionality based on user roles.
- Creation of new restaurant profiles.
- Modification of existing restaurant information.
- Restaurant ownership verification.
- Uploading multiple restaurant photos.
- Dynamic display of uploaded photos in restaurant profiles.
- Viewing customer reviews associated with managed restaurants.
- Responding to customer reviews.
- Restaurant reservation management.

### Group Dining

Group Dining was developed as an additional feature that allows multiple users to communicate and collectively decide which restaurant to visit.

- Creation of public and private dining rooms.
- Room access through generated room codes.
- Public dining room discovery.
- Room descriptions and dining preferences.
- Configurable participant limits.
- Host and participant identification.
- Real-time communication between room participants.
- Real-time participant presence.
- Dynamic participant lists.
- Interactive message reactions.
- Restaurant suggestions within dining rooms.
- Collaborative restaurant voting.
- Real-time updates of restaurant voting results.
- Dynamic community statistics.
- Online user and active room displays.
- Persistent user dining preferences.
- JSON serialization and deserialization of custom dining preference objects.
- Database persistence of dining rooms, messages, participants, reactions, suggestions, and votes.

### Restaurant Live Chat

A separate live chat feature was implemented using WebSockets.

- Individual chat rooms associated with restaurant profiles.
- Real-time communication without refreshing the page.
- Message broadcasting to connections associated with the same restaurant.
- Server-side management of WebSocket connections.
- Integration with existing restaurant profiles and authenticated users.

## Login, Registration, and Security

- Account registration with different user types.
- Cookie-based authentication.
- Claims-based identity.
- Role-based authorization for reviewers and restaurant representatives.
- Authorization policies to prevent unauthorized access to restricted pages.
- Password hashing using ASP.NET Core PasswordHasher.
- Hashing of security question answers.
- Two-step account registration and verification.
- Email-based verification codes.
- Forgotten username recovery.
- Forgotten password reset.
- Three security questions for account recovery.
- Verification code expiration and failed-attempt restrictions.
- Saved login information for faster login.
- Ability to clear saved login information.
- HTTP-only cookies.
- Antiforgery validation.
- Server-side ownership verification.
- Parameterized SQL commands and stored procedures.
- Externalized application credentials through ASP.NET Core configuration and User Secrets.

## RESTful Web APIs

ASP.NET Core RESTful Web APIs were implemented within the MVC application to handle restaurant review transactions.

- GET: Retrieve existing restaurant reviews.
- POST: Create a new restaurant review.
- PUT: Update an existing restaurant review.
- DELETE: Remove an existing restaurant review.

The Web API uses custom class-based models for request and response data. JSON serialization and deserialization are used when transferring data between the MVC application and the Web API.

MVC controllers consume the API through server-side HTTP requests, while Razor Views provide the corresponding user interface.

## Application Architecture

The application follows the Model-View-Controller architecture with a component-based approach to separating application responsibilities.

### Controllers

Responsible for HTTP request handling, application workflows, authorization, validation, and communication between other application components.

### Models

Custom classes representing database entities, request parameters, response data, form inputs, and ViewModels.

### Views

Razor Views responsible for dynamic data displays, form submission, user interaction, and server-side rendering. Partial Views are used to update individual sections of the application.

### Data

Data access classes responsible for database communication using ADO.NET, parameterized SQL commands, and stored procedures.

### Services

Separate service classes responsible for additional application functionality, including real-time communication, WebSocket connections, email delivery, and account verification.

### Helpers

Reusable utility classes, including the database connection helper used by the data access components.

### wwwroot

Contains application stylesheets, JavaScript files, restaurant images, SVG assets, and frontend libraries.

## Database Design

The application uses a relational SQL Server database to manage the relationships between users, restaurants, reviews, reservations, and dining rooms.

Major database components include:

- User accounts and account security
- Account recovery and verification
- Restaurants and restaurant ownership
- Cuisine categories and restaurant cuisine relationships
- Restaurant and review images
- Customer reviews and ratings
- Review responses and voting
- Restaurant reservations
- Dining rooms and room participants
- Dining room messages and reactions
- Restaurant suggestions and dining room votes
- User dining preferences

Stored procedures are used for database retrieval, insertion, modification, and deletion operations.

Database constraints and composite primary keys are used to maintain relationships and prevent duplicate records where applicable. Transactions are used in review voting operations to maintain consistency between individual votes and aggregate vote counts.

## Third-Party API Integration

Ably was selected as the third-party API for the Group Dining feature.

The integration provides real-time event distribution between connected users. Rather than requiring users to refresh the page to retrieve updated information, events are published when changes occur within a dining room.

Ably is used for:

- Real-time messaging
- Participant presence
- Message reactions
- Restaurant suggestions
- Restaurant voting
- Dining room and community updates

## Serialization

In addition to serialization used for Web API communication, JSON serialization is used to persist custom user dining preference objects.

This allows dining preference information to be stored and retrieved without requiring a separate database column for every individual preference.

## Individual Learning Opportunities

### Weiyang Zhang

- ASP.NET Core MVC development and migration.
- Ably Realtime API integration.
- Design and implementation of Group Dining.
- Real-time messaging, participant presence, reactions, and collaborative voting.
- Asynchronous restaurant searching.
- Dynamic review and rating displays.
- Restaurant photo gallery implementation.
- Database design and stored procedure development.
- Application styling and user interface refinement.
- IIS deployment and troubleshooting.

### Billy Seng

- ASP.NET Core MVC development and migration.
- WebSocket implementation for restaurant live chat.
- Real-time message broadcasting.
- Server-side connection management.
- Development of shared application functionality.

## Deployment

The application was originally deployed to Microsoft IIS on the university web server.

During deployment, several differences between the local development environment and the published environment were identified.

- WebDAV interference with PUT and DELETE requests was resolved through application-level IIS configuration.
- Static asset path issues were identified when hosting the application under a subdirectory.
- Database connection strings and application credentials were configured through environment variables.
- Restaurant photo uploads encountered server-side directory permission limitations.

These issues provided additional experience with application configuration, deployment environments, HTTP request handling, and infrastructure limitations.

## Application Configuration

Application credentials and environment-specific configuration are separated from the application source code.

The following configuration values are required:

- ConnectionStrings:RestaurantDB
- Ably:ApiKey
- ReviewApiBaseUrl
- Email:From
- Email:Host
- Email:Port
- Email:EnableSsl
- Email:Username
- Email:Password

For local development, these values can be configured through Manage User Secrets in Visual Studio.

The application requires a compatible SQL Server database and its associated stored procedures. The original university database is not distributed with this repository.

A complete independent database setup and deployment guide is planned for the next version.

## Development History

### Version 1

Initial implementation of the restaurant search, restaurant profile, and review system using ASP.NET Web Forms.

### Version 2

Extension of the original application with account functionality, restaurant representative features, reservations, and additional database transactions.

### Version 3 (Current Version)

Migration to ASP.NET Core MVC with RESTful Web APIs, additional security implementations, real-time communication, Group Dining, and extensive application design changes.

### Version 4 (Planned)

Further development of the application with an emphasis on software architecture, maintainability, database design, and independent deployment.

## Future Improvements

While the current version implements a substantial number of features, there are several areas of the application that could have been designed more effectively.

- Improve the abstraction of controllers and service classes.
- Reduce repeated logic across application components.
- Improve database structure and data access abstractions.
- Improve naming consistency throughout the codebase.
- Improve exception handling and application logging.
- Improve asynchronous database operations.
- Introduce centralized image storage instead of relying on the local server filesystem.
- Improve responsive design and stylesheet organization.
- Introduce unit tests and integration tests.
- Improve application security for independent public deployment.
- Prepare complete database initialization scripts.
- Upgrade the application framework.
- Deploy the application using an independent domain and hosting environment.

## Contributors

- Weiyang Zhang - MonotonicCore
- Billy Seng - billygoat215

Temple University

CIS 3342 - Server-Side Web Application Development

Fall 2026
