using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Web;
using ProjectVers1.App_Code;


namespace ProjectVers1.App_Code
{
    public class Customer
    {
        #region Properties

        public int CustomerId { get; set; }
        public string CustomerFName { get; set; }
        public string CustomerLName { get; set; }
        public string CustomerAdress { get; set; }
        //public int UserId { get; set; }
        public MyUser User { get; set; }
        public string CustomerPassport { get; set; }

        #endregion

        #region Constructors
        public Customer () 
        {

        }

        public Customer(string CustomerFName, string CustomerLName, string CustomerAdress, int UserId, string CustomerPassport)
        {
            this.CustomerFName = CustomerFName;
            this.CustomerLName = CustomerLName;
            this.CustomerAdress = CustomerAdress;
            this.User = new MyUser(UserId);
            //this.UserId = UserId;
            this.CustomerPassport = CustomerPassport;
        }

        public Customer(int CustomerId,string CustomerFName, string CustomerLName, string CustomerAdress, int UserId, string CustomerPassport)
        {
            this.CustomerId = CustomerId;
            this.CustomerFName = CustomerFName;
            this.CustomerLName = CustomerLName;
            this.CustomerAdress = CustomerAdress;
            this.User = new MyUser(UserId);
            //this.UserId = UserId;
            this.CustomerPassport = CustomerPassport;
        }


        public Customer(Customer customer)
        {
            this.CustomerId = customer.CustomerId;
            this.CustomerFName = customer.CustomerFName;
            this.CustomerLName = customer.CustomerLName;
            this.CustomerAdress = customer.CustomerAdress;
            this.User = customer.User;
            //this.UserId = customer.UserId;
            this.CustomerPassport = customer.CustomerPassport;
        }
        public Customer(int CustomerId)
        {
            this.CustomerId = CustomerId;
            Customer customer = GetCustomerById(CustomerId);
            this.CustomerFName = customer.CustomerFName;
            this.CustomerLName = customer.CustomerLName;
            this.CustomerAdress = customer.CustomerAdress;
            this.User = customer.User;
            //this.UserId = customer.UserId;
            this.CustomerPassport = customer.CustomerPassport;

        }
        #endregion
        #region GetCustomer 
        public Customer GetCustomerBySql(string sql)
        {
            DataSet dataset = DoQueries.ExecuteDataSet(sql);
            try
            {
                Customer customer = new Customer();
                if (dataset == null || dataset.Tables[0].Rows.Count == 0)
                {
                    return null;
                }
                customer.CustomerId = int.Parse(dataset.Tables[0].Rows[0]["CustomerId"].ToString());
                customer.CustomerFName = dataset.Tables[0].Rows[0]["CustomerFName"].ToString();
                customer.CustomerLName = dataset.Tables[0].Rows[0]["CustomerLName"].ToString();
                customer.CustomerAdress = dataset.Tables[0].Rows[0]["CustomerAdress"].ToString();
                customer.User = new MyUser( int.Parse(dataset.Tables[0].Rows[0]["UserId"].ToString()));
                //customer.UserId = int.Parse(dataset.Tables[0].Rows[0]["UserId"].ToString());
                customer.CustomerPassport = dataset.Tables[0].Rows[0]["CustomerPassport"].ToString();
                return customer;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public Customer GetCustomerById(int id)
        {
            string sql = $"select * from tbCustomer where CustomerId = {id}";
            return GetCustomerBySql(sql);
        }

        public static List<Customer> GetCustomersBySql(string sql)
        {
            DataSet dataset = DoQueries.ExecuteDataSet(sql);
            try
            {
                List<Customer> customers = new List<Customer>();
                if (dataset == null || dataset.Tables[0].Rows.Count == 0)
                {
                    return null;
                }
                foreach (DataRow row in dataset.Tables[0].Rows)
                {
                    customers.Add(new Customer(int.Parse(row["CustomerId"].ToString())));
                }
                return customers;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public static List<Customer> GetAllCustomers()
        {
            string sql = $"select * from tbCustomer";
            return GetCustomersBySql(sql);
        }

        public Customer GetCustomerByUserId (int UserId)
        {
            string sql = $"select * from tbCustomer where UserId = {UserId}";
            return GetCustomerBySql(sql);
        }

        #endregion

        #region AddUpdateDelete 

        public static bool IfExist(string passport)
        {
            string sql = $"select * from tbCustomer where CustomerPassport = '{passport}'";
            DataSet dataSet = DoQueries.ExecuteDataSet(sql);
            try
            {
                if (dataSet == null || dataSet.Tables[0].Rows.Count == 0)
                {
                    return false;
                }
                return true;
            }
            catch(Exception ex)
            {
                return true;
            }
        }

        public static string AddCustomer(Customer customer)
        {
            string sql = $"insert into tbCustomer (CustomerFName, CustomerLName, CustomerAdress, UserId, CustomerPassport) values ('{customer.CustomerFName}', '{customer.CustomerLName}', '{customer.CustomerAdress}', {customer.User.UserId}, '{customer.CustomerPassport}')";
            
            try
            {
                if (IfExist(customer.CustomerPassport)) return "Customer already exists";
                DoQueries.ExecuteDataSet(sql);
                return "Added successfully";
            }
            catch (Exception ex)
            {
                return "Errordb";
            }
        }

        public static string UpdateCustomer(Customer customer)
        {
            string sql = $"update tbCustomer set CustomerFName = '{customer.CustomerFName}', CustomerLName = '{customer.CustomerLName}', CustomerAdress = '{customer.CustomerAdress}', UserId = {customer.User.UserId}, CustomerPassport = '{customer.CustomerPassport}' where CustomerId = {customer.CustomerId}";

            try
            {
                DoQueries.ExecuteDataSet(sql);
                return "Updated successfully";
            }
            catch (Exception ex)
            {
                return "Errordb";
            }
        }

        public static string DeleteCustomer(Customer customer)
        {
            string sql = $"delete from tbCustomer where CustomerId = {customer.CustomerId}";

            try
            {
                DoQueries.ExecuteDataSet(sql);
                return "Deleted successfully";
            }
            catch (Exception ex)
            {
                return "Errordb";
            }
        }

        #endregion
    }
}