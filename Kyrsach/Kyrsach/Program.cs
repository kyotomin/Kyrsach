namespace Kyrsach
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            PostgresServer postgresServer = new PostgresServer();

            try
            {
                postgresServer.StartAsync().GetAwaiter().GetResult();

                Database database = new Database(postgresServer.ConnectionString);
                database.Initialize();

                string schemaPath = Path.Combine(
                    AppContext.BaseDirectory,
                    "schema.sql"
                );

                database.InitializeSchema(schemaPath);
                string seedPath = Path.Combine(
                    AppContext.BaseDirectory,
                    "seed.sql"
                );

                database.InitializeSeed(seedPath);

                Application.Run(new Form1(database));
            }
            finally
            {
                postgresServer.DisposeAsync().AsTask().GetAwaiter().GetResult();
            }
        }
    }
}