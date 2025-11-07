using Aspire.Hosting;

var builder = DistributedApplication.CreateBuilder(args);

var mongo = builder.AddContainer("mongo", "mongo")
    .WithVolume("microcks-data", "/data/db")
    .WithEnvironment("MONGO_INITDB_DATABASE", "microcks");

var microcks = builder.AddContainer("microcks", "microcks/microcks-uber")
    .WithEnvironment("MONGODB_URL", "mongodb://mongo:27017/microcks")
    .WithHttpEndpoint(port: 8080, targetPort: 8080, name: "http");

var postgres = builder.AddContainer("postgres", "postgres")
    .WithEnvironment("POSTGRES_DB", "keycloak")
    .WithEnvironment("POSTGRES_USER", "keycloak")
    .WithEnvironment("POSTGRES_PASSWORD", "password")
    .WithVolume("keycloak-data", "/var/lib/postgresql");

var keycloak = builder.AddContainer("keycloak", "quay.io/keycloak/keycloak:latest")
    .WithEnvironment("KEYCLOAK_ADMIN", "admin")
    .WithEnvironment("KEYCLOAK_ADMIN_PASSWORD", "admin")
    .WithEnvironment("KC_DB", "postgres")
    .WithEnvironment("KC_DB_URL", "jdbc:postgresql://postgres:5432/keycloak")
    .WithEnvironment("KC_DB_USERNAME", "keycloak")
    .WithEnvironment("KC_DB_PASSWORD", "password")
    .WithArgs("start-dev")
    .WithHttpEndpoint(port: 8081, targetPort: 8080, name: "http")
    .WithHttpHealthCheck("/health/ready")
    .WaitFor(postgres);

var apiService = builder.AddProject<Projects.microcks_aspire_ApiService>("apiservice")
    .WithHttpHealthCheck("/health");

builder.AddProject<Projects.microcks_aspire_Web>("webfrontend")
    .WithExternalHttpEndpoints()
    .WithHttpHealthCheck("/health")
    .WithReference(apiService)
    .WaitFor(apiService);

builder.Build().Run();
