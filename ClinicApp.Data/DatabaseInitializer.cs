using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Text;

namespace ClinicApp.Data
{
   
    public static class DatabaseInitializer
    {
        public const string DatabaseName = "ClinicDB";

        
        private static readonly string[] CandidateServers =
        {
            ".",
            @".\SQLEXPRESS",
            @"(localdb)\MSSQLLocalDB",
            "localhost",
            Environment.MachineName,
            Environment.MachineName + @"\SQLEXPRESS"
        };

        public static string EnsureDatabase(string preferredServer)
        {
            var servers = new List<string>();
            if (!string.IsNullOrWhiteSpace(preferredServer))
                servers.Add(preferredServer.Trim());
            foreach (string s in CandidateServers)
                if (!servers.Exists(x => string.Equals(x, s, StringComparison.OrdinalIgnoreCase)))
                    servers.Add(s);

            var errors = new StringBuilder();

            foreach (string server in servers)
            {
                string masterCs = BuildConnectionString(server, "master");
                try
                {
                    using (var conn = new SqlConnection(masterCs))
                    {
                        conn.Open();
                    }
                }
                catch (Exception ex)
                {
                    errors.AppendLine("• " + server + " — " + FirstLine(ex.Message));
                    continue;
                }

                
                CreateDatabaseIfMissing(masterCs);
                string clinicCs = BuildConnectionString(server, DatabaseName);
                CreateTablesAndSeed(clinicCs);
                return clinicCs;
            }

            throw new InvalidOperationException(
                "Heç bir SQL Server-ə qoşulmaq mümkün olmadı. Yoxlanılan serverlər:\n" +
                errors +
                "\nSQL Server xidmətinin işlədiyini yoxlayın (services.msc → SQL Server) " +
                "və ya SSMS-də qoşulduğunuz server adını App.config-dəki \"Server\" sahəsinə yazın.");
        }

        private static string BuildConnectionString(string server, string database)
        {
            var b = new SqlConnectionStringBuilder
            {
                DataSource = server,
                InitialCatalog = database,
                IntegratedSecurity = true,
                ConnectTimeout = 5
            };
            return b.ConnectionString;
        }

        private static void CreateDatabaseIfMissing(string masterCs)
        {
            using (var conn = new SqlConnection(masterCs))
            using (var cmd = new SqlCommand(
                "IF DB_ID(@name) IS NULL EXEC('CREATE DATABASE [" + DatabaseName + "]');", conn))
            {
                cmd.Parameters.AddWithValue("@name", DatabaseName);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        private static void CreateTablesAndSeed(string clinicCs)
        {
            const string createSpecialties = @"
IF OBJECT_ID(N'dbo.Specialties', N'U') IS NULL
CREATE TABLE dbo.Specialties
(
    SpecialtyId INT IDENTITY(1,1) PRIMARY KEY,
    Name        NVARCHAR(50) NOT NULL UNIQUE
);";

            const string createDoctors = @"
IF OBJECT_ID(N'dbo.Doctors', N'U') IS NULL
CREATE TABLE dbo.Doctors
(
    DoctorId    INT IDENTITY(1,1) PRIMARY KEY,
    FullName    NVARCHAR(100) NOT NULL,
    Fee         DECIMAL(10,2) NOT NULL CHECK (Fee > 0),
    Experience  INT NOT NULL DEFAULT 0,
    SpecialtyId INT NOT NULL FOREIGN KEY REFERENCES dbo.Specialties(SpecialtyId)
);";

            const string seed = @"
IF NOT EXISTS (SELECT 1 FROM dbo.Specialties)
BEGIN
    INSERT INTO dbo.Specialties (Name) VALUES (N'Kardioloq'), (N'Nevroloq'), (N'Pediatr');
END;

IF NOT EXISTS (SELECT 1 FROM dbo.Doctors)
BEGIN
    DECLARE @k INT = (SELECT SpecialtyId FROM dbo.Specialties WHERE Name = N'Kardioloq');
    DECLARE @n INT = (SELECT SpecialtyId FROM dbo.Specialties WHERE Name = N'Nevroloq');
    DECLARE @p INT = (SELECT SpecialtyId FROM dbo.Specialties WHERE Name = N'Pediatr');

    IF @k IS NOT NULL AND @n IS NOT NULL AND @p IS NOT NULL
    INSERT INTO dbo.Doctors (FullName, Fee, Experience, SpecialtyId) VALUES
    (N'Əli Həsənov',     60.00, 12, @k),
    (N'Leyla Quliyeva',  45.50,  7, @n),
    (N'Rəşad Məmmədov',  50.00,  9, @k),
    (N'Günay Əliyeva',   35.00,  4, @p),
    (N'Murad İsmayılov', 70.00, 15, @n);
END;";

            using (var conn = new SqlConnection(clinicCs))
            {
                conn.Open();
                foreach (string sql in new[] { createSpecialties, createDoctors, seed })
                {
                    using (var cmd = new SqlCommand(sql, conn))
                    {
                        cmd.ExecuteNonQuery();
                    }
                }
            }
        }

        private static string FirstLine(string text)
        {
            if (string.IsNullOrEmpty(text)) return "";
            int i = text.IndexOfAny(new[] { '\r', '\n' });
            return i < 0 ? text : text.Substring(0, i);
        }
    }
}
