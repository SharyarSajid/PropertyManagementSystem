# Property Management System

The purpose of this project is to create a comprehensive property management system that maintains records of properties, their details, and payments (including installments and down payments). This system assists real estate agents or property managers in tracking their daily activities.

## 🚀 Key Features

- **User Authentication:** Secure Login and Signup system for account management.
- **Dashboard:** An overview of the system providing a summary of available properties and recent payments.
- **Property Management:** Add, edit, and manage properties along with their complete details (such as Area, Price, etc.).
- **Payment Tracking:** Keep records of client payments and property installments (`PropertyPaymentController` and `PaymentController`).
- **Reports & Views:** Property and payment data are easily accessible through various views.

## 🛠️ Technologies Used

- **Framework:** ASP.NET Core MVC (.NET 10.0)
- **Database ORM:** Entity Framework Core 10.0
- **Database:** SQL Server
- **Frontend/UI:** HTML, CSS, Bootstrap 5.3.8, Razor Views (`.cshtml`)
- **Language:** C#

## ⚙️ Setup Instructions

1. **Open the Project:**
   Open the project in Visual Studio or your preferred IDE (like Visual Studio Code).

2. **Database Connection Setup:**
   Open the `appsettings.json` file and update the `DefaultConnection` string with your SQL Server reference (Server name and Database name).

3. **Apply Migrations (Create Database):**
   Open the **Package Manager Console (PMC)** in Visual Studio and run the following command:
   ```text
   Update-Database
   ```
   Or if using the *.NET CLI*:
   ```bash
   dotnet ef database update
   ```

4. **Run the Project:**
   Press the 'Run' (F5) button from Visual Studio or type `dotnet run` in the terminal. The app will open in your default browser at the Account/Login page.

## 📁 Project Structure

- `Controllers/`: Contains the backend logic and request handling code (e.g., `AccountController`, `PropertyController`, `PaymentController`).
- `Models/`: Defines the database table structures and data models (e.g., `Property`, `Payment`, `Login`, `Signup`).
- `Views/`: User Interface (UI) visual files (`.cshtml`) that form the website's frontend display.
- `Data/`: Contains `ApplicationDbContext` and database-related configurations.
