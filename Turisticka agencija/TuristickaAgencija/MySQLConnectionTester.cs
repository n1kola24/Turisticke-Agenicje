using System;
using System.Diagnostics; // Ensure this namespace is included
using MySqlConnector;

namespace TuristickaAgencija
{
    public static class MySQLConnectionTester
    {
        public static void TestConnection()
        {
            try
            {
                Debug.WriteLine("🔍 Attempting to connect...");
                string connStr = "server=127.0.0.1;port=3306;user=root;password=root;database=turisticka_agencija;";
                using var conn = new MySqlConnection(connStr);
                conn.Open();
                Debug.WriteLine("✅ Connected!");
            }
            catch (Exception ex)
            {
                Debug.WriteLine("❌ Error: " + ex.GetType().Name);
                Debug.WriteLine(ex.Message);
                Debug.WriteLine(ex.StackTrace);
                if (ex.InnerException != null)
                {
                    Debug.WriteLine("👉 Inner: " + ex.InnerException.Message);
                }
            }
        }
    }
}