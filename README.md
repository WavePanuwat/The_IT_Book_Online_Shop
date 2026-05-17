## The IT Book Online Shop API 

Overview This project is a RESTful API built with ASP.NET Core 8.0 that allows users to:
- Register and login
- View a list of The IT book online shop from external API
- Like books and store them in a database


Tech Stack
- ASP.NET Core Web API (.NET 8)
- Entity Framework Core
- HttpClient (External API)
- Swagger,Postman (API testing)
- BCrypt (Password hashing)
- SQLite

Tools
- Visual Studio Community
- DB Browser for SQLite


How to Run
1. Clone Repository
```bash
git clone https://github.com/WavePanuwat/The_IT_Book_Online_Shop.git
cd The_IT_Book_Online_Shop
```
2. Install Dependencies
```bash
dotnet restore
```
3. Setup Database
```bash
dotnet ef database update
```
4. Run Application
```bash
dotnet run
```


Application URL

The application can be accessed using the following URL:

Swagger UI:
- http://localhost:5106/swagger

Postman :

- POST http://localhost:5106/register 
- POST http://localhost:5106/login
- GET http://localhost:5106/books
- POST http://localhost:5106/user/like


External API
- https://api.itbook.store/1.0/search/mysql


API Endpoints
1. Register
POST `/register`

Request:
```json
{
  "username": "test",
  "password": "123456",
  "fullname": "Test User"
}
```

Response:
```json
{
  "id": 1,
  "username": "test",
  "fullname": "Test User"
}
```


Error Response:
Status: 400 Bad Request
```json
{
  "Username already exists"
}
```

2. Login
POST `/login`

Request:
```json
{
  "username": "test",
  "password": "123456"
}
```

Response:
```json
{
  "id": 1,
  "username": "test",
  "fullname": "Test User"
}
```

Error Response:
Status: 401 Unauthorized
```json
{
  "Invalid username or password"
}
```


3. Books
GET `/books`
- Data is fetched from external API
- Sorted alphabetically (A-Z) by title

Response:
```json
{
  "success": true,
  "data": [
    {
      "bookId": "9781484236552",
      "title": "ASP.NET Core Web API",
      "subtitle": "Build REST APIs with .NET 8",
      "price": "$42.99",
      "image": "",
      "url": "https://itbook.store/books/9781484236552"
    },
    {
      "bookId": "7781430262855",
      "title": "Entity Framework Core Guide",
      "subtitle": "Learn EF Core",
      "price": "$28.99",
      "image": "",
      "url": "https://itbook.store/books/7781430262855"
    }
  ]
}
```


External API Error
Status: 500 Internal Server Error
```json
{
  "success": false,
  "message": "External API unavailable",
  "error": "No such host is known. (api.itbook.store:443)"
}
```


4. Like Book
POST `/user/like`

Request:
```json
{
  "userId": 1,
  "bookId": "9781449374020"
}
```

Response:
```json
"Liked successfully"
```

Error Response:
Status: 400 Bad Request
```json
"User not found"
```

Duplicate Like
Status: 400 Bad Request
```json
"Book already liked"
```

Database

Users Table
| Column    | Type            |
| --------- | --------------- |
| Id        | int             |
| Username  | string          |
| Password  | string (hash)   |
| Fullname  | string          |
| CreatedAt | datetime        |


LikeBooks Table
| Column    | Type            |
| --------- | --------------- |
| Id        | int             |
| UserId    | int (FK)        |
| BookId    | string          |
| CreatedAt | datetime        |


Error and exception handling
- Username already exists during registration
- Invalid login credentials
- User not found when liking a book
- Duplicate book like prevention

- 400 Bad Request → invalid input / duplicate data / Not Found
- 401 Unauthorized → invalid login
- 500 Internal Server Error → Unexpected server or external API failure


Notes
- SQLite is used as the database for simplicity. The database file is stored as `app.db`.
- API testing can be done via Swagger UI or Postman.
- Ensure that ports 5106 (HTTP) and are available before running the project.
- Passwords are securely hashed using BCrypt to ensure basic security for user authentication.
- External book data is retrieved from a third-party API: https://api.itbook.store/1.0/search/mysql.



External API Issue
- The external API (https://api.itbook.store/1.0/search/mysql) is currently unavailable.The domain cannot be resolved (DNS_PROBE_FINISHED_NXDOMAIN), which means the API has been shut down or the domain no longer exists.
- Therefore, mock data has been provided for testing purposes via GetMockBooks().


How to test with Mock Data
1. Open folder `Services`
2. Open file `BookService.cs`
3. Uncomment line 19
```csharp
// return new { success = true, data = GetMockBooks() };
```
4. Run the application


