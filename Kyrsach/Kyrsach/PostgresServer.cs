using MysticMind.PostgresEmbed;

namespace Kyrsach
{
    public class PostgresServer : IAsyncDisposable
    {
        private readonly PgServer server;

        public string ConnectionString => server.ConnectionString;

        public PostgresServer()
        {
            server = new PgServer(new PgServerOptions
            {
                PgVersion = "18",
                InstanceName = "prodesk"
            });
        }

        public Task StartAsync()
        {
            return server.StartAsync();
        }

        public ValueTask DisposeAsync()
        {
            return server.DisposeAsync();
        }
    }
}