# Projects Management

A comprehensive project management application built with C# Windows Forms for Company (Design & Management Engineering), featuring secure authentication, role-based permissions, and hierarchical project organization.

## 📋 Table of Contents
- [Features](#-features)
- [Technical Architecture](#-technical-architecture)
- [Installation & Setup](#-installation--setup)
- [User Roles & Permissions](#-user-roles--permissions)
- [Application Workflow](#-application-workflow)
- [Security Features](#-security-features)
- [Development](#-development)

## 🚀 Features

### 🔐 Authentication System
- **Secure Login**: Email and password-based authentication with BCrypt hashing
- **Remember Me**: Persistent login with encrypted cookie storage (30-day expiration)
- **Auto-Login**: Automatic authentication on application startup
- **First-Time Password Change**: Mandatory password update on initial login
- **Session Management**: Proper logout with credential clearing

### 👥 User Management (Admin Only)
- **User CRUD Operations**: Create, read, update, delete user accounts
- **Role Assignment**: Admin/Member role management
- **Permission Configuration**: Granular access control for regions, projects, items, and contracts
- **User Profile Management**: Photo upload, password change, profile viewing

### 🏗️ Project Organization Structure
```
Regions
├── Project A
│   ├── DMC
│   │   ├── Contract 1
│   │   │   ├── soft copy
│   │   │   │   ├── 1-Shop dwg
│   │   │   │   ├── 2-As Built
│   │   │   │   └── ...
│   │   │   ├── scan
│   │   │   │   ├── 1-Shop dwg
│   │   │   │   └── ...
│   │   │   └── Logs
│   │   │       └── *.xlsx files
│   │   └── Contract 2
│   │       └── ...
│   └── CURVE
│       └── ...
└── Project B
    └── ...
```

### 📁 File Management
- **Automatic Folder Creation**: System creates required subfolders (soft copy, scan, Logs) for new contracts
- **File Navigation**: Direct access to project folders and files
- **Log File Matching**: Intelligent Excel file detection based on item names
- **Cross-Platform File Opening**: Support for Windows Explorer integration

### ⭐ Favorites System
- **Multi-Level Favorites**: Save favorite regions, projects, and contracts
- **Visual Indicators**: Star icons for favorite items
- **Right-Click Context Menus**: Easy add/remove favorites
- **Persistent Storage**: Database-backed favorites with user-specific storage

### 🔍 Search & Navigation
- **Project Search**: Real-time filtering within regions
- **Breadcrumb Navigation**: Clear path indication
- **Responsive UI**: Adaptive layout for different screen sizes
- **Sidebar Animation**: Smooth expand/collapse with 50 FPS animation

### ⚙️ Settings & Configuration
- **Reload Projects**: Refresh project data from database
- **User Settings Persistence**: Sidebar state, UI preferences
- **Database Maintenance**: Automatic folder creation and cleanup

## 🏛️ Technical Architecture

### Technology Stack
- **Frontend**: Windows Forms (.NET 8.0)
- **Backend**: C# with ADO.NET
- **Database**: SQL Server (LocalDB/Express)
- **Security**: BCrypt password hashing
- **UI Framework**: Custom Windows Forms with modern styling

### Project Structure
- The project consists of multiple C# source files implementing the UI and backend logic.
- Key files include Program.cs (entry point), Form1.cs (main form), LoginForm.cs (authentication), and DatabaseHelper.cs (database operations).
- The project uses Windows Forms for UI and SQL Server for data storage.

### UI Components
- **Sidebar Navigation**: Collapsible menu with icons and animations
- **Content Panel**: Scrollable main content area
- **Top Search Panel**: Context-aware search and navigation buttons
- **Flow Layout Panels**: Responsive button grids for projects and contracts
- **Context Menus**: Right-click menus for favorites and actions

## 🚀 Installation & Setup

### Prerequisites
- **Operating System**: Windows 10/11
- **.NET Runtime**: .NET 8.0 or later
- **Database**: SQL Server Express (AHMED\SQLEXPRESS)
- **Development**: Visual Studio 2022 (for development)

### Installation Steps
1. **Clone/Download**: Get the project files
2. **Database Setup**: Ensure SQL Server is running
3. **Build**: Run `dotnet build` or build in Visual Studio
4. **Run**: Execute `dotnet run` or run from Visual Studio

### Default Admin Account
- **Email**: `admin@example.com`
- **Password**: `admin123` (change on first login)

### Database Initialization
The application automatically:
- Creates `ProjectManagerDB` database if not exists
- Creates required tables
- Inserts default admin user
- Runs database migrations for schema updates

## 👤 User Roles & Permissions

### Admin Role
- **Full Access**: All regions, projects, items, and contracts
- **User Management**: Create, edit, delete users
- **System Settings**: Reload projects, view system data
- **Profile Management**: Change own password and photo

### Member Role
- **Restricted Access**: Based on assigned permissions
- **Region Filtering**: Only see allowed regions
- **Project Access**: Limited to specific projects
- **Item Permissions**: Access to specific document types
- **Contract Restrictions**: Limited contract visibility

### Permission Types

#### Region Permissions
- `"All"`: Access to all regions
- `"Specific Region"`: Single region access

#### Project Permissions
- `"All"`: Access to all projects in allowed regions
- `"Project1,Project2"`: Comma-separated project list

#### Item Permissions (22 Types)
1. 1-Shop dwg
2. 2-As Built
3. 3-Transmittal
4. 4-Letters
5. 5-Quantity Survey
6. 6-RFI
7. 7-RFA
8. 8-Material Submittal
9. 9-Document Submittal
10. 10-MOM
11. 11-CVI
12. 12-Variation Order
13. 13-Variation Instruction
14. 14-Inspection Request
15. 15-MIR
16. 16-NCR
17. 17-CPR
18. 18-Start New Activity
19. 19-Site Instruction
20. 20-SWI
21. 21-Safety Violation
22. 22-Daily Report

#### Contract Permissions
- `"All"`: Access to all contracts in allowed projects
- `"Contract1,Contract2"`: Specific contract access

## 🔄 Application Workflow

### 1. Authentication
1. User enters email/password
2. System validates credentials against database
3. On first login: Force password change
4. Load user permissions and favorites

### 2. Main Interface
1. Display welcome screen with favorites
2. Sidebar navigation: Home, Projects, Management (admin), Settings
3. Top bar: User photo, search (context-dependent)

### 3. Project Navigation
1. **Region Selection**: Choose from available regions
2. **Project Selection**: Browse projects within region
3. **DMC/CURVE Selection**: Choose document management category
4. **Contract Selection**: Select specific contract
5. **Item Selection**: Choose document type (Shop dwg, As Built, etc.)
6. **File Access**: Open soft copy, scan folders, or log files

### 4. File Operations
- **Folder Opening**: Direct Windows Explorer integration
- **Log File Detection**: Smart Excel file matching
- **Automatic Folder Creation**: Missing folders created on demand

## 🔒 Security Features

### Password Security
- **BCrypt Hashing**: Industry-standard password hashing
- **First Login Enforcement**: Mandatory password change
- **Plain Text Migration**: Automatic hashing of legacy passwords
- **Secure Storage**: Hashed passwords in SQL Server

### Access Control
- **Role-Based Security**: Admin vs Member permissions
- **Granular Permissions**: Region, project, item, contract levels
- **UI Filtering**: Disabled/grayed controls for unauthorized access
- **Database-Level Security**: Permission checks before data access

### Session Management
- **Cookie-Based Remember Me**: Encrypted credential storage
- **Auto-Login**: Seamless authentication on startup
- **Secure Logout**: Complete session cleanup
- **Timeout Handling**: Proper application exit on close

## 💻 Development

### Building the Project
```bash
# Restore dependencies
dotnet restore

# Build project
dotnet build

# Run application
dotnet run
```

### Development Environment
- **IDE**: Visual Studio 2022
- **Target Framework**: .NET 8.0
- **Windows Forms**: Modern UI with custom styling
- **Database**: SQL Server Express for development

### Key Development Files
- `Form1.cs`: Main application logic (2000+ lines)
- `DatabaseHelper.cs`: Data access layer
- `LoginForm.cs`: Authentication UI
- `UserManagementPage.cs`: Admin user management

### Code Organization
- **Separation of Concerns**: UI, business logic, data access
- **Error Handling**: Try-catch blocks with user-friendly messages
- **Resource Management**: Proper disposal of database connections
- **UI Responsiveness**: Non-blocking operations with proper threading