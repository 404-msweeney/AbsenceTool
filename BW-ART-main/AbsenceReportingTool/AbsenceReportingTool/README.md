# Absence Reporting Tool (ART)

ART is an authenticated, role-based web application for employees and administrators to submit and manage workplace absence, overtime, and flex-time records. It is built with .NET 7 and server-side Blazor.

## Features

- **Absence reporting:** Employees submit absences using department-specific absence codes, date ranges, partial-day details, and an optional reason. Authorized users can modify or submit an absence on behalf of an employee.
- **Absence search and administration:** Authorized SmartFind users can search records by date range, employee name, and absence code, and review or update record details. Administrative pages provide additional management functions.
- **Overtime:** Authorized users can submit overtime entries or request a payout, and view and manage overtime records.
- **Flex time:** Authorized users can submit dated flex-hour entries and review flex balances and recorded usage.
- **Notifications and calendar support:** The application includes services for email notifications and calendar operations as part of absence and time-entry workflows.
- **User guide:** The application provides an in-app guide for users.

## Access and integrations

Access to pages and functions is controlled by the signed-in user's roles. The application uses Microsoft identity authentication and Microsoft Graph to access user and group information. Application data is accessed through SQL services; email and calendar operations are provided by dedicated services.

## Running locally

The project targets .NET 7. Configure the required identity, Microsoft Graph, database, email, and calendar settings for your environment using secure configuration or user secrets. Do not commit credentials or secrets to the repository. Then run the web project with:

```sh
dotnet run --project AbsenceReportingTool/AbsenceReportingTool.csproj
```

The application requires access to its configured identity and data services; local startup alone does not provide production service configuration.