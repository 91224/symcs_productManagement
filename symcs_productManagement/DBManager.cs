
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

        public DataTable GetData(string sql, params OracleParameter[] parameters)
        {
            DataTable dt = new DataTable();

            using (OracleConnection conn = new OracleConnection(connString))
            using (OracleCommand cmd = new OracleCommand(sql, conn))
            {
                cmd.BindByName = true;
                cmd.Parameters.AddRange(parameters);

                using (OracleDataAdapter adapter = new OracleDataAdapter(cmd))
                {
                    adapter.Fill(dt);
                }
            }

            return dt;
        }
        public int ExecuteNonQuery(string sql, params OracleParameter[] parameters)
        {
            using (OracleConnection conn = new OracleConnection(connString))
            using (OracleCommand cmd = new OracleCommand(sql, conn))
            {
                cmd.BindByName = true;
                cmd.Parameters.AddRange(parameters);

                conn.Open();
                return cmd.ExecuteNonQuery();
            }
        }
    }
}
