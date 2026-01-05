# Blog Management System - ASP.NET MVC with PostgreSQL

A complete blog management web application built with ASP.NET Core MVC, PostgreSQL, and Entity Framework Core, following clean architecture principles and best practices.

## 🎯 Project Overview

This application provides a comprehensive blog management system with role-based access control, allowing users to create and manage blog posts, while administrators can oversee content, users, and generate reports.

## 🏗️ Architecture & Design Patterns

The application follows a clean layered architecture:

### 1. **Controller Layer** (`Controllers/`)
- Handles HTTP requests and responses
- Returns Razor Views populated with data
- Applies authorization attributes
- Delegates business logic to Services

### 2. **Service Layer** (`Services/`)
- Contains all business logic
- Enforces authorization and ownership rules
- Performs validation logic
- Uses DTOs for communication with Controllers

### 3. **Repository Layer** (`Repositories/`)
- Handles database access only
- Uses Entity Framework Core
- One repository per entity
- No business logic allowed

### 4. **DTO Layer** (`DTOs/`)
- Used to transfer data between layers
- Prevents exposing domain models
- Separate DTOs for Create, Update, and Read operations

## 📁 Project Structure

```
backend/
├── Controllers/           # MVC Controllers
├── Services/             # Business Logic Layer
├── Repositories/         # Data Access Layer
├── DTOs/                 # Data Transfer Objects
│   ├── Category/
│   ├── Post/
│   ├── Comment/
│   ├── User/
│   └── Reports/
├── Models/               # Domain Models
├── Data/                 # Database Context & Initialization
├── Views/                # Razor Views
│   ├── Shared/          # Layouts and shared views
│   ├── Account/         # Authentication views
│   ├── User/            # User dashboard views
│   ├── Admin/           # Admin management views
│   └── Post/            # Post-related views
├── wwwroot/             # Static files
└── Program.cs           # Application entry point
```

## 🧩 Core Entities

### Database Schema (PostgreSQL)
- **Users**: Application users with ASP.NET Identity
- **Categories**: Blog post categories
- **Posts**: Blog posts with rich content
- **Comments**: User comments on posts

### Relationships
- One Category → Many Posts
- One Post → Many Comments
- One User → Many Posts
- One User → Many Comments

## 🔐 Authentication & Authorization

### ASP.NET Identity Integration
- User registration and login
- Password hashing and validation
- Email confirmation support

### Role-Based Access Control
- **User Role**: Can create/edit own posts, comment on posts
- **Admin Role**: Full access to all features including user management, content moderation, and reports

### Permissions Matrix
| Feature | User | Admin |
|---------|------|-------|
| Register/Login | ✅ | ✅ |
| Create Posts | ✅ | ✅ |
| Edit Own Posts | ✅ | ✅ |
| Delete Own Posts | ✅ | ✅ |
| Comment on Posts | ✅ | ✅ |
| Manage Categories | ❌ | ✅ |
| Manage All Posts | ❌ | ✅ |
| Manage Comments | ❌ | ✅ |
| View Reports | ❌ | ✅ |

## 🚀 Key Features

### User Features
- User registration and authentication
- Create and manage personal blog posts
- Comment on published posts
- Personal dashboard with post/comment overview
- Search and browse posts by category

### Admin Features
- Complete user management (activate/deactivate users)
- Category management (CRUD operations)
- Content moderation (approve/reject comments)
- Post management (edit/delete any post)
- Comprehensive reporting system

### Content Management
- Rich text post creation with categories
- Draft/published post states
- Post versioning (creation/update timestamps)
- Comment system with moderation

### Search & Filtering
- Full-text search by post title
- Filter by category, author, date range
- Sort by date, title, author, category
- Pagination support

### Reporting System
- Posts per category statistics
- Posts per user analytics
- Most commented posts ranking
- Comments by date range analysis

## 🛠️ Technology Stack

### Backend
- **ASP.NET Core MVC** (.NET 8.0)
- **Entity Framework Core** with PostgreSQL (Npgsql)
- **ASP.NET Identity** for authentication
- **Razor Views** for UI rendering

### Database
- **PostgreSQL** with UUID primary keys
- **Entity Framework Core** for ORM
- **Database migrations** for schema management

### Frontend
- **Bootstrap 5** for responsive design
- **jQuery** for client-side interactions
- **Razor syntax** for server-side rendering

## 📖 Implementation Highlights

### Faza 1 - MVC Structure ✅
- Complete MVC implementation with proper separation
- Razor Views with meaningful content
- Controllers handling requests and returning populated views

### Faza 2 - Advanced Functionality ✅
- **Data Validation**: Server-side validation with Data Annotations
- **CRUD Operations**: Full implementation for all entities
- **Functional Processing**: Ownership checks and admin-only operations
- **Reports**: Admin-only reports with comprehensive analytics
- **Search & Filtering**: Advanced search with multiple criteria and sorting

### Clean Code Principles
- **SOLID Principles**: Single responsibility, dependency injection
- **DRY Principle**: Reusable components and patterns
- **Separation of Concerns**: Clear layer boundaries
- **Error Handling**: Comprehensive exception handling and user feedback

### Security Features
- **Input Validation**: Both client and server-side validation
- **Authorization**: Role-based access control throughout
- **CSRF Protection**: Anti-forgery tokens on forms
- **SQL Injection Prevention**: Parameterized queries via EF Core

## 🚀 Getting Started

### Prerequisites
- .NET 8.0 SDK
- PostgreSQL 12+
- Visual Studio 2022 or VS Code

### Configuration
1. Update `appsettings.json` with your PostgreSQL connection string
2. Run the application - database will be created automatically
3. Default admin account: `admin@blogplatform.com` / `Admin123!`

### Running the Application
```bash
cd backend
dotnet run
```

Navigate to `https://localhost:5001` (or your configured port)

## 📊 Sample Data

The application includes sample data for demonstration:
- Admin user account
- Sample categories (Technology, Lifestyle, Travel)
- Welcome posts to demonstrate functionality

## 🎓 Academic Compliance

This implementation fulfills university submission requirements:

- **Complete MVC Architecture**: Proper separation of concerns
- **Database Design**: Normalized schema with relationships
- **Security Implementation**: Authentication and authorization
- **Clean Code**: Well-structured, documented, and maintainable
- **Advanced Features**: Search, reports, role-based access
- **Best Practices**: Industry-standard patterns and conventions

## 📝 API Documentation

### Controllers Overview
- **HomeController**: Landing page with published posts
- **AccountController**: Authentication (login/register/logout)
- **PostController**: Post CRUD operations and search
- **CommentController**: Comment management
- **UserController**: User dashboard and personal content
- **AdminController**: Administrative functions
- **CategoryController**: Category management

### Service Layer
- **ICategoryService**: Category business logic
- **IPostService**: Post management and validation
- **ICommentService**: Comment operations
- **IUserService**: User administration
- **IReportService**: Analytics and reporting

### Repository Layer
- **ICategoryRepository**: Category data access
- **IPostRepository**: Post queries and operations
- **ICommentRepository**: Comment management
- **IUserRepository**: User data operations

## 🔄 Request Lifecycle

1. **HTTP Request** → Controller Action
2. **Controller** → Service Layer (business logic)
3. **Service** → Repository Layer (data access)
4. **Repository** → Entity Framework → Database
5. **Response** flows back through layers
6. **Controller** → Razor View rendering
7. **HTML Response** → Client

This layered approach ensures maintainability, testability, and clear separation of concerns as required for academic and professional development standards.
