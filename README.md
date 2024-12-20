# HelpDesk Manager

A comprehensive web-based help desk system for managing support tickets, employees, and IT operations.

## Features

- Employee Management (CRUD operations)
- Support Ticket Management
- Department Organization
- Problem Tracking
- Report Generation (PDF)
- Role-based Access Control
- Responsive Web Interface

## Technology Stack

- Frontend: HTML5, CSS3, JavaScript (jQuery)
- Backend: ASP.NET Core
- Database: Microsoft SQL Server
- ORM: Entity Framework Core
- PDF Generation: iText7
- Testing: xUnit

## Prerequisites

- Visual Studio 2022 or later
- .NET 6.0 SDK or later
- SQL Server LocalDB (included with Visual Studio)
- Node.js and npm (for frontend dependencies)

## Database Setup

1. Open SQL Server Management Studio (SSMS)
2. Connect to: `(localdb)\ProjectModels`
3. Create a new database named `HelpdeskDb`
4. Execute the SQL script file `helpdesk_db_query.sql` located in the project root directory
   - This script will create all necessary tables and insert initial data
   - Make sure to run this script before starting the application

## Installation

1. Clone the repository:
```bash
git clone https://github.com/yourusername/helpdesk-manager.git
```

2. Navigate to the project directory and restore dependencies:
```bash
cd helpdesk-manager
dotnet restore
```

3. Update the connection string in `HelpdeskContext.cs` if needed:
```csharp
optionsBuilder.UseSqlServer("Server=(localdb)\\ProjectModels;Database=HelpdeskDb;Trusted_Connection=True;");
```

4. Build and run the application:
```bash
dotnet build
dotnet run
```

## Running Tests

Execute the test suite using:
```bash
dotnet test
```

## API Endpoints

- `GET /api/employee` - List all employees
- `GET /api/employee/{email}` - Get employee by email
- `POST /api/employee` - Create new employee
- `PUT /api/employee` - Update employee
- `DELETE /api/employee/{id}` - Delete employee
- `GET /api/call` - List all support tickets
- `POST /api/call` - Create new ticket
- `PUT /api/call` - Update ticket
- `DELETE /api/call/{id}` - Delete ticket
- `GET /api/employeereport` - Generate employee PDF report
- `GET /api/callreport` - Generate support tickets PDF report

## Key Features Documentation

### Employee Management
- Full CRUD operations for employee records
- Profile picture support
- Department assignment
- Tech role designation

### Support Ticket System
- Create and track support tickets
- Assign technicians
- Track open/closed status
- Maintain ticket history
- Add detailed notes

### Reporting
- Generate PDF reports for employees and tickets
- Export data for analysis
- Track support ticket metrics

## Common Issues

1. **Database Connection Failed**
   - Verify SQL Server LocalDB is running
   - Ensure database is created and script has been executed
   - Check connection string in `HelpdeskContext.cs`

2. **Missing Tables**
   - Make sure you've run the `helpdesk_db_query.sql` script
   - Verify script execution completed without errors

3. **PDF Generation Issues**
   - Ensure write permissions in the pdfs directory
   - Check if iText7 package is properly installed

## Contributing

1. Fork the repository
2. Create a feature branch
3. Commit your changes
4. Push to the branch
5. Create a Pull Request

## License

This project is licensed under the MIT License - see the LICENSE file for details.

## Support

For support, please create an issue in the GitHub repository or contact the development team.
