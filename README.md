## Book API

This is a simple RESTful API built with ASP.NET Core for managing a collection of books. It uses Entity Framework Core to interact with a SQL Server database, providing features like creating, retrieving, and deleting books.

## Features

Add a book to the database
List all books
Retrieve a specific book by its ID
Delete a book by its ID

## Requirements

.NET 6 
SQL Server or a compatible database
Visual Studio or any other C# IDE

## Installation
### Step 1: 

dotnet new webapi -n BookManagementAPI
cd BookManagementAPI

### Step 2: Install the required libraries

Make sure you have the necessary libraries for Entity Framework Core and SQL Server.

dotnet add package Microsoft.EntityFrameworkCore.SqlServer
dotnet add package Microsoft.EntityFrameworkCore.Tools

### Step 3: Configure the database connection

In the appsettings.json file, configure your database connection string:

```
 "ConnectionStrings": {
    "DefaultConnection": "Server=.;Database=BookManagementDB;Trusted_Connection=true;TrustServerCertificate=true;MultipleActiveResultSets=true"
  }
```

### Step 4: Run the migrations (if using EF Core)
dotnet ef migrations add InitialCreate
dotnet ef database update

### Step 5: Run the application

Run the application:

dotnet run


Your API will be available at http://localhost:5052 or https://localhost:7284.

### API Endpoints
1. GET: Retrieve All Books

Route: GET /api/books

Description: Retrieves all books from the database.

Request: No input required.

Response: A list of all books in the system.

Example Request:

Method: GET

URL: http://localhost:5052/api/books
```
Example Response:
[
    {
        "id": 1,
        "title": "Book Title 1",
        "author": "Author 1",
        "isbn": "978-3-16-148410-0",
        "publishedDate": "2022-01-01T00:00:00",
        "description": "Description of the first book",
        "createdAt": "2022-01-01T00:00:00",
        "updatedAt": "2022-01-01T00:00:00"
    },
    {
        "id": 2,
        "title": "Book Title 2",
        "author": "Author 2",
        "isbn": "978-1-23-456789-0",
        "publishedDate": "2021-05-15T00:00:00",
        "description": "Description of the second book",
        "createdAt": "2021-05-15T00:00:00",
        "updatedAt": "2021-05-15T00:00:00"
    }
]
```
2. GET: Retrieve a Specific Book by ID

Route: GET /api/books/{id}

Description: Retrieves the details of a specific book by its ID.

Request: Provide the book ID as a parameter in the URL.

Response: The book data for the given ID.

Example Request:

Method: GET

URL: http://localhost:5052/api/books/1
```
Example Response:
{
    "id": 1,
    "title": "Book Title 1",
    "author": "Author 1",
    "isbn": "978-3-16-148410-0",
    "publishedDate": "2022-01-01T00:00:00",
    "description": "Description of the first book",
    "createdAt": "2022-01-01T00:00:00",
    "updatedAt": "2022-01-01T00:00:00"
}
```
3. POST: Create a New Book

Route: POST /api/books

Description: Adds a new book to the database.

Request Body: Send the book details as JSON.

Example Request:

Method: POST

URL: http://localhost:5052/api/books
```
Body (raw JSON):

{
    "title": "New Book Title",
    "author": "New Author",
    "isbn": "978-0-12-345678-9",
    "publishedDate": "2023-10-01T00:00:00",
    "description": "Description of the new book"
}

Example Response:
{
    "id": 3,
    "title": "New Book Title",
    "author": "New Author",
    "isbn": "978-0-12-345678-9",
    "publishedDate": "2023-10-01T00:00:00",
    "description": "Description of the new book",
    "createdAt": "2023-10-01T00:00:00",
    "updatedAt": "2023-10-01T00:00:00"
}
```
4. DELETE: Delete a Book by ID

Route: DELETE /api/books/{id}

Description: Deletes a specific book from the database.

Request: Provide the book ID as a parameter in the URL.

Response: No content (204).

Example Request:

Method: DELETE

URL: http://localhost:5052/api/books/1

Example Response:

Status: 204 No Content

Body: None (the book is deleted).


### Conclusion

This API provides a simple and flexible way to manage books. It supports CRUD operations and is ready for use in a production environment. You can use Postman to test the API by sending sample requests and checking the responses.