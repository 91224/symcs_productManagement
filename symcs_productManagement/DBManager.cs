
using Oracle.ManagedDataAccess.Client;
using System.Data;

namespace symcs_productManagement
{
    public class DbManager
    {
        private readonly string connString =
            "Data Source=localhost:1521/XEPDB1;" +
            "User Id=SYSTEM;" +
            "Password=1234;";

        public DataTable GetData(string sql)
        {
            DataTable dt = new DataTable();

            using (OracleConnection conn =
                new OracleConnection(connString))
            {
                using (OracleDataAdapter adapter =
                    new OracleDataAdapter(sql, conn))
                {
                    adapter.Fill(dt);
                }
            }

            return dt;
        }
    }
}
