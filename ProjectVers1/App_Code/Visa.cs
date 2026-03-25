using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;

namespace ProjectVers1.App_Code
{
    public class Visa
    {
        #region Properties
        public int VisaId { get; set; }
        public string VisaCardNum { get; set; }
        public DateTime VisaCardDate { get; set; }
        //public int CustomerId { get; set; }
        public Customer Customer { get; set; }

        #endregion

        #region Constructors

        public Visa() { }
        public Visa (int VisaId, string VisaCardNum, DateTime VisaCardDate, int CustomerId)
        {
            this.VisaId = VisaId;
            this.VisaCardNum = VisaCardNum;
            this.VisaCardDate = VisaCardDate;
            this.Customer = new Customer(CustomerId);
            //this.CustomerId = CustomerId;
        }

        public Visa(string VisaCardNum, DateTime VisaCardDate, int CustomerId)
        {
            this.VisaCardNum = VisaCardNum;
            this.VisaCardDate = VisaCardDate;
            this.Customer = new Customer(CustomerId);
            //this.CustomerId = CustomerId;

        }
        public Visa(Visa visa)
        {
            this.VisaId = visa.VisaId;
            this.VisaCardNum = visa.VisaCardNum;
            this.VisaCardDate = visa.VisaCardDate;
            this.Customer = visa.Customer;
            //this.CustomerId = visa.CustomerId;
        }

        public Visa(int VisaId)
        {
            Visa visa = GetVisaById(VisaId);
            this.VisaId = VisaId;
            this.VisaCardNum = visa.VisaCardNum;
            this.VisaCardDate = visa.VisaCardDate;
            this.Customer= visa.Customer;
            //this.CustomerId = visa.CustomerId;
        }

        #endregion

        #region GetVisa 

        public Visa GetVisaBySql (string sql)
        {
            Visa visa = new Visa();
            DataSet dataSet = DoQueries.ExecuteDataSet(sql);
            try
            {
                if (dataSet != null && dataSet.Tables[0].Rows.Count != 0)
                {
                    visa.VisaId = int.Parse(dataSet.Tables[0].Rows[0]["VisaId"].ToString());
                    visa.VisaCardNum = dataSet.Tables[0].Rows[0]["VisaCardNum"].ToString();
                    visa.VisaCardDate = DateTime.Parse(dataSet.Tables[0].Rows[0]["VisaCardDate"].ToString());
                    visa.Customer = new Customer(int.Parse(dataSet.Tables[0].Rows[0]["CustomerId"].ToString()));
                    //visa.CustomerId = int.Parse(dataSet.Tables[0].Rows[0]["CustomerId"].ToString());
                    return visa;
                }
                return null;
            }
            catch(Exception ex)
            {
                return null;
            }
        }

        public Visa GetVisaById(int VisaId)
        {
            string sql = $"select * from tbVisa where VisaId = {VisaId}";
            return GetVisaBySql(sql);
        }


        public static List<Visa> GetVisasBySql(string sql)
        {
            DataSet dataSet = DoQueries.ExecuteDataSet(sql);
            try
            {
                if (dataSet == null || dataSet.Tables[0].Rows.Count == 0)
                {
                    return null;
                }
                List<Visa> visas = new List<Visa>();
                foreach(DataRow row in dataSet.Tables[0].Rows)
                {
                    visas.Add(new Visa(int.Parse(row["VisaId"].ToString())));
                }
                return visas;
            }
            catch(Exception ex)
            {
                return null;
            }
        }

        public static List<Visa> GetaAllVisas ()
        {
            string sql = "select * from tbVisa";
            return GetVisasBySql(sql);
        }


        #endregion

        #region AddUpdateDelete

        public static bool IfExist(Visa visa)
        {
            string sql = $"select * from tbVisa where VisaCardNum = '{visa.VisaCardNum}'";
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

        public static string AddVisa(Visa visa)
        {
            string sql = $"insert into tbVisa (VisaCardNum, VisaCardDate, CustomerId) values ('{visa.VisaCardNum}', '{visa.VisaCardDate}', {visa.Customer.CustomerId})";
            try
            {
                if (IfExist(visa)) return "Visa already exists";
                DoQueries.ExecuteNonQuery(sql);
                return "Added successfully";
            }
            catch (Exception ex)
            {
                return "Errordb";
            }
        }

        public static string UpdateVisa(Visa visa)
        {
            string sql = $"update tbVisa set VisaCardNum = '{visa.VisaCardNum}', VisaCardDate = '{visa.VisaCardDate}', CustomerId = '{visa.Customer.CustomerId}' where VisaId = {visa.VisaId}";
            try
            {
                DoQueries.ExecuteNonQuery(sql);
                return "Updated successfully";
            }
            catch (Exception ex)
            {
                return "Errorbd";
            }
        }

        public static string DeleteVisa(Visa visa)
        {
            string sql = $"delete from tbVisa where VisaId = {visa.VisaId}";
            try
            {
                DoQueries.ExecuteNonQuery(sql);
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