using System;
using System.Collections.Generic;
using System.Data;
using System.Data.OleDb;
using System.Linq;
using System.Web;
using ProjectVers1.App_Code;



namespace ProjectVers1.App_Code
{
    //
    public static class DoQueries
    {
        public static OleDbConnection cnn;


        /// <summary>
        /// Connection to Db
        /// </summary>
        /// <returns>Oledb connection</returns>
        public static OleDbConnection Connection()
        {

            string path = System.Web.HttpContext.Current.Server.MapPath("App_Data");
            string dbName = "DatabasTA.accdb";
            string strConnection = string.Format("Provider='Microsoft.ACE.OLEDB.12.0'; Data Source='{0}/{1}';", path, dbName);

            cnn = new OleDbConnection(strConnection);
            return cnn;
        }

        ////---------------------------

        /// <summary>
        /// Updating of DataBase : function of Insert, Delete and Update
        /// </summary>
        /// <param name="strSQL"></param>
        /// <returns>true if number of updeted rows in db is positive
        ///</returns>
        public static bool ExecuteNonQuery(string strSQL)
        {
            cnn = Connection();

            OleDbCommand cmd = new OleDbCommand(strSQL, cnn);
            bool r = false;

            cnn.Open();
            r = (cmd.ExecuteNonQuery() != 0);
            cnn.Close();

            return r;
        }
        ////---------------------------
        ///
        public static DataSet ExecuteDataSet(string strSQL)
        {
            DataSet ds = new DataSet();
            cnn = Connection();
            
            OleDbDataAdapter adp = new OleDbDataAdapter(strSQL, cnn);

            adp.Fill(ds);

            return ds;
        }

    }
}