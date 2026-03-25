using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI.WebControls;

namespace ProjectVers1.App_Code
{
    //
    public class Place
    {
        #region Properies

        public int PlaceId { get; set; }
        public string PlaceCity { get; set; }
        public string PlaceAdress { get; set; }
        public string PlaceContacts { get; set; }
        public string PlaceImage { get; set; }

        #endregion
        #region Constructors 

        public Place() { }
        public Place (int PlaceId, string PlaceCity, string PlaceAdress, string PlaceContacts, string PlaceImage)
        {
            this.PlaceId = PlaceId;
            this.PlaceCity = PlaceCity;
            this.PlaceAdress = PlaceAdress;
            this.PlaceContacts = PlaceContacts;
            this.PlaceImage = PlaceImage;
        }

        public Place(string PlaceCity, string PlaceAdress, string PlaceContacts, string PlaceImage)
        {
            this.PlaceCity = PlaceCity;
            this.PlaceAdress = PlaceAdress;
            this.PlaceContacts = PlaceContacts;
            this.PlaceImage = PlaceImage;
        }

        public Place (Place place)
        {
            this.PlaceId = place.PlaceId;
            this.PlaceCity = place.PlaceCity;
            this.PlaceAdress = place.PlaceAdress;
            this.PlaceContacts = place.PlaceContacts;
            this.PlaceImage = place.PlaceImage;

        }
        public Place (int PlaceId)
        {
            Place place = GetPlaceById(PlaceId);
            this.PlaceId = PlaceId;
            this.PlaceCity = place.PlaceCity;
            this.PlaceAdress = place.PlaceAdress;
            this.PlaceContacts = place.PlaceContacts;
            this.PlaceImage = place.PlaceImage;

        }


        #endregion
        #region GetPlace 

        public Place GetPlaceBySql(string sql)
        {
            DataSet dataSet = DoQueries.ExecuteDataSet(sql);
            try
            {
                Place place = new Place();
                if (dataSet == null || dataSet.Tables[0].Rows.Count == 0)
                {
                    return null;
                }
                place.PlaceId = int.Parse(dataSet.Tables[0].Rows[0]["PlaceId"].ToString());
                place.PlaceCity = dataSet.Tables[0].Rows[0]["PlaceCity"].ToString();
                place.PlaceAdress = dataSet.Tables[0].Rows[0]["PlaceAdress"].ToString();
                place.PlaceContacts = dataSet.Tables[0].Rows[0]["PlaceContacts"].ToString();
                place.PlaceImage = dataSet.Tables[0].Rows[0]["PlaceImage"].ToString();
                return place;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public Place GetPlaceById(int PlaceId)
        {
            string sql = $"select * from tbPlace where PlaceId = {PlaceId}";
            return GetPlaceBySql(sql);
        }

        public static List<Place> GetPlacesBySql(string sql)
        {
            DataSet dataSet = DoQueries.ExecuteDataSet(sql);
            List<Place> places = new List<Place>();
            try
            {
                if (dataSet == null || dataSet.Tables[0].Rows.Count == 0) return null;
                foreach(DataRow row in dataSet.Tables[0].Rows)
                {
                    places.Add(new Place(int.Parse(row["PlaceId"].ToString())));
                }
                return places;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public static List<Place> GetAllPlaces()
        {
            string sql = "select * from tbPlace";
            return GetPlacesBySql(sql);
        }

        #endregion
        #region AddUpdateDelete

        public static bool IfExist(string PlaceAdress)
        {
            string sql = $"select * from tbPlace where PlaceAdress = '{PlaceAdress}'";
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

        public static string AddPlace(Place place)
        {
            string sql = $"insert into tbPlace (PlaceCity, PlaceAdress, PlaceContacts, PlaceImage) values ('{place.PlaceCity}', '{place.PlaceAdress}', '{place.PlaceContacts}', '{place.PlaceImage}')";
            try
            {
                if (!IfExist(place.PlaceAdress))
                {
                    DoQueries.ExecuteDataSet(sql);
                    return "Added successfully";

                }
                return "Place alredy exists";
            }
            catch (Exception ex)
            {
                return "Errordb";
            }
        }

        public static string UpdatePlace(Place place)
        {
            string sql = $"update tbPlace set PlaceCity = '{place.PlaceCity}', PlaceAdress = '{place.PlaceAdress}', PlaceContacts = '{ place.PlaceContacts}', PlaceImage = '{place.PlaceImage}' where PlaceId = {place.PlaceId}";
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

        public static string DeletePlace(Place place)
        {
            string sql = $"delete from tbPlace where PlaceId = {place.PlaceId}";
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