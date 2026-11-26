using System;
using System.IO;
using System.Text.Json;
using Oracle.ManagedDataAccess.Client;

namespace PDTWST
{
    public class ConnectionString
    {
        public string UserID { get; set; }
        public string Password { get; set; }
        public string DataSource { get; set; }
        public string WalletPath { get; set; }

        public string DataSourceOracleClient => DataSource;
        public string DB => "Test";

        public ConnectionString()
        {
            string basePath = AppDomain.CurrentDomain.BaseDirectory;

            string configPath = Path.Combine(basePath, "dbconfig.json");

            string json = File.ReadAllText(configPath);

            using (JsonDocument config = JsonDocument.Parse(json))
            {
                UserID = config.RootElement.GetProperty("UserID").GetString();
                Password = config.RootElement.GetProperty("Password").GetString();
                DataSource = config.RootElement.GetProperty("DataSource").GetString();
                WalletPath = config.RootElement.GetProperty("WalletPath").GetString();
            }

        }
    }
}