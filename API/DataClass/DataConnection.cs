using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace APIS.DataClass
{
    public class DataConnection
    {
        public SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["netcare_app"].ToString());

        public bool OpenCon()
        {
            if (con.State == ConnectionState.Closed)
            {
                con.Open();
                return true;
            }
            else
            {
                return false;
            }
        }

        public bool CloseCon()
        {
            if (con.State == ConnectionState.Open)
            {
                con.Close();
                return true;
            }
            else
            {
                return false;
            }
        }

    }
}