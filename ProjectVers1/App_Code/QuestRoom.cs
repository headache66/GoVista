using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;

namespace ProjectVers1.App_Code
{
    public class QuestRoom: Event
    {
        #region Properties

        public int QRAgeMin { get; set; }
        public int QRAgeMax { get; set; }
        public bool Available { get; set; }

        #endregion
        #region Constructors
        public QuestRoom() { }
        public QuestRoom(int EventId, string EventName, int EventPrice, int PlaceId, DateTime EventDate, string EventDescription, string EventImage, int QRAgeMin, int QRAgeMax, bool Available) : base(EventId, EventName, EventPrice, PlaceId, EventDate, EventDescription, EventImage)
        {
            this.QRAgeMin = QRAgeMin;
            this.QRAgeMax = QRAgeMax;
            this.Available = Available;
        }
        public QuestRoom(string EventName, int EventPrice, int PlaceId, DateTime EventDate, string EventDescription, string EventImage, int QRAgeMin, int QRAgeMax, bool Available) : base (EventName, EventPrice, PlaceId, EventDate, EventDescription, EventImage)
        {
            this.QRAgeMin = QRAgeMin;
            this.QRAgeMax = QRAgeMax;
            this.Available = Available;
        }

        public QuestRoom (QuestRoom e)
        {
            this.EventId = e.EventId;
            this.EventName = e.EventName;
            this.EventPrice = e.EventPrice;
            this.Place = e.Place;
            this.EventDate = e.EventDate;
            this.EventDescription = e.EventDescription;
            this.EventImage = e.EventImage;
            this.QRAgeMin = e.QRAgeMin;
            this.QRAgeMax = e.QRAgeMax;
            this.Available = e.Available;
        }
        public QuestRoom (int EventId)
        {
            QuestRoom e = GetQuestRoomById(EventId);
            this.EventId = e.EventId;
            this.EventName = e.EventName;
            this.EventPrice = e.EventPrice;
            this.Place = e.Place;
            this.EventDate = e.EventDate;
            this.EventDescription = e.EventDescription;
            this.EventImage = e.EventImage;
            this.QRAgeMin = e.QRAgeMin;
            this.QRAgeMax = e.QRAgeMax;
            this.Available = e.Available;
        }


        #endregion
        #region GetQuestRoom

        public QuestRoom GetQuestRoomBySql(string sql)
        {
            DataSet dataSet = DoQueries.ExecuteDataSet(sql);
            try
            {
                if (dataSet != null && dataSet.Tables[0].Rows.Count != 0)
                {
                    QuestRoom e = new QuestRoom();
                    e.EventId = int.Parse(dataSet.Tables[0].Rows[0]["EventId"].ToString());
                    e.EventName = dataSet.Tables[0].Rows[0]["EventName"].ToString();
                    e.EventPrice = int.Parse(dataSet.Tables[0].Rows[0]["EventPrice"].ToString());
                    e.Place = new Place(int.Parse(dataSet.Tables[0].Rows[0]["PlaceId"].ToString()));
                    e.EventDate = DateTime.Parse(dataSet.Tables[0].Rows[0]["EventDate"].ToString());
                    e.EventDescription = dataSet.Tables[0].Rows[0]["EventDescription"].ToString();
                    e.EventImage = dataSet.Tables[0].Rows[0]["EventImage"].ToString();
                    e.QRAgeMin = int.Parse(dataSet.Tables[0].Rows[0]["QRAgeMin"].ToString());
                    e.QRAgeMax = int.Parse(dataSet.Tables[0].Rows[0]["QRAgeMax"].ToString());
                    e.Available = bool.Parse(dataSet.Tables[0].Rows[0]["Available"].ToString());
                    return e;
                }
                return null;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public QuestRoom GetQuestRoomById(int EventId)
        {
            string sql = $"select * from tbQuestRoom where EventId = {EventId}";
            return GetQuestRoomBySql(sql);
        }

        public static List<QuestRoom> GetQuestRoomsBySql(string sql)
        {
            DataSet dataSet = DoQueries.ExecuteDataSet(sql);
            try
            {
                if (dataSet == null || dataSet.Tables[0].Rows.Count == 0)
                {
                    return null;
                }
                List<QuestRoom> events = new List<QuestRoom>();
                foreach (DataRow row in dataSet.Tables[0].Rows)
                {
                    events.Add(new QuestRoom (int.Parse(row["EventId"].ToString())));
                }
                return events;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public static List<QuestRoom> GetAllQuestRooms()
        {
            string sql = "select * from tbQuestRoom";
            return GetQuestRoomsBySql(sql);
        }

        #endregion

        #region AddUpdateDelete 

        public static bool IfExist(Event e)
        {
            string sql = $"select * from tbQuestRoom where EventName = '{e.EventName}' and EventDate = #{e.EventDate}#";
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

        public static string AddQuestRoom(QuestRoom e)
        {
            string sql = $"insert into tbQuestRoom (EventName, EventPrice, PlaceId, EventDate, EventDescription, EventImage, QRAgeMin, QRAgeMax, Available) values ('{e.EventName}', {e.EventPrice}, {e.Place.PlaceId}, #{e.EventDate}#, '{e.EventDescription}', '{e.EventImage}', {e.QRAgeMin}, {e.QRAgeMax}, {e.Available});";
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

        public static string UpdateQuestRoom(QuestRoom e)
        {
            string sql = $"update tbQuestRoom set EventName = '{e.EventName}', EventPrice = {e.EventPrice}, PlaceId = {e.Place.PlaceId}, EventDate = #{e.EventDate}#, EventDescription = '{e.EventDescription}', EventImage = '{e.EventImage}', QRAgeMin = {e.QRAgeMin}, QRAgeMax= {e.QRAgeMax}, Available = {e.Available} where EventId = {e.EventId}";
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

        public static string DeleteQuestRoom(Event e)
        {
            string sql = $"delete from tbQuestRoom where EventId = {e.EventId}";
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