using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;

namespace ProjectVers1.App_Code
{
    public class Concert: Event
    {
        #region Properties
        public string ConcertPerformer { get; set; }
        public int ConcertAmountOfTickets { get; set; }

        #endregion

        #region Constructors

        public Concert():base() { }

        public Concert(int EventId, string EventName, int EventPrice, int PlaceId, DateTime EventDate, string EventDescription, string EventImage, string ConcertPerformer, int ConcertAmountOfTickets) : base ( EventId,  EventName,  EventPrice,  PlaceId,  EventDate,  EventDescription,  EventImage)
        {
            //this.EventId = EventId;
            //this.EventName = EventName;
            //this.EventPrice = EventPrice;
            //this.PlaceId = PlaceId;
            //this.EventDate = EventDate;
            //this.EventDescription = EventDescription;
            //this.EventImage = EventImage;
            this.ConcertPerformer = ConcertPerformer;
            this.ConcertAmountOfTickets = ConcertAmountOfTickets;
        }

        public Concert(string EventName, int EventPrice, int PlaceId, DateTime EventDate, string EventDescription, string EventImage, string ConcertPerformer, int ConcertAmountOfTickets) : base (EventName, EventPrice, PlaceId, EventDate, EventDescription, EventImage)
        {
            //this.EventName = EventName;
            //this.EventPrice = EventPrice;
            //this.PlaceId = PlaceId;
            //this.EventDate = EventDate;
            //this.EventDescription = EventDescription;
            //this.EventImage = EventImage;
            this.ConcertPerformer = ConcertPerformer;
            this.ConcertAmountOfTickets = ConcertAmountOfTickets;
        }

        public Concert(Concert concert)
        {
            this.EventId = concert.EventId;
            this.EventName = concert.EventName;
            this.EventPrice = concert.EventPrice;
            this.Place = concert.Place;
            this.EventDate = concert.EventDate;
            this.EventDescription = concert.EventDescription;
            this.EventImage = concert.EventImage;
            this.ConcertPerformer = concert.ConcertPerformer;
            this.ConcertAmountOfTickets = concert.ConcertAmountOfTickets;
        }

        public Concert (int EventId)
        {
            Concert concert = GetConcertById(EventId);
            this.EventId = concert.EventId;
            this.EventName = concert.EventName;
            this.EventPrice = concert.EventPrice;
            this.Place = concert.Place;
            this.EventDate = concert.EventDate;
            this.EventDescription = concert.EventDescription;
            this.EventImage = concert.EventImage;
            this.ConcertPerformer = concert.ConcertPerformer;
            this.ConcertAmountOfTickets = concert.ConcertAmountOfTickets;
        }

        #endregion
        #region GetConcert

        public Concert GetEventBySql(string sql)
        {
            Concert concert = new Concert();
            DataSet dataSet = DoQueries.ExecuteDataSet(sql);
            try
            {
                if (dataSet != null && dataSet.Tables[0].Rows.Count != 0)
                {
                    concert.EventId = int.Parse(dataSet.Tables[0].Rows[0]["EventId"].ToString());
                    concert.EventName = dataSet.Tables[0].Rows[0]["EventName"].ToString();
                    concert.EventPrice = int.Parse(dataSet.Tables[0].Rows[0]["EventPrice"].ToString());
                    concert.Place = new Place(int.Parse(dataSet.Tables[0].Rows[0]["PlaceId"].ToString()));
                    concert.EventDate = DateTime.Parse(dataSet.Tables[0].Rows[0]["EventDate"].ToString());
                    concert.EventDescription = dataSet.Tables[0].Rows[0]["EventDescription"].ToString();
                    concert.EventImage = dataSet.Tables[0].Rows[0]["EventImage"].ToString();
                    concert.ConcertPerformer = dataSet.Tables[0].Rows[0]["ConcertPerformer"].ToString();
                    concert.ConcertAmountOfTickets = int.Parse(dataSet.Tables[0].Rows[0]["ConcertAmountOfTickets"].ToString());
                    return concert;
                }
                return null;
            }
            catch(Exception ex)
            {
                return null;
            }
        }

        public Concert GetConcertById(int EventId)
        {
            string sql = $"select * from tbConcert where EventId = {EventId}";
            return GetEventBySql(sql);
        }

        public static List<Concert> GetConcertsBySql(string sql)
        {
            List<Concert> concerts = new List<Concert>();
            DataSet dataSet = DoQueries.ExecuteDataSet(sql);
            try
            {
                if (dataSet != null && dataSet.Tables[0].Rows.Count != 0)
                {
                    foreach(DataRow row in dataSet.Tables[0].Rows)
                    {
                        concerts.Add(new Concert(int.Parse(row["EventId"].ToString())));
                    }
                    return concerts;
                }
                return null;
            }
            catch(Exception ex)
            {
                return null;
            }
        }

        public static List<Concert> GetAllConcerts()
        {
            string sql = "select * from tbConcert";
            return GetConcertsBySql(sql);
        }

        #endregion
        #region AddUpdateDelete

        public static bool IfExist(Concert e)
        {
            string sql = $"select * from tbConcert where EventName = '{e.EventName}' and EventDate = #{e.EventDate}#";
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
        public static string AddConcert(Concert e)
        {
            string sql = $"insert into tbConcert (EventName, EventPrice, PlaceId, EventDate, EventDescription, EventImage, ConcertPerformer, ConcertAmountOfTickets) values ('{e.EventName}', {e.EventPrice}, {e.Place.PlaceId}, #{e.EventDate}#, '{e.EventDescription}', '{e.EventImage}', '{e.ConcertPerformer}', {e.ConcertAmountOfTickets});";
            try
            {
                if (IfExist(e)) return "Event already exists";
                DoQueries.ExecuteNonQuery(sql);
                return "Added successfully";
            }
            catch (Exception ex)
            {
                return "Errordb";
            }
        }

        public static string UpdateConcert(Concert e)
        {
            string sql = $"update tbConcert set EventName = '{e.EventName}', EventPrice = {e.EventPrice}, PlaceId = {e.Place.PlaceId}, EventDate = #{e.EventDate}#, EventDescription = '{e.EventDescription}', EventImage = '{e.EventImage}', ConcertPerformer = '{e.ConcertPerformer}', ConcertAmountOfTickets = {e.ConcertAmountOfTickets} where EventId = {e.EventId}";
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

        public static string DeleteConcert(Concert e)
        {
            string sql = $"delete from tbConcert where EventId = {e.EventId}";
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