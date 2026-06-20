
## Authentication Flow


1. User sends credentials (Username and Password) to `/api/Auth/login`.

2. The API validates the credentials.

3. If credentials are valid:

   * A JWT Access Token is generated.
   * A Refresh Token is generated.
   * Both tokens are returned to the client.

4. The client includes the JWT token in the Authorization header:

   `Authorization: Bearer <token>`

5. Protected APIs validate the JWT token and authorize the request based on user roles.

6. When the access token expires, the client calls `/api/Auth/refresh` using the refresh token to obtain a new access token.


## Environment Setup

### Prerequisites

* .NET 8 SDK
* SQL Server Express
* Visual Studio 2022
* Docker Desktop

### Clone Repository

```bash
git clone <repository-url>
cd ProductManagementAPI
```

### Configure Database

Update the connection string in `appsettings.json`.

```json
"ConnectionStrings": {
  "DefaultConnection": "Server=DESKTOP-XXX\\SQLEXPRESS;Database=ProductManagementDb;Trusted_Connection=True;TrustServerCertificate=True"
}
```

### Apply Migrations

```powershell
Add-Migration InitialCreate
Update-Database
```

### Run Application

```powershell
dotnet run
```

Swagger UI:

```text
http://localhost:8080/swagger/index.html
```

## Deployment Procedure

### Docker Image Build

```bash
docker build -t productmanagementapi .
```

### Run Container

```bash
docker run -d -p 8080:8080 productmanagementapi
```

### Docker Compose

```bash
docker compose up -d
```

### Verify Deployment

Open Swagger UI:

```text
http://localhost:8080/swagger/index.html
```

### Monitor Container

```bash
docker ps
docker logs <container-id>
```
### Logging

- Implemented structured logging using Serilog
- Logs are written to Console and rolling file sink
- Exceptions are captured in ExceptionMiddleware
- Daily log files are stored under Logs folder

