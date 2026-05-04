using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Web;
using ProjectVers1.App_Code;

namespace ProjectVers1.App_Code
{
    public class Ticket
    {
        #region Properties

        public int TicketId { get; set; }
        public Customer Customer { get; set; }
        public Event Event { get; set; }



        #endregion
        #region Constructors

        public Ticket() { }

        public Ticket(int TicketId, string EventType, int EventId, int CustomerId)
        {
            this.TicketId = TicketId;
            this.Customer = new Customer(CustomerId);
            if (EventType == "C") this.Event = new Concert(EventId);
            if (EventType == "Q") this.Event = new QuestRoom(EventId);
            if (EventType == "E") this.Event = new Event(EventId);
        }

        public Ticket( string EventType, int EventId, int CustomerId)
        {
            this.Customer = new Customer(CustomerId);
            if (EventType == "C") this.Event = new Concert(EventId);
            if (EventType == "Q") this.Event = new QuestRoom(EventId);
            if (EventType == "E") this.Event = new Event(EventId);
        } 
        public Ticket (Ticket ticket)
        {
            this.TicketId = ticket.TicketId;
            this.Customer = ticket.Customer;
            this.Event = ticket.Event;
        }
        public Ticket (int TicketId)
        {
            Ticket ticket = GetTicketById(TicketId);
            this.TicketId = TicketId;
            this.Customer = ticket.Customer;
            this.Event = ticket.Event;
        }

        #endregion
        #region GetTicket

        public Ticket GetTicketBySql(string sql)
        {
            DataSet dataSet = DoQueries.ExecuteDataSet(sql);
            try
            {
                Ticket ticket = new Ticket();
                if (dataSet == null || dataSet.Tables[0].Rows.Count == 0)
                {
                    return null;
                }
                ticket.TicketId = int.Parse(dataSet.Tables[0].Rows[0]["TicketId"].ToString());
                ticket.Customer = new Customer (int.Parse(dataSet.Tables[0].Rows[0]["CustomerId"].ToString()));
                
                if (int.Parse(dataSet.Tables[0].Rows[0]["EventId"].ToString()) != -1) ticket.Event = new Event(int.Parse((dataSet.Tables[0].Rows[0]["EventId"].ToString())));
                if (int.Parse(dataSet.Tables[0].Rows[0]["ConcertId"].ToString()) != -1) ticket.Event = new Concert(int.Parse((dataSet.Tables[0].Rows[0]["ConcertId"].ToString())));
                if (int.Parse(dataSet.Tables[0].Rows[0]["QRId"].ToString()) != -1) ticket.Event = new QuestRoom(int.Parse((dataSet.Tables[0].Rows[0]["QRId"].ToString())));

                return ticket;
            }
            catch (Exception ex)
            {
                return null;
            }
        }


        public Ticket GetTicketById(int TicketId)
        {
            string sql = $"select * from tbTicket where TicketId = {TicketId}";
            return GetTicketBySql(sql);
        }

        public static List<Ticket> GetTicketsBySql(string sql)
        {
            DataSet dataSet = DoQueries.ExecuteDataSet(sql);
            List<Ticket> tickets = new List<Ticket>();
            try
            {
                if (dataSet != null && dataSet.Tables[0].Rows.Count != 0)
                {
                    foreach (DataRow row in dataSet.Tables[0].Rows)
                    {
                        tickets.Add(new Ticket(int.Parse(row["TicketId"].ToString())));
                    }
                    return tickets;
                }
                return null;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public static List<Ticket> GetAllTickets()
        {
            string sql = $"select * from tbTicket";
            return GetTicketsBySql(sql);
        }

        public static List<Ticket> GetCustomersTickets(int CustomerId)
        {
            string sql = $"select * from tbTicket where CustomerId = {CustomerId}";
            return GetTicketsBySql(sql);
        }

        public static List<Ticket> GetSoldTicketsOfEvent(int EventId, string EventType)
        {
            string sql = "";
            if (EventType == "concert") sql = $"select * from tbTicket where ConcertId = {EventId}";
            if (EventType == "qr") sql = $"select * from tbTicket where QRId = {EventId}";
            if (EventType == "event") sql = $"select * from tbTicket where EventId = {EventId}";
            if (sql == "") return null;
            return GetTicketsBySql(sql);
        }

        #endregion
        #region AddUpdateDelete

        public static bool IfExist(Ticket ticket)
        {
            DataSet dataSet = null;
            if (ticket.Event is Concert)
            {
                string sql = $"select * from tbTicket " +
                $"inner join tbConcert ON tbTicket.ConcertId = tbConcert.EventId" +
                $" where CustomerId = {ticket.Customer.CustomerId} and tbTicket.ConcertId = {ticket.Event.EventId} and EventName = '{ticket.Event.EventName}'";
                dataSet = DoQueries.ExecuteDataSet(sql);
            }
            if (ticket.Event is QuestRoom)
            {
                string sql = $"select * from tbTicket " +
                    $"inner join tbQuestRoom ON tbTicket.QRId = tbQuestRoom.EventId" +
                    $" where CustomerId = {ticket.Customer.CustomerId} and tbTicket.QRId = {ticket.Event.EventId} and EventName = '{ticket.Event.EventName}'";
                dataSet = DoQueries.ExecuteDataSet(sql);
            }
            else if (!(ticket.Event is Concert || ticket.Event is QuestRoom))
            {
                string sql = $"select * from tbTicket " +
                    $"inner join tbEvent ON tbTicket.EventId = tbEvent.EventId" +
                    $" where CustomerId = { ticket.Customer.CustomerId} and tbTicket.EventId = {ticket.Event.EventId} and EventName = '{ticket.Event.EventName}'";
                dataSet = DoQueries.ExecuteDataSet(sql);
            }

            try
            {
                if (dataSet != null && dataSet.Tables[0].Rows.Count != 0) return true;
                return false;
            }
            catch (Exception ex)
            {
                return true;
            }
        }



        public static string AddTicket(Ticket ticket)
        {
            int eventId = -1; int concertId = -1; int qrId = -1;
            if (ticket.Event is Concert) { concertId = ticket.Event.EventId; }
            if (ticket.Event is QuestRoom) { qrId = ticket.Event.EventId; }
            else if (!(ticket.Event is QuestRoom || ticket.Event is Concert)) { eventId = ticket.Event.EventId; }
            string sql = $"insert into tbTicket (EventId, ConcertId, QRId, CustomerId) values ({eventId}, {concertId}, {qrId}, {ticket.Customer.CustomerId});";
            try
            {
                if (IfExist(ticket)) return "Ticket alredy exists";
                DoQueries.ExecuteNonQuery(sql);
                return "Added successfully";
            }
            catch (Exception ex)
            {
                return "Errordb";
            }
        }

        public static string UpdateTicket(Ticket ticket)
        {
            int eventId = -1; int concertId = -1; int qrId = -1;
            if (ticket.Event is Concert) { concertId = ticket.Event.EventId; }
            if (ticket.Event is QuestRoom) { qrId = ticket.Event.EventId; }
            else if (!(ticket.Event is QuestRoom || ticket.Event is Concert)) { eventId = ticket.Event.EventId; }

            string sql = $"update tbTicket set EventId = {eventId}, ConcertId = {concertId}, QRId = {qrId}, CustomerId = {ticket.Customer.CustomerId} where TicketId= {ticket.TicketId}";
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

        public static string DeleteTicket(Ticket ticket)
        {
            string sql = $"delete from tbTicket where TicketId = {ticket.TicketId}";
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