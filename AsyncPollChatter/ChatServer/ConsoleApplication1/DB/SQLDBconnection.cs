using System;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;

namespace AsyncChatServer
{
    public class SQLDBControl
    {
        protected SqlConnection dbConn;
        protected SqlCommand    dbCmd;
        protected SqlDataReader dbRead;
        protected string dbConnString;

        public SQLDBControl()
        {
            dbConn = new SqlConnection();
            dbCmd = new SqlCommand();
        }

        ~SQLDBControl()
        {
            CloseDBControl();
        }

        public void setDBConnString(string o)
        {
            if (dbConn.State == ConnectionState.Broken || dbConn.State == ConnectionState.Closed)
            {
                dbConnString = o;
                dbConn.ConnectionString = dbConnString;
            }
        }

        public bool OpenDBControl()
        {
            try
            {
                if (dbConn.State == ConnectionState.Broken || dbConn.State == ConnectionState.Closed)
                    dbConn.Open();

                return true;
            }
            catch (Exception e)
            {
                e.Message.ToString();
                return false;
            }
        }

        public void CloseDBControl()
        {
            try
            {
                dbConn.Close();
            }
            catch (Exception)
            {
            }
        }

        public void ExcuteReader(string o)
        {
            dbCmd.Connection = dbConn;
            dbCmd.CommandText = o;
            dbRead = dbCmd.ExecuteReader();
        }

        public int ExcuteScalar(string o)
        {
            dbCmd.Connection = dbConn;
            dbCmd.CommandText = o;

            string strRes   = dbCmd.ExecuteScalar().ToString();
            int nRes        = int.Parse(strRes);
            
            return nRes;
        }

        public int ExcuteNonQuery(string o)
        {
            dbCmd.Connection = dbConn;
            dbCmd.CommandText = o;
            
            return dbCmd.ExecuteNonQuery();
        }

        public SqlDataReader getDBRead()
        {
            return dbRead;
        }

        public SqlCommand getDBCmd()
        {
            return dbCmd;
        }

        public SqlDataAdapter makeAdapterByCmd(string o)
        {
            dbCmd.Connection = dbConn;
            dbCmd.CommandText = o;

            SqlDataAdapter adap = new SqlDataAdapter(dbCmd);
            return adap;
        }


    }
}
