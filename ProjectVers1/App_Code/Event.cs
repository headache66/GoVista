using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Linq;
using System.Threading;
using System.Web;

namespace ProjectVers1.App_Code
{
    public class Event
    {
        #region Properties

        public int EventId { get; set; }
        public string EventName { get; set; }
        public int EventPrice { get; set; }
        public Place Place { get; set; }
        //public int PlaceId { get; set; }
        public DateTime EventDate { get; set; }
        public string EventDescription { get; set; }
        public string EventImage { get; set; }

        #endregion

        #region Constructors

        public Event() { }

        public Event (int EventId, string EventName, int EventPrice, int PlaceId, DateTime EventDate, string EventDescription, string EventImage)
        {
            this.EventId = EventId;
            this.EventName = EventName;
            this.EventPrice = EventPrice;
            this.Place = new Place(PlaceId);
            //this.PlaceId = PlaceId;
            this.EventDate = EventDate;
            this.EventDescription = EventDescription;
            this.EventImage = EventImage;
        }

        public Event (string EventName, int EventPrice, int PlaceId, DateTime EventDate, string EventDescription, string EventImage)
        {
            this.EventName = EventName;
            this.EventPrice = EventPrice;
            this.Place = new Place(PlaceId);
            //this.PlaceId = PlaceId;
            this.EventDate = EventDate;
            this.EventDescription = EventDescription;
            this.EventImage = EventImage;
        }

        public Event (Event e)
        {
            this.EventId = e.EventId;
            this.EventName = e.EventName;
            this.EventPrice = e.EventPrice;
            this.Place = e.Place;
            //this.PlaceId = e.PlaceId;
            this.EventDate = e.EventDate;
            this.EventDescription = e.EventDescription;
            this.EventImage = e.EventImage;
        }

        public Event (int EventId)
        {
            Event e = GetEventById(EventId);
            this.EventId = EventId;
            this.EventName = e.EventName;
            this.EventPrice = e.EventPrice;
            this.Place = e.Place;
            //this.PlaceId = e.PlaceId;
            this.EventDate = e.EventDate;
            this.EventDescription = e.EventDescription;
            this.EventImage = e.EventImage;
        }

        #endregion
        #region GetEvent 

        public Event GetEventBySql(string sql)
        {
            DataSet dataSet = DoQueries.ExecuteDataSet(sql);
            try
            {
                if (dataSet != null && dataSet.Tables[0].Rows.Count != 0)
                {
                    Event e = new Event();
                    e.EventId = int.Parse(dataSet.Tables[0].Rows[0]["EventId"].ToString());
                    e.EventName = dataSet.Tables[0].Rows[0]["EventName"].ToString();
                    e.EventPrice = int.Parse(dataSet.Tables[0].Rows[0]["EventPrice"].ToString());
                    //e.PlaceId = int.Parse(dataSet.Tables[0].Rows[0]["PlaceId"].ToString());
                    e.Place = new Place(int.Parse(dataSet.Tables[0].Rows[0]["PlaceId"].ToString()));
                    e.EventDate = DateTime.Parse(dataSet.Tables[0].Rows[0]["EventDate"].ToString());
                    e.EventDescription = dataSet.Tables[0].Rows[0]["EventDescription"].ToString();
                    e.EventImage = dataSet.Tables[0].Rows[0]["EventImage"].ToString();
                    return e;
                }
                return null;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public Event GetEventById(int EventId)
        {
            string sql = $"select * from tbEvent where EventId = {EventId}";
            return GetEventBySql(sql);
        }
        
        public static List<Event> GetEventsBySql(string sql)
        {
            DataSet dataSet = DoQueries.ExecuteDataSet(sql);
            try
            {
                if (dataSet == null || dataSet.Tables[0].Rows.Count == 0)
                {
                    return null;
                }
                List<Event> events = new List<Event>();
                foreach (DataRow row in dataSet.Tables[0].Rows) 
                {
                    events.Add(new Event(int.Parse(row["EventId"].ToString())));
                }
                return events;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public static List<Event> GetAllEvents ()
        {
            string sql = "select * from tbEvent";
            return GetEventsBySql(sql);
        }

        public static List<Event> GetAllEventsConcertsQRs()
        {
            List<Event> events = GetAllEvents();
            events.AddRange(Concert.GetAllConcerts());
            events.AddRange(QuestRoom.GetAllQuestRooms());
            return events;
        }

        #endregion

        #region AddUpdateDelete 

        public static bool IfExist(Event e)
        {
            string sql = $"select * from tbEvent where EventName = '{e.EventName}' and EventDate = #{e.EventDate}#";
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

        public static string AddEvent(Event e)
        {
            string sql = $"insert into tbEvent (EventName, EventPrice, PlaceId, EventDate, EventDescription, EventImage) values ('{e.EventName}', {e.EventPrice}, {e.Place.PlaceId}, #{e.EventDate}#, '{e.EventDescription}', '{e.EventImage}');";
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

        public static string UpdateEvent(Event e)
        {
            string sql = $"update tbEvent set EventName = '{e.EventName}', EventPrice = {e.EventPrice}, PlaceId = {e.Place.PlaceId}, EventDate = #{e.EventDate}#, EventDescription = '{e.EventDescription}', EventImage = '{e.EventImage}' where EventId = {e.EventId}";
            try
            {
                DoQueries.ExecuteNonQuery(sql);
                return "Updated successfully";
            }
            catch(Exception ex)
            {
                return "Errordb";
            }
        }

        public static string DeleteEvent(Event e)
        {
            string sql = $"delete from tbEvent where EventId = {e.EventId}";
            try
            {
                DoQueries.ExecuteNonQuery(sql);
                return "Deleted successfully";
            }
            catch(Exception ex)
            {
                return "Errordb";
            }
        }
        #endregion 
    }
}