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
        public int UserId { get; set; }
        public string CommentContent { get; set; }
        public int CommentStars { get; set; }
        public int EventId { get; set; }
        public int ConcertId { get; set; }
        public int QRId { get; set; }

        #endregion
        #region Constructors

        public Comment() { }

        public Comment(int CommentId, DateTime CommentDate, int UserId, string CommentContent, int CommentStars, int EventId, int ConcertId, int QRId)
        {
            this.CommentId = CommentId;
            this.CommentDate = CommentDate;
            this.UserId = UserId;
            this.CommentContent = CommentContent;
            this.CommentStars = CommentStars;
            this.EventId = EventId;
            this.ConcertId = ConcertId;
            this.QRId = QRId;
         }

        public Comment(int CommentId, DateTime CommentDate, int UserId, string CommentContent, int CommentStars)
        {
            this.CommentId = CommentId;
            this.CommentDate = CommentDate;
            this.UserId = UserId;
            this.CommentContent = CommentContent;
            this.CommentStars = CommentStars;
         }

        public Comment(DateTime CommentDate, int UserId, string CommentContent, int CommentStars, int EventId, int ConcertId, int QRId)
        {
            this.CommentDate = CommentDate;
            this.UserId = UserId;
            this.CommentContent = CommentContent;
            this.CommentStars = CommentStars;
            this.EventId = EventId;
            this.ConcertId = ConcertId;
            this.QRId = QRId;
        }
        public Comment(Comment comment)
        {
            this.CommentId = comment.CommentId;
            this.CommentDate = comment.CommentDate;
            this.UserId = comment.UserId;
            this.CommentContent = comment.CommentContent;
            this.CommentStars = comment.CommentStars;
            this.EventId = comment.EventId;
            this.ConcertId = comment.ConcertId;
            this.QRId = comment.QRId;
        }
        public Comment(int CommentId)
        {
            Comment comment = GetCommentById(CommentId);
            this.CommentId = comment.CommentId;
            this.CommentDate = comment.CommentDate;
            this.UserId = comment.UserId;
            this.CommentContent = comment.CommentContent;
            this.CommentStars = comment.CommentStars;
            this.EventId = comment.EventId;
            this.ConcertId = comment.ConcertId;
            this.QRId = comment.QRId;
        }
        //public Comment(int CommentId)
        //{
        //    Comment comment = GetCommentById(CommentId);
        //    this.CommentId = comment.CommentId;
        //    this.CommentDate = comment.CommentDate;
        //    this.UserId = comment.UserId;
        //    this.CommentContent = comment.CommentContent;
        //    this.CommentStars = comment.CommentStars;
        //    this.CommentEvent = comment.CommentEvent;
        //    this.EventType = comment.EventType;
        //}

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
                comment.UserId = int.Parse(dataSet.Tables[0].Rows[0]["UserId"].ToString());
                comment.CommentContent = dataSet.Tables[0].Rows[0]["Comment"].ToString();
                comment.CommentStars = int.Parse(dataSet.Tables[0].Rows[0]["CommentStars"].ToString());
                //if (int.Parse(dataSet.Tables[0].Rows[0]["EventId"].ToString()) != -1) comment.CommentEvent = new Event(int.Parse((dataSet.Tables[0].Rows[0]["EventId"].ToString())));
                //if (int.Parse(dataSet.Tables[0].Rows[0]["ConcertId"].ToString()) != -1) comment.CommentEvent = new Concert(int.Parse((dataSet.Tables[0].Rows[0]["EventId"].ToString())));
                //if (int.Parse(dataSet.Tables[0].Rows[0]["QRId"].ToString()) != -1) comment.CommentEvent = new QuestRoom(int.Parse((dataSet.Tables[0].Rows[0]["EventId"].ToString())));
                comment.EventId = int.Parse((dataSet.Tables[0].Rows[0]["EventId"].ToString()));
                comment.ConcertId = int.Parse((dataSet.Tables[0].Rows[0]["ConcertId"].ToString()));
                comment.QRId = int.Parse((dataSet.Tables[0].Rows[0]["QRId"].ToString()));

                return comment;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        //public Comment GetCommentBySql(string sql)
        //{
        //    DataSet dataSet = DoQueries.ExecuteDataSet(sql);
        //    try
        //    {
        //        Comment comment = new Comment();
        //        if (dataSet == null || dataSet.Tables[0].Rows.Count == 0)
        //        {
        //            return null;
        //        }
        //        comment.CommentId = int.Parse(dataSet.Tables[0].Rows[0]["CommentId"].ToString());
        //        comment.CommentDate = DateTime.Parse(dataSet.Tables[0].Rows[0]["CommentDate"].ToString());
        //        comment.UserId = int.Parse(dataSet.Tables[0].Rows[0]["UserId"].ToString());
        //        comment.CommentContent = dataSet.Tables[0].Rows[0]["CommentContent"].ToString();
        //        comment.CommentStars = int.Parse(dataSet.Tables[0].Rows[0]["CommentStars"].ToString());
        //        return comment;
        //    }
        //    catch (Exception ex)
        //    {
        //        return null;
        //    }
        //}

        //public Comment GetCommentById(int CommentId, int EventType)
        //{
        //    string sql = $"select * from tbComment where CommentId = {CommentId}";
        //    return GetCommentBySql(sql, EventType);
        //}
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

        #endregion
        #region AddUpdateDelete

        public static bool IfExist(Comment comment)
        {
            DataSet dataSet;
            //if (comment.CommentEvent is Concert) {
            if (comment.ConcertId != -1) {
                string sql = $"select * from tbComment " +
                $"inner join tbConcert ON tbComment.ConcertId = tbConcert.EventId" +
                $" where UserId = {comment.UserId} and tbComment.ConcertId = {comment.ConcertId} and EventName = '{new Concert(comment.ConcertId).EventName}'";
                dataSet = DoQueries.ExecuteDataSet(sql);
            }
            if (comment.QRId != -1)
            {
                string sql = $"select * from tbComment " +
                    $"inner join tbQuestRoom ON tbComment.QRId = tbQuestRoom.EventId" +
                    $" where UserId = {comment.UserId} and tbComment.QRId = {comment.QRId} and EventName = '{new QuestRoom(comment.QRId).EventName}'";
                dataSet = DoQueries.ExecuteDataSet(sql);
            }
            else 
            { 
                string sql = $"select * from tbComment " +
                    $"inner join tbEvent ON tbComment.EventId = tbEvent.EventId" +
                    $" where UserId = {comment.UserId} and tbComment.EventId = {comment.EventId} and EventName = '{new Event(comment.EventId).EventName}'";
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

        //public static string AddComment(Comment comment)
        //{
        //    int EventId = -1;
        //    int ConcertId = -1;
        //    int QRId = -1;
        //    if (comment.CommentEvent is Concert) ConcertId = comment.CommentEvent.EventId;
        //    else if (comment.CommentEvent is QuestRoom) QRId = comment.CommentEvent.EventId;
        //    else EventId = comment.CommentEvent.EventId;
        //    string sql = $"insert into tbComment (CommentDate, UserId, Comment, CommentStars, EventId, ConcertId, QRId) values (#{comment.CommentDate}#, {comment.UserId}, '{comment.CommentContent}', {comment.CommentStars}, {EventId}, {ConcertId}, {QRId});";
        //    try
        //    {
        //        if (IfExist(comment)) return "Comment alredy exists";
        //        DoQueries.ExecuteNonQuery(sql);
        //        return "Added successfully";
        //    }
        //    catch (Exception ex) {
        //        return "Errordb";
        //    }
        //}

        public static string AddComment(Comment comment)
        {
            string sql = $"insert into tbComment (CommentDate, UserId, Comment, CommentStars, EventId, ConcertId, QRId) values (#{comment.CommentDate}#, {comment.UserId}, '{comment.CommentContent}', {comment.CommentStars}, {comment.EventId}, {comment.ConcertId}, {comment.QRId});";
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
            string sql = $"update tbComment set CommentDate = #{comment.CommentDate}#, UserId = {comment.UserId}, Comment = '{comment.CommentContent}', CommentStars = {comment.CommentStars}, EventId = {comment.EventId}, ConcertId = {comment.ConcertId}, QRId = {comment.QRId} where CommentId= {comment.CommentId}";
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