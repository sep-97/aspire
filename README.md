# Microcks Aspire Application

A comprehensive .NET Aspire application that integrates Microcks API mocking platform with Keycloak authentication, providing a secure microservices environment for API development and testing.

## 🌟 Features

- **Microcks Integration**: Mock API platform for API-first development
- **Keycloak Authentication**: Centralized identity and access management
- **ASP.NET Core APIs**: RESTful services with JWT authentication
- **Blazor Web Frontend**: Interactive web interface with OpenID Connect authentication
- **PostgreSQL Database**: Persistent storage for Keycloak
- **MongoDB**: Data storage for Microcks
- **Docker Containerization**: All services run in containers
- **Health Checks**: Built-in service monitoring
- **OpenTelemetry**: Distributed tracing and metrics

## 🏗️ Architecture

```
┌─────────────────┐    ┌─────────────────┐    ┌─────────────────┐
│   Web Frontend  │◄──►│   ApiService    │◄──►│   PostgreSQL    │
│   (Blazor)      │    │   (ASP.NET)     │    │   (Keycloak DB) │
└─────────────────┘    └─────────────────┘    └─────────────────┘
         │                       │                       │
         └───────────────────────┼───────────────────────┘
                                 │
                    ┌─────────────────┐    ┌─────────────────┐
                    │    Keycloak     │    │     MongoDB     │
                    │  (Auth Server)  │    │  (Microcks DB)  │
                    └─────────────────┘    └─────────────────┘
                                 │
                    ┌─────────────────┐
                    │    Microcks     │
                    │  (API Mocking)  │
                    └─────────────────┘
```

## 🚀 Getting Started

### Prerequisites

- [.NET 10.0 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)
- [Docker Desktop](https://www.docker.com/products/docker-desktop/)
- At least 4GB RAM available for containers

### Installation

1. **Clone the repository**
   ```bash
   git clone <repository-url>
   cd microcks-aspire
   ```

2. **Build the application**
   ```bash
   dotnet build
   ```

3. **Run the application**
   ```bash
   dotnet run --project microcks-aspire.AppHost
   ```

4. **Access the applications**
   - **Web Frontend**: http://localhost:15000
   - **Keycloak Admin**: http://localhost:8081
   - **Microcks**: http://localhost:8080

## 🔐 Authentication Setup

### Keycloak Configuration

1. Open Keycloak admin console at http://localhost:8081
2. Login with credentials:
   - Username: `admin`
   - Password: `admin`

3. Create a new realm:
   - Go to "Master" dropdown → "Create realm"
   - Set realm name: `microcks`
   - Enable realm

4. Create API Client:
   - Go to "Clients" → "Create client"
   - Client ID: `microcks-api`
   - Client type: `OpenID Connect`
   - Access type: `confidential`
   - Save and note the client secret

5. Create Web Client:
   - Create another client with ID: `microcks-web`
   - Client type: `OpenID Connect`
   - Access type: `public`
   - Add redirect URIs:
     - `http://localhost:15000/*`
     - `http://localhost:15000/signin-oidc`
   - Add web origins: `http://localhost:15000`

6. Create Users:
   - Go to "Users" → "Create new user"
   - Set username and enable user
   - Go to "Credentials" tab and set a password

7. Update Configuration:
   - Update `appsettings.json` files with actual client secrets
   - Restart the application

## 📋 Services

### AppHost (microcks-aspire.AppHost)
The main orchestrator that manages all services and their dependencies.

### ApiService (microcks-aspire.ApiService)
REST API service with JWT authentication.
- **URL**: http://localhost:15001
- **Endpoints**: `/weatherforecast` (requires authentication)

### Web Frontend (microcks-aspire.Web)
Blazor Server application with OpenID Connect authentication.
- **URL**: http://localhost:15000
- **Features**: Weather forecast display, counter, user authentication

### Keycloak
Identity and access management server.
- **URL**: http://localhost:8081
- **Admin Credentials**: admin/admin

### Microcks
API mocking and testing platform.
- **URL**: http://localhost:8080

### PostgreSQL
Database for Keycloak persistence.

### MongoDB
Database for Microcks data storage.

## 🛠️ Development

### Project Structure

```
microcks-aspire/
├── microcks-aspire.AppHost/        # Main application host
├── microcks-aspire.ApiService/     # REST API service
├── microcks-aspire.Web/           # Blazor web frontend
├── microcks-aspire.ServiceDefaults/ # Shared service extensions
├── microcks-aspire.slnx           # Solution file
└── README.md                      # This file
```

### Adding New Services

1. Create a new project in the solution
2. Add project reference to AppHost
3. Configure the service in `AppHost.cs`
4. Add authentication if needed using ServiceDefaults extensions

### Configuration

Configuration is managed through `appsettings.json` files in each project:

- **ApiService**: JWT authentication settings
- **Web**: OpenID Connect settings
- **AppHost**: Service orchestration settings

## 🔍 Monitoring

The application includes built-in monitoring:

- **Health Checks**: Available at `/health` endpoints
- **OpenTelemetry**: Tracing and metrics collection
- **Aspire Dashboard**: Service monitoring (when running)

## 🧪 Testing Authentication

1. **API Testing**:
   ```bash
   # Get access token from Keycloak
   curl -X POST http://localhost:8081/realms/microcks/protocol/openid-connect/token \
     -H "Content-Type: application/x-www-form-urlencoded" \
     -d "grant_type=password&client_id=microcks-api&client_secret=YOUR_SECRET&username=YOUR_USER&password=YOUR_PASS"
   ```

2. **API Call with Token**:
   ```bash
   curl -H "Authorization: Bearer YOUR_TOKEN" \
     http://localhost:15001/weatherforecast
   ```

3. **Web Authentication**:
   - Visit http://localhost:15000
   - Click login to authenticate through Keycloak

## 🐛 Troubleshooting

### Common Issues

1. **Keycloak not starting**: Check PostgreSQL is running first
2. **Authentication fails**: Verify client secrets and realm configuration
3. **Services not accessible**: Ensure all containers are healthy
4. **Build errors**: Clean and rebuild (`dotnet clean && dotnet build`)

### Logs

Check application logs in the terminal where you ran the application, or use the Aspire dashboard for detailed service logs.

## 🤝 Contributing

1. Fork the repository
2. Create a feature branch
3. Make your changes
4. Add tests if applicable
5. Submit a pull request

## 📄 License

This project is licensed under the MIT License - see the LICENSE file for details.

## 🔗 Links

- [ASP.NET Core](https://docs.microsoft.com/en-us/aspnet/core/)
- [.NET Aspire](https://learn.microsoft.com/en-us/dotnet/aspire/)
- [Microcks](https://microcks.io/)
- [Keycloak](https://www.keycloak.org/)
- [Blazor](https://dotnet.microsoft.com/en-us/apps/aspnet/web-apps/blazor)