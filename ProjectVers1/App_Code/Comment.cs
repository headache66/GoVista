using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Web;

namespace ProjectVers1.App_Code
{
    public class Comment
    {
        #region Properties

        public int CommentId { get; set; }
        public DateTime CommentDate { get; set; }
        public MyUser User { get; set; }
        public string CommentContent { get; set; }
        public int CommentStars { get; set; }
        public Event Event { get; set; }



        #endregion
        #region Constructors

        public Comment() { }

        public Comment(int CommentId, DateTime CommentDate, int UserId, string CommentContent, int CommentStars, string EventType, int EventId)
        {
            this.CommentId = CommentId;
            this.CommentDate = CommentDate;
            this.User = new MyUser(UserId);
            this.CommentContent = CommentContent;
            this.CommentStars = CommentStars;

            if (EventType == "C") this.Event = new Concert(EventId);
            if (EventType == "Q") this.Event = new QuestRoom(EventId);
            if (EventType == "E") this.Event = new Event(EventId);
         }

        public Comment(int CommentId, DateTime CommentDate, int UserId, string CommentContent, int CommentStars)
        {
            this.CommentId = CommentId;
            this.CommentDate = CommentDate;
            this.User = new MyUser(UserId);
            this.CommentContent = CommentContent;
            this.CommentStars = CommentStars;
         }

        public Comment(DateTime CommentDate, int UserId, string CommentContent, int CommentStars, string EventType, int EventId)
        {
            this.CommentDate = CommentDate;
            this.User = new MyUser(UserId);
            this.CommentContent = CommentContent;
            this.CommentStars = CommentStars;

            if (EventType == "C") this.Event = new Concert(EventId);
            if (EventType == "Q") this.Event = new QuestRoom(EventId);
            if (EventType == "E") this.Event = new Event(EventId);
        }
        public Comment(Comment comment)
        {
            this.CommentId = comment.CommentId;
            this.CommentDate = comment.CommentDate;
            this.User = comment.User;
            this.CommentContent = comment.CommentContent;
            this.CommentStars = comment.CommentStars;
            this.Event = comment.Event;
        }
        public Comment(int CommentId)
        {
            Comment comment = GetCommentById(CommentId);
            this.CommentId = comment.CommentId;
            this.CommentDate = comment.CommentDate;
            this.User = comment.User;
            this.CommentContent = comment.CommentContent;
            this.CommentStars = comment.CommentStars;
            this.Event = comment.Event;
        }

        #endregion
        #region GetComment

        public Comment GetCommentBySql(string sql)
        {
            DataSet dataSet = DoQueries.ExecuteDataSet(sql);
            try
            {
                Comment comment = new Comment();
                if (dataSet == null || dataSet.Tables[0].Rows.Count == 0)
                {
                    return null;
                }
                comment.CommentId = int.Parse(dataSet.Tables[0].Rows[0]["CommentId"].ToString());
                comment.CommentDate = DateTime.Parse(dataSet.Tables[0].Rows[0]["CommentDate"].ToString());
                comment.User = new MyUser(int.Parse(dataSet.Tables[0].Rows[0]["UserId"].ToString()));
                comment.CommentContent = dataSet.Tables[0].Rows[0]["Comment"].ToString();
                comment.CommentStars = int.Parse(dataSet.Tables[0].Rows[0]["CommentStars"].ToString());
                if (int.Parse(dataSet.Tables[0].Rows[0]["EventId"].ToString()) != -1) comment.Event = new Event(int.Parse((dataSet.Tables[0].Rows[0]["EventId"].ToString())));
                if (int.Parse(dataSet.Tables[0].Rows[0]["ConcertId"].ToString()) != -1) comment.Event = new Concert(int.Parse((dataSet.Tables[0].Rows[0]["ConcertId"].ToString())));
                if (int.Parse(dataSet.Tables[0].Rows[0]["QRId"].ToString()) != -1) comment.Event = new QuestRoom(int.Parse((dataSet.Tables[0].Rows[0]["QRId"].ToString())));

                return comment;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        
        public Comment GetCommentById(int CommentId)
        {
            string sql = $"select * from tbComment where CommentId = {CommentId}";
            return GetCommentBySql(sql);
        }

        public static List<Comment> GetCommentsBySql(string sql)
        {
            DataSet dataSet = DoQueries.ExecuteDataSet(sql);
            List<Comment> comments = new List<Comment>();
            try
            {
                if (dataSet != null && dataSet.Tables[0].Rows.Count != 0)
                {
                    foreach(DataRow row in dataSet.Tables[0].Rows)
                    {
                        comments.Add(new Comment(int.Parse(row["CommentId"].ToString())));
                    }
                    return comments;
                }
                return null;
            }
            catch (Exception ex) 
            {
                return null;
            }
        }

        public static List<Comment> GetAllComments()
        {
            string sql = $"select * from tbComment";
            return GetCommentsBySql(sql);
        }

        public static List<Comment> GetUsersComments(int UserId)
        {
            string sql = $"select * from tbComment where UserId = {UserId}";
            return GetCommentsBySql(sql);
        }

        public static List<Comment> GetCommentsAboutEvent(int EventId, string EventType)
        {
            string sql = "";
            if (EventType == "concert") sql = $"select * from tbComment where ConcertId = {EventId}";
            if (EventType == "qr") sql = $"select * from tbComment where QRId = {EventId}";
            if (EventType == "event") sql = $"select * from tbComment where EventId = {EventId}";
            if (sql == "") return null;
            return GetCommentsBySql(sql);
        }

        #endregion
        #region AddUpdateDelete

        public static bool IfExist(Comment comment)
        {
            DataSet dataSet = null;
            //if (comment.CommentEvent is Concert) {
            if (comment.Event is Concert) {
                string sql = $"select * from tbComment " +
                $"inner join tbConcert ON tbComment.ConcertId = tbConcert.EventId" +
                $" where UserId = {comment.User.UserId} and tbComment.ConcertId = {comment.Event.EventId} and EventName = '{comment.Event.EventName}'";
                dataSet = DoQueries.ExecuteDataSet(sql);
            }
            if (comment.Event is QuestRoom)
            {
                string sql = $"select * from tbComment " +
                    $"inner join tbQuestRoom ON tbComment.QRId = tbQuestRoom.EventId" +
                    $" where UserId = {comment.User.UserId} and tbComment.QRId = {comment.Event.EventId} and EventName = '{comment.Event.EventName}'";
                dataSet = DoQueries.ExecuteDataSet(sql);
            }
            else if (!(comment.Event is Concert || comment.Event is QuestRoom))
            { 
                string sql = $"select * from tbComment " +
                    $"inner join tbEvent ON tbComment.EventId = tbEvent.EventId" +
                    $" where UserId = {comment.User.UserId} and tbComment.EventId = {comment.Event.EventId} and EventName = '{comment.Event.EventName}'";
                dataSet = DoQueries.ExecuteDataSet(sql);
            }

            try
            {
                if (dataSet != null && dataSet.Tables[0].Rows.Count !=0) return true;
                return false;
            }
            catch (Exception ex)
            {
                return true;
            }
        }



        public static string AddComment(Comment comment)
        {
            int eventId = -1; int concertId = -1; int qrId = -1;
            if (comment.Event is Concert) { concertId = comment.Event.EventId;  }
            if (comment.Event is QuestRoom) { qrId = comment.Event.EventId;  }
            else if (!(comment.Event is QuestRoom || comment.Event is Concert)) { eventId = comment.Event.EventId; }
            string sql = $"insert into tbComment (CommentDate, UserId, Comment, CommentStars, EventId, ConcertId, QRId) values (#{comment.CommentDate}#, {comment.User.UserId}, '{comment.CommentContent}', {comment.CommentStars}, {eventId}, {concertId}, {qrId});";
            try
            {
                if (IfExist(comment)) return "Comment alredy exists";
                DoQueries.ExecuteNonQuery(sql);
                return "Added successfully";
            }
            catch (Exception ex)
            {
                return "Errordb";
            }
        }

        public static string UpdateComment(Comment comment)
        {
            int eventId = -1; int concertId = -1; int qrId = -1;
            if (comment.Event is Concert) { concertId = comment.Event.EventId; }
            if (comment.Event is QuestRoom) { qrId = comment.Event.EventId; }
            else if (!(comment.Event is QuestRoom || comment.Event is Concert)) { eventId = comment.Event.EventId; }

            string sql = $"update tbComment set CommentDate = #{comment.CommentDate}#, UserId = {comment.User.UserId}, Comment = '{comment.CommentContent}', CommentStars = {comment.CommentStars}, EventId = {eventId}, ConcertId = {concertId}, QRId = {qrId} where CommentId= {comment.CommentId}";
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

        public static string DeleteComment(Comment comment)
        {
            string sql = $"delete from tbComment where CommentId = {comment.CommentId}";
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