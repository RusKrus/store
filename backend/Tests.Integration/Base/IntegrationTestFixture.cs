using System.Data.Common;
using DotNet.Testcontainers.Builders;
using DotNet.Testcontainers.Containers;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Npgsql;
using Respawn;
using Store.Infrastructure.Persistence;
using Testcontainers.PostgreSql;
using Testcontainers.RabbitMq;

namespace Tests.Integration.Base;

public class IntegrationTestFixture : IAsyncLifetime
{
    private const string RustFsAccessKey = "integration-test-access-key";
    private const string RustFsSecretKey = "integration-test-secret-key";
    private const ushort RustFsPort = 9000;

    private static readonly PostgreSqlContainer PsqlContainer = new PostgreSqlBuilder("postgres:latest")
        .WithDatabase("store")
        .WithUsername("postgres")
        .WithPassword("5432")
        .Build();

    private static readonly RabbitMqContainer RabbitMqContainer = new RabbitMqBuilder("rabbitmq:4-management")
        .WithPortBinding("8080", true)
        .WithUsername("store_user")
        .WithPassword("store_password")
        .Build();

    private static readonly IContainer RustFsContainer = new ContainerBuilder("docker.io/rustfs/rustfs:1.0.0")
        .WithEnvironment("RUSTFS_ACCESS_KEY", RustFsAccessKey)
        .WithEnvironment("RUSTFS_SECRET_KEY", RustFsSecretKey)
        .WithEnvironment("RUSTFS_ADDRESS", $":{RustFsPort}")
        .WithEnvironment("RUSTFS_VOLUMES", "/data")
        .WithEnvironment("RUSTFS_CONSOLE_ENABLE", "false")
        .WithPortBinding(RustFsPort, true)
        .WithWaitStrategy(Wait
            .ForUnixContainer()
            .UntilHttpRequestIsSucceeded(request =>
                request.ForPort(RustFsPort).ForPath("/health")))
        .Build();

    private Respawner _respawner = null!;

    private DbConnection _dbConnection = null!;

    public TestApplicationFactory Factory { get; private set; } = null!;

    public HttpClient Client { get; private set; } = null!;

    public async Task InitializeAsync()
    {
        await PsqlContainer.StartAsync();
        await RabbitMqContainer.StartAsync();
        await RustFsContainer.StartAsync();

        var rustFsContainerUrl = new UriBuilder(
            "http",
            RustFsContainer.Hostname,
            RustFsContainer.GetMappedPublicPort()
        ).Uri.ToString();

        Factory = new TestApplicationFactory(
            PsqlContainer.GetConnectionString(),
            RabbitMqContainer.GetConnectionString(),
            rustFsContainerUrl,
            RustFsAccessKey,
            RustFsSecretKey);

        Client = Factory.CreateClient();

        await using (var scope = Factory.Services.CreateAsyncScope())
        {
            var dbContext = scope.ServiceProvider.GetRequiredService<StoreContext>();
            await dbContext.Database.MigrateAsync();
        }

        _dbConnection = new NpgsqlConnection(PsqlContainer.GetConnectionString());
        await _dbConnection.OpenAsync();
        await InitializeRespawnAsync();
    }

    public async Task ResetDatabaseAsync()
    {
        await _respawner.ResetAsync(_dbConnection);
    }

    private async Task InitializeRespawnAsync()
    {
        _respawner = await Respawner.CreateAsync(_dbConnection, new RespawnerOptions
        {
            SchemasToInclude = ["public"],
            DbAdapter = DbAdapter.Postgres
        });
    }

    public async Task DisposeAsync()
    {
        await Factory.DisposeAsync();
        await PsqlContainer.DisposeAsync();
        await RabbitMqContainer.DisposeAsync();
        await RustFsContainer.DisposeAsync();
        await _dbConnection.DisposeAsync();
        Client.Dispose();
    }
}