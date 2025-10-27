using System;
using System.Collections.Generic;
using System.Text;
using System.Data.SqlClient;

namespace AsyncChatServer
{
    class SQLDB_LogIn
    {
        static private SQLDB_LogIn mSingleton = null;

        private SQLDBControl mSQL = new SQLDBControl();
        private const string mConnectString = @"Data Source=localhost\sqlexpress; Database=CTSVR; Integrated Security=True;Trusted_Connection=true;uid=specialee";


        SQLDB_LogIn()
        {
        }

       public static SQLDB_LogIn GetInstance()
        {
            if (mSingleton != null)
                return mSingleton;
            else
            {
                mSingleton = new SQLDB_LogIn();
                return mSingleton;
            }
        }

        public bool OpenDB()
        {
            mSQL.setDBConnString(mConnectString);
            if (mSQL.OpenDBControl() == true)
                return true;

            return false;
        }

        public bool IsLogInOK(string id, string pwd)
        {
            bool ret;
            string query = "select id, pwd from Account where id='" + id + "' and pwd='" + pwd + "';";
            mSQL.ExcuteReader(query);
            SqlDataReader reader = mSQL.getDBRead();

            if (reader.Read() == true)
                ret = true;
            else
                ret = false;

            reader.Close();
            return ret;
        }

    }
}
