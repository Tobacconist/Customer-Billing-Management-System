#  Customer Billing Management System

> A desktop application developed to automate and manage customer billing and payment instructions. 

This project was developed during my software engineering internship to gain hands-on experience with **C# Windows Forms**, **Entity Framework**, and relational database management. It focuses on managing subscriber data and ensuring strict logical constraints are met when adding or removing automatic payment instructions.

##  Key Features & Business Logic

* **Full CRUD Operations:** Built an administrative dashboard (`AdminEkran`) to seamlessly Create, Read, Update, and Delete customer records from a SQL Server database.
* **Data Access Layer (DAL):** Separated database queries into a dedicated `TalimatDal` class to keep the code organized, modular, and maintainable.
* **Form Validations & Constraints:** Programmed business logic to check constraints before executing actions. For example, a user cannot add an automatic payment instruction if they don't have an active bill, and duplicate instructions are prevented.
* **Interactive UI/UX:** Designed intuitive forms where data selected from a DataGridView automatically populates input fields for quick and easy editing.

##  Built With

* **Language:** C#
* **Framework:** .NET Framework (Windows Forms)
* **ORM:** Entity Framework 6 (ADO.NET foundations)
* **Database:** SQL Server (Database: `TalimatList`)

##  Development Process & Observations

One of the main challenges during this project was establishing a smooth connection between the Windows Forms UI and the SQL database using Entity Framework. By configuring a robust context class (`TalimatContext`) and separating my database operations into a Data Access Layer, I achieved a clean and efficient data flow. Additionally, debugging the validation rules for the `TalimatEkle` (Add Order) feature significantly improved my problem-solving skills.

##  Screenshots

*(Projenin çalıştığını gösteren 1-2 ekran görüntüsünü buraya ekleyebilirsin. Elindeki eski fotoğrafları veya staj raporundaki görüntüleri kullanabilirsin.)*

##  How to Run Locally

1. Clone the repository to your local machine.
2. Open the `.sln` file in **Visual Studio**.
3. Ensure the `EntityFramework` NuGet package (by Microsoft) is installed.
4. Check the `App.config` file to ensure the connection string points to your LocalDB.
5. Press `F5` to run the application.
