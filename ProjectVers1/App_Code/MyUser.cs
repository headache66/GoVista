using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI.WebControls;
using ProjectVers1.App_Code;


namespace ProjectVers1.App_Code
{
    //
    public class MyUser
    {
        #region Properies

        public int UserId { get; set; }
        public int UserPermission { get; set; }
        public string UserNick { get; set; }
        public string  UserPassword { get; set; }
        public string UserEmail { get; set; }
        public string UserPhoneNum { get; set; }




        #endregion
        #region Constructors


        public MyUser()
        { 
        }

        public MyUser(string UserNick, string UserPassword, string UserEmail, string UserPhoneNum, int UserPermission)
        {
            this.UserNick = UserNick;
            this.UserPassword = UserPassword;
            this.UserEmail = UserEmail;
            this.UserPhoneNum = UserPhoneNum;
            this.UserPermission = UserPermission;
        }

        public MyUser(int UserId, string UserNick, string UserPassword, string UserEmail, string UserPhoneNum, int UserPermission)
        {
            this.UserId = UserId;
            this.UserNick = UserNick;
            this.UserPassword = UserPassword;
            this.UserEmail = UserEmail;
            this.UserPhoneNum = UserPhoneNum;
            this.UserPermission = UserPermission;
        }

        public MyUser(MyUser user)
        {
            this.UserId = user.UserId;
            this.UserNick = user.UserNick;
            this.UserPassword = user.UserPassword;
            this.UserEmail = user.UserEmail;
            this.UserPhoneNum = user.UserPhoneNum;
            this.UserPermission = user.UserPermission;

        }

        public MyUser(int userId)
        {
            MyUser user = GetUserById(userId);
            this.UserId = userId;
            this.UserNick = user.UserNick;
            this.UserPassword = user.UserPassword;
            this.UserEmail = user.UserEmail;
            this.UserPhoneNum = user.UserPhoneNum;
            this.UserPermission = user.UserPermission;

        }
        public MyUser(string userEmail)
        {
            MyUser user = GetUserByEmail(userEmail);
            this.UserId = user.UserId;
            this.UserNick = user.UserNick;
            this.UserPassword = user.UserPassword;
            this.UserEmail = user.UserEmail;
            this.UserPhoneNum = user.UserPhoneNum;
            this.UserPermission = user.UserPermission;

        }

        //public MyUser(string userEmail)
        //{
        //    MyUser user = GetUserByEmail(userEmail);
        //    this.UserId = user.UserId;
        //    this.UserNick = user.UserNick;
        //    this.UserPassword = user.UserPassword;
        //    this.UserEmail = userEmail;
        //    this.UserPhoneNum = user.UserPhoneNum;
        //    this.UserPermission = user.UserPermission;
        //}
        #endregion
        #region GetUser
        
        public MyUser GetUserBySql(string sql) 
        {
            //DataSet dataSet = new DataSet();
            DataSet dataSet = DoQueries.ExecuteDataSet(sql);
            try
            {
                MyUser user = new MyUser();
                if(dataSet==null || dataSet.Tables[0].Rows.Count == 0)
                {
                    return null;
                }
                user.UserId =int.Parse( dataSet.Tables[0].Rows[0]["UserId"].ToString());
                user.UserPermission = int.Parse(dataSet.Tables[0].Rows[0]["UserPermission"].ToString());
                user.UserNick = dataSet.Tables[0].Rows[0]["UserNick"].ToString();
                user.UserPassword = dataSet.Tables[0].Rows[0]["UserPassword"].ToString();
                user.UserEmail = dataSet.Tables[0].Rows[0]["UserEmail"].ToString();
                user.UserPhoneNum = dataSet.Tables[0].Rows[0]["UserPhoneNum"].ToString();

                return user;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public MyUser GetUserById(int userId)
        {
            string sql=$"Select * from tbUser where UserId={userId}";
            return GetUserBySql(sql);
        }

        public MyUser GetUserByEmail(string userEmail)
        {
            string sql=$"Select * from tbUser where UserEmail='{userEmail}'";
            return GetUserBySql(sql);
        }

        //public static MyUser GetUserByEmail(string userEmail)
        //{
        //    string sql = $"Select * from User where UserEmail={userEmail}";
        //    return GetUserBySql(sql);
        //}

        public static List<MyUser> GetUsersBySql(string sql)
        {
            List<MyUser> users = new List<MyUser>();
            try
            {
                DataSet dataSet = DoQueries.ExecuteDataSet(sql);
                if (dataSet == null || dataSet.Tables[0].Rows.Count == 0) return null;
                foreach (DataRow row in dataSet.Tables[0].Rows)
                {
                    users.Add(new MyUser(int.Parse(row["UserId"].ToString())));
                }

                return users;
            }
            catch (Exception ex)
            {
                return null;
            }
        }


        public static List<MyUser> GetAllUsers()
        {
            string sql = "Select * from tbUser";
            
            return GetUsersBySql(sql);
        }
        #endregion
        #region AddUpdateDelete

        public static bool IfExist(string userEmail)
        {
            string sql = $"Select * from tbUser where UserEmail='{userEmail}'";
                DataSet dataSet = DoQueries.ExecuteDataSet(sql);
            try
            {
                if (dataSet != null && dataSet.Tables[0].Rows.Count != 0)
                {
                    return true;
                }
                return false;
            }
            catch (Exception ex)
            {
                return true;
            }
        }

        public static string AddUser(MyUser user)
        {
            string sql = $"Insert into tbUser (UserPermission, UserNick, UserPassword, UserEmail, UserPhoneNum) values ({user.UserPermission}, '{user.UserNick}', '{user.UserPassword}', '{user.UserEmail}', '{user.UserPhoneNum}')";
           
            try
            {
                if (!IfExist(user.UserEmail))
                {
                    DoQueries.ExecuteNonQuery(sql);
                    return "Added successfully";
                }
                return "User alredy exists";
            }
            catch (Exception ex)
            {
                return "Errordb";
            }
        }

        public static string UpdateUser(MyUser user)
        {
            string sql = $"update tbUser set UserPermission = {user.UserPermission}, UserNick = '{user.UserNick}', UserPassword = '{user.UserPassword}', UserEmail = '{user.UserEmail}', UserPhoneNum = '{user.UserPhoneNum}' where UserId = {user.UserId}";
             
            try
            {
                DoQueries.ExecuteNonQuery(sql);
                return "Updated successfully";
            }
            catch (Exception ex)
            {
                return "Errordb";
            }
        }


        public static string DeteleUser (MyUser user)
        {
            string sql = $"delete from tbUser where UserId = {user.UserId}";

            try
            {
                DoQueries.ExecuteNonQuery(sql);
                return "Deleted successfully";
            }
            catch
            {
                return "Errordb";
            }
        }

        //public static string GetAdminPermission(MyUser user)
        //{
        //    string sql = $"update tbUser set UserPermission = {user.UserPermission}, UserNick = '{user.UserNick}', UserPassword = '{user.UserPassword}', UserEmail = '{user.UserEmail}', UserPhoneNum = '{user.UserPhoneNum}' where UserId = {user.UserId}";

        //    try
        //    {
        //        DoQueries.ExecuteNonQuery(sql);
        //        return "Updated successfully";
        //    }
        //    catch (Exception ex)
        //    {
        //        return "Errordb";
        //    }
        //}

        #endregion
    }
}