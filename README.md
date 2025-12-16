# Library Management System

A comprehensive .NET library management system built with ASP.NET Core MVC, Entity Framework Core, and modern web technologies.

## Features

### Core Functionality
- **Book Management**: Add, edit, delete, and search books
- **Author Management**: Manage book authors
- **Category Management**: Organize books by categories/genres
- **Member Management**: Library member registration and management
- **Loan Management**: Issue and return books, track due dates, calculate fines
- **Dashboard**: Overview of library statistics and recent activity

### Technical Features
- ASP.NET Core MVC architecture
- Entity Framework Core with SQL Server
- ASP.NET Identity for authentication
- Bootstrap 5 for responsive UI
- Unit testing with MSTest
- Service layer pattern for business logic
- Dependency injection

## Project Structure

```
LibraryManagement/
├── Controllers/          # MVC Controllers
│   ├── HomeController.cs
│   ├── BooksController.cs
│   ├── MembersController.cs
│   └── LoansController.cs
├── Models/              # Entity Framework Models
│   ├── Author.cs
│   ├── Book.cs
│   ├── Category.cs
│   ├── Member.cs
│   ├── Loan.cs
│   └── ErrorViewModel.cs
├── Views/               # Razor Views
│   ├── Home/
│   ├── Books/
│   ├── Members/
│   ├── Loans/
│   └── Shared/
├── Services/            # Business Logic Layer
│   ├── IBookService.cs
│   ├── BookService.cs
│   ├── ILoanService.cs
│   └── LoanService.cs
├── Data/                # Database Context
│   └── LibraryContext.cs
├── Tests/               # Unit Tests
│   └── BookServiceTests.cs
├── wwwroot/             # Static Files
├── appsettings.json     # Configuration
├── Program.cs           # Application Entry Point
└── LibraryManagement.csproj
```

## Prerequisites

- .NET 8.0 SDK
- SQL Server (LocalDB or full SQL Server)
- Visual Studio 2022 or VS Code with C# extensions

## Installation & Setup

### 1. Install .NET SDK
Download and install the .NET 8.0 SDK from [Microsoft's official website](https://dotnet.microsoft.com/download/dotnet/8.0).

### 2. Clone/Restore the Project
```bash
cd LibraryManagement
dotnet restore
```

### 3. Database Setup
The application uses Entity Framework Core with SQL Server. The connection string is configured in `appsettings.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=LibraryManagement;Trusted_Connection=True;MultipleActiveResultSets=true"
  }
}
```

### 4. Run Database Migrations
```bash
dotnet ef database update
```

### 5. Run the Application
```bash
dotnet run
```

Navigate to `https://localhost:5001` in your browser.

## Running Tests

```bash
dotnet test
```

## Key Features Explained

### Book Management
- Add books with author, category, ISBN, and copy information
- Search and filter books by title, author, or category
- Track available and total copies
- Prevent loans when no copies are available

### Loan Management
- Issue loans to active members with available books
- Automatic due date tracking
- Overdue loan detection with fine calculation ($0.50 per day)
- Prevent loans for members with overdue books
- Book return functionality with automatic copy count updates

### Member Management
- Register new members with contact information
- Track membership status and expiry dates
- Prevent loans for inactive members

### Authentication
- ASP.NET Identity integration for user management
- Role-based access control (ready for extension)

## Database Schema

The system uses the following main entities:

- **Authors**: Book authors with biography
- **Categories**: Book categories/genres
- **Books**: Library books with copy tracking
- **Members**: Library members with contact info
- **Loans**: Book loan transactions with status tracking

## Business Rules

1. **Book Availability**: Books can only be loaned if available copies > 0
2. **Member Eligibility**: Members with overdue loans cannot borrow new books
3. **Fine Calculation**: $0.50 per overdue day
4. **Copy Management**: Available copies automatically updated on loan/return

## Development Notes

- Uses Repository/Service pattern for clean architecture
- Comprehensive unit tests for service layer
- Responsive Bootstrap UI
- Entity Framework migrations for database versioning
- ASP.NET Core dependency injection

## Future Enhancements

- Email notifications for due dates
- Advanced reporting and analytics
- Barcode/QR code integration
- Multi-branch support
- Mobile app API
- Advanced search with filters
- Reservation system for popular books

## Contributing

1. Fork the repository
2. Create a feature branch
3. Make your changes
4. Add tests for new functionality
5. Submit a pull request

## License

This project is created for educational purposes as part of a .NET learning exercise.
