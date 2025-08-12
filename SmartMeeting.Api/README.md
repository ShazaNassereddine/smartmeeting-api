# SmartMeeting API

This is an ASP.NET Core Web API for managing users in a Smart Meeting system.

## Features
- Add new users
- Get list of users
- Get user by ID
- Update and delete users

## How to Run
1. Clone the repository.
2. Navigate to the `SmartMeeting.Api` folder.
3. Run `dotnet build` then `dotnet run`.
4. The API will be available at `http://localhost:5277`.

## Endpoints
- **POST** `/api/users` → Add new user
- **GET** `/api/users` → Get all users
- **GET** `/api/users/{id}` → Get user by ID
- **PUT** `/api/users/{id}` → Update user
- **DELETE** `/api/users/{id}` → Delete user
