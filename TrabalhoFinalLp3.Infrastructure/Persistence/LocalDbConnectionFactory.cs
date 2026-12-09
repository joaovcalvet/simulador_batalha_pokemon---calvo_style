using System;
using System.Data.SqlClient;
using System.IO;

namespace TrabalhoFinalLp3.Infrastructure.Persistence
{
    public sealed class LocalDbConnectionFactory
    {
        private readonly string connectionString;

        public LocalDbConnectionFactory()
            : this(GetDatabasePath())
        {
        }

        public LocalDbConnectionFactory(string databaseFilePath)
        {
            if (string.IsNullOrWhiteSpace(databaseFilePath))
                throw new ArgumentException("O caminho do banco é obrigatório.", nameof(databaseFilePath));

            connectionString = new SqlConnectionStringBuilder
            {
                DataSource = @"(LocalDB)\MSSQLLocalDB",
                AttachDBFilename = databaseFilePath,
                IntegratedSecurity = true
            }.ConnectionString;
        }

        public SqlConnection CreateConnection()
        {
            return new SqlConnection(connectionString);
        }

        private static string GetDatabasePath()
        {
            string projectDirectory = Path.GetFullPath(Path.Combine(Directory.GetCurrentDirectory(), @"..\..\"));
            return Path.Combine(projectDirectory, "bin", "Debug", "Projeto", "BD", "Pokemon.mdf");
        }
    }
}
