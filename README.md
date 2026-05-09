# BookStore Management System using ADO.NET

## Overview
This project is a simple console-based BookStore Management System developed using ADO.NET and SQL Server.

The application demonstrates:
- Database Connectivity
- CRUD Operations
- Stored Procedures
- SqlDataReader
- SqlDataAdapter
- DataSet and DataTable
- SQL Injection Prevention using Parameterized Queries

---

## Technologies Used

- C#
- ADO.NET
- SQL Server
- Visual Studio
- SQL Server Management Studio (SSMS)

---

## Features

### CRUD Operations
- Add Book
- View Books
- Update Book
- Delete Book

### Database Features
- SqlConnection
- SqlCommand
- Stored Procedures
- SqlDataReader
- SqlDataAdapter
- DataSet
- DataTable

### Security
- SQL Injection Prevention using parameterized queries

---

## Database Used

### Database Name
```sql
BookStoreDB
```

### Table Name
```sql
Books
```

---

## Stored Procedures

- AddBook
- UpdateBook
- DeleteBook

---

## Project Structure

```text
BookStoreADO
│
├── Book.cs
├── DatabaseHelper.cs
├── Program.cs
├── BookStoreADO.csproj
├── BookStoreADO.sln
└── BookStoreADO.sql
```

---

## Sample Console Output

```text
Book Added Successfully

Books List:

1 | Atomic Habits | James Clear | 450.00 | 10
2 | Rich Dad Poor Dad | Robert Kiyosaki | 399.00 | 15
3 | The Alchemist | Paulo Coelho | 299.00 | 20
4 | Clean Code | Robert Martin | 550.00 | 8

Book Updated Successfully

Book Deleted Successfully
```

---

## Learning Outcomes

- Understanding ADO.NET architecture
- Working with connected and disconnected environments
- Implementing Stored Procedures
- Handling SQL Server database operations
- Preventing SQL Injection attacks

---

## Author

Giridhar Gopal
