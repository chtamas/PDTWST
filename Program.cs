namespace PDTWST
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            ConnectionString dbConfig = new ConnectionString();

            Oracle.ManagedDataAccess.Client.OracleConfiguration.TnsAdmin =
                System.IO.Path.Combine(
                    AppDomain.CurrentDomain.BaseDirectory,
                    dbConfig.WalletPath);
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();
            Application.Run(new Form1());
        }
    }
}