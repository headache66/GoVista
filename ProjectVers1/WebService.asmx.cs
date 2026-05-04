using ProjectVers1.App_Code;
using ProjectVers1.DTO;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Web;
using System.Web.Script.Services;
using System.Web.Services;
using System.Web.SessionState;
using System.Web.UI.WebControls;

namespace ProjectVers1
{
    /// <summary>
    /// Summary description for WebService
    /// </summary>
    [WebService(Namespace = "http://tempuri.org/")]
    [WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
    [System.ComponentModel.ToolboxItem(false)]
    // To allow this Web Service to be called from script, using ASP.NET AJAX, uncomment the following line. 
    // [System.Web.Script.Services.ScriptService]
    [ScriptService]
    public class WebService : System.Web.Services.WebService
    {

        #region User

        [WebMethod]
        public MyUser GetFirstUser()
        {
            MyUser user = new MyUser();
            return user.GetUserById(1);
        }

        [WebMethod]
        public MyUser GetUserById(int id)
        {
            MyUser user = new MyUser();
            return user.GetUserById(id);
        }
        [WebMethod]
        public MyUser GetUserByEmail(string email)
        {
            MyUser user = new MyUser();
            return user.GetUserByEmail(email);
        }

        [WebMethod]
        [ScriptMethod(ResponseFormat = ResponseFormat.Json)]
        public List<MyUser> GetTheUsers()
        {
            return MyUser.GetAllUsers();
        }

        [WebMethod]
        public string AddUser(string UserNick, string UserPassword, string UserEmail, string UserPhoneNum, int UserPermission)
        {
            MyUser user = new MyUser(UserNick, UserPassword, UserEmail, UserPhoneNum, UserPermission);
            return MyUser.AddUser(user);
        }

        [WebMethod]
        public MyUser LogIn(string UserEmail, string UserPassword)
        {
            MyUser user = new MyUser(UserEmail);
            if (user.UserPassword == UserPassword)
            {
                return user;
            }
            else
            {
                return null;
            }
        }

        [WebMethod]
        public string UpdateUser(int UserId, string UserNick, string UserPassword, string UserEmail, string UserPhoneNum, int UserPermission)
        {
            MyUser finalUser = new MyUser(UserId, UserNick, UserPassword, UserEmail, UserPhoneNum, UserPermission);
            return MyUser.UpdateUser(finalUser);
        }

        [WebMethod]
        public string DeleteUser(int UserId)
        {
            MyUser user = new MyUser(UserId);
            return MyUser.DeteleUser(user);
        }

        [WebMethod]
        public string GetAdminPermission(int UserId)
        {
            MyUser user = new MyUser(UserId);
            user.UserPermission = 1;
            return MyUser.UpdateUser(user);
        }

        #endregion

        #region Customer

        [WebMethod]
        public Customer GetCustomerById(int id)
        {
            Customer customer = new Customer();
            return customer.GetCustomerById(id);
        }

        [WebMethod]
        public List<Customer> GetTheCustomers()
        {
            return Customer.GetAllCustomers();
        }

        [WebMethod]
        public Customer GetCustomerByUserId(int UserId)
        {
            Customer customer = new Customer();
            return customer.GetCustomerByUserId(UserId);
        }

        [WebMethod]
        public string AddCustomer(string CustomerFName, string CustomerLName, string CustomerAdress, int UserId, string CustomerPassport)
        {
            Customer customer = new Customer(CustomerFName, CustomerLName, CustomerAdress, UserId, CustomerPassport);
            return Customer.AddCustomer(customer);

        }

        [WebMethod]
        public string AddCustomerWithUserEmail(string CustomerFName, string CustomerLName, string CustomerAdress, string UserEmail, string CustomerPassport)
        {
            MyUser user = new MyUser(UserEmail);
            Customer customer = new Customer(CustomerFName, CustomerLName, CustomerAdress, user.UserId, CustomerPassport);
            return Customer.AddCustomer(customer);

        }

        [WebMethod]
        public string UpdateCustomer(int CustomerId, string CustomerFName, string CustomerLName, string CustomerAdress, int UserId, string CustomerPassport)
        {
            Customer customer = new Customer(CustomerId, CustomerFName, CustomerLName, CustomerAdress, UserId, CustomerPassport);
            return Customer.UpdateCustomer(customer);
        }

        [WebMethod]
        public string UpdateCustomerWithUserEmail(int CustomerId, string CustomerFName, string CustomerLName, string CustomerAdress, string UserEmail, string CustomerPassport)
        {
            MyUser user = new MyUser(UserEmail);
            Customer customer = new Customer(CustomerId, CustomerFName, CustomerLName, CustomerAdress, user.UserId, CustomerPassport);
            return Customer.UpdateCustomer(customer);
        }

        [WebMethod] 
        public string DeleteCustomer (int CustomerId)
        {
            Customer customer = new Customer(CustomerId);
            return Customer.DeleteCustomer(customer);
        }

        #endregion

        #region Place

        [WebMethod]
        public Place GetPlaceById (int PlaceId)
        {
            return new Place(PlaceId);
        }

        [WebMethod]
        public List<Place> GetThePlaces ()
        {
            return Place.GetAllPlaces();
        }

        [WebMethod]
        public string AddPlace(string PlaceCity, string PlaceAdress, string PlaceContacts, string PlaceImage)
        {
            Place place = new Place(PlaceCity, PlaceAdress, PlaceContacts, PlaceImage);
            return Place.AddPlace(place);
        }

        [WebMethod]
        public string UpdatePlace(int PlaceId, string PlaceCity, string PlaceAdress, string PlaceContacts, string PlaceImage)
        {
            Place place = new Place(PlaceId, PlaceCity, PlaceAdress, PlaceContacts, PlaceImage);
            return Place.UpdatePlace(place);
        }

        [WebMethod]
        public string DeletePlace (int PlaceId)
        {
            return Place.DeletePlace(new Place(PlaceId));
        }

        #endregion

        #region Visa 

        [WebMethod]
        public Visa GetVisaById (int VisaId)
        {
            Visa visa = new Visa(VisaId);
            return visa;
        }

        [WebMethod] 
        public List<Visa> GetTheVisas()
        {
            return Visa.GetaAllVisas();
        }

        [WebMethod] 
        public string AddVisa(string VisaCardNum, DateTime VisaCardDate, int CustomerId)
        {
            Visa visa = new Visa(VisaCardNum, VisaCardDate, CustomerId);
            return Visa.AddVisa(visa);
        }

        [WebMethod] 
        public string UpdateVisa(int VisaId, string VisaCardNum, DateTime VisaCardDate, int CustomerId)
        {
            Visa visa = new Visa(VisaId, VisaCardNum, VisaCardDate, CustomerId);
            return Visa.UpdateVisa(visa);
        }

        [WebMethod] 
        public string DeleteVisa(int VisaId)
        {
            return Visa.DeleteVisa(new Visa(VisaId));
        }

        #endregion

        #region Event
        [WebMethod]
        public Event GetEventById(int EventId)
        {
            return new Event(EventId);
        }

        [WebMethod]
        [ScriptMethod(ResponseFormat = ResponseFormat.Json)]
        public List<Event> GetTheEvents()
        {
            return Event.GetAllEvents();
        }

        [WebMethod]
        public List<Event> GetEventsConcertsQRs()
        {
            return Event.GetAllEventsConcertsQRs();
        }

        [WebMethod]
        public string AddEvent(string EventName, int EventPrice, int PlaceId, DateTime EventDate, string EventDescription, string EventImage)
        {
            Event e = new Event(EventName, EventPrice, PlaceId, EventDate, EventDescription, EventImage);
            return Event.AddEvent(e);
        }

        [WebMethod]
        public string UpdateEvent(int EventId, string EventName, int EventPrice, int PlaceId, DateTime EventDate, string EventDescription, string EventImage)
        {
            Event e = new Event(EventId, EventName, EventPrice, PlaceId, EventDate, EventDescription, EventImage);
            return Event.UpdateEvent(e);
        }

        [WebMethod]
        public string DeleteEvent(int EventId)
        {
            return Event.DeleteEvent(new Event(EventId));
        }

        #endregion 

        #region Concert

        [WebMethod] 
        public Concert GetConcertById(int EventId)
        {
            return new Concert(EventId);
        }

        [WebMethod]
        [ScriptMethod(ResponseFormat = ResponseFormat.Json)]
        public List<Concert> GetTheConcerts()
        {
            return Concert.GetAllConcerts();
        }

        [WebMethod] 
        public string AddConcert(string EventName, int EventPrice, int PlaceId, DateTime EventDate, string EventDescription, string EventImage, string ConcertPerformer, int ConcertAmountOfTickets)
        {
            Concert e = new Concert(EventName, EventPrice, PlaceId, EventDate, EventDescription, EventImage, ConcertPerformer, ConcertAmountOfTickets);
            return Concert.AddConcert(e);
        }

        [WebMethod] 
        public string UpdateConcert (int EventId, string EventName, int EventPrice, int PlaceId, DateTime EventDate, string EventDescription, string EventImage, string ConcertPerformer, int ConcertAmountOfTickets)
        {
            Concert e = new Concert(EventId, EventName, EventPrice, PlaceId, EventDate, EventDescription, EventImage, ConcertPerformer, ConcertAmountOfTickets);
            return Concert.UpdateConcert(e);
        }

        [WebMethod]
        public string DeleteConcert(int EventId)
        {
            return Concert.DeleteConcert(new Concert(EventId));
        }

        #endregion

        #region QuestRoom
        [WebMethod]
        public QuestRoom GetQuestRoomById(int EventId)
        {
            return new QuestRoom(EventId);
        }

        [WebMethod]
        [ScriptMethod(ResponseFormat = ResponseFormat.Json)]
        public List<QuestRoom> GetTheQuestRooms()
        {
            return QuestRoom.GetAllQuestRooms();
        }

        [WebMethod]
        [ScriptMethod(ResponseFormat = ResponseFormat.Json)]
        public List<QuestRoomDto> GetTheQuestRoomsDTO()
        {
            List<QuestRoom> qrs = QuestRoom.GetAllQuestRooms(); 

            return qrs.Select(q => new QuestRoomDto
            {
                EventId = q.EventId,
                EventName = q.EventName,
                EventDate = q.EventDate,
                EventPrice = q.EventPrice,
                PlaceId = q.Place.PlaceId,
                EventDescription = q.EventDescription,
                EventImage =q.EventImage,
                QRAgeMin = q.QRAgeMin,
                QRAgeMax = q.QRAgeMax,
                Available = q.Available
            }).ToList();
        }

        [WebMethod]
        public string AddQuestRoom(string EventName, int EventPrice, int PlaceId, DateTime EventDate, string EventDescription, string EventImage, int QRAgeMin, int QRAgeMax, bool Available)
        {
            QuestRoom e = new QuestRoom (EventName, EventPrice, PlaceId, EventDate, EventDescription, EventImage, QRAgeMin, QRAgeMax, Available);
            return QuestRoom.AddQuestRoom(e);
        }

        [WebMethod]
        public string UpdateQuestRoom(int EventId, string EventName, int EventPrice, int PlaceId, DateTime EventDate, string EventDescription, string EventImage, int QRAgeMin, int QRAgeMax, bool Available)
        {
            QuestRoom e = new QuestRoom(EventId, EventName, EventPrice, PlaceId, EventDate, EventDescription, EventImage, QRAgeMin, QRAgeMax, Available);
            return QuestRoom.UpdateQuestRoom(e);
        }

        [WebMethod]
        public string DeleteQuestRoom(int EventId)
        {
            return QuestRoom.DeleteQuestRoom(new QuestRoom(EventId));
        }

        #endregion

        #region ECQ

        [WebMethod]
        [ScriptMethod(ResponseFormat = ResponseFormat.Json)]
        public List<Event> GetECQ()
        {
            List<Event> list = new List<Event>();
            list.AddRange(Event.GetAllEvents());
            list.AddRange(Concert.GetAllConcerts());
            list.AddRange(QuestRoom.GetAllQuestRooms());
            return list;
        }

        [WebMethod]
        [ScriptMethod(ResponseFormat = ResponseFormat.Json)]
        public List<Event> GetRelevantECQ()
        {
            DateTime week = DateTime.Today.AddDays(7);
            List<Event> list = new List<Event>();
            foreach (Event e in Event.GetAllEvents())
            {
                if (DateTime.Today < e.EventDate && e.EventDate < week)
                {
                    list.Add(e);
                }
            }
            foreach (Concert e in Concert.GetAllConcerts())
            {
                if (DateTime.Today < e.EventDate && e.EventDate < week)
                {
                    list.Add(e);
                }
            }
            return list;
        }

        #endregion

        #region Comment

        [WebMethod]
        public Comment GetCommentById(int CommentId)
        {
            return new Comment(CommentId);
        }

        [WebMethod]
        [ScriptMethod(ResponseFormat = ResponseFormat.Json)]
        public List<Comment> GetTheComments()
        {
            return Comment.GetAllComments();
        }

        [WebMethod]
        [ScriptMethod(ResponseFormat = ResponseFormat.Json)]
        public List<Comment> GetUsersComments(int UserId)
        {
            return Comment.GetUsersComments(UserId);
        }

        [WebMethod]
        [ScriptMethod(ResponseFormat = ResponseFormat.Json)]
        public List<Comment> GetCommentsAboutEvent(int EventId, string EventType)
        {
            return Comment.GetCommentsAboutEvent(EventId, EventType);
        }

        [WebMethod]
        public bool IfUserCommentedAboutEvent(int UserId, int EventId, string EventType)
        {
            List<Comment> list = Comment.GetCommentsAboutEvent(EventId, EventType);
            if (list == null) return false;
            foreach(Comment c in list)
            {
                if (c == null) continue;
                if (c.User.UserId == UserId) return true;
            }
            return false;
        }

        [WebMethod]
        public string AddComment(DateTime CommentDate, int UserId, string CommentContent, int CommentStars, string EventType, int EventId)
        {
            
            return Comment.AddComment(new Comment(CommentDate, UserId, CommentContent, CommentStars, EventType, EventId));
        }

        [WebMethod]
        public string UpdateComment(int CommentId, DateTime CommentDate, int UserId, string CommentContent, int CommentStars, string EventType, int EventId)
        {
            
            return Comment.UpdateComment(new Comment(CommentId, CommentDate, UserId, CommentContent, CommentStars, EventType, EventId));
        }

        [WebMethod]
        public string DeleteComment(int CommentId)
        {
            return Comment.DeleteComment(new Comment(CommentId));
        }

        #endregion

        #region Ticket

        [WebMethod]
        public Ticket GetTicketById(int TicketId)
        {
            return new Ticket(TicketId);
        }

        [WebMethod]
        public List<Ticket> GetTheTickets()
        {
            return Ticket.GetAllTickets();
        }

        [WebMethod]
        [ScriptMethod(ResponseFormat = ResponseFormat.Json)]
        public List<Ticket> GetCustomersTickets(int CustomerId)
        {
            return Ticket.GetCustomersTickets(CustomerId);
        }

        [WebMethod]
        [ScriptMethod(ResponseFormat = ResponseFormat.Json)]
        public List<Ticket> GetTicketsForEvent(int EventId, string EventType)
        {
            return Ticket.GetSoldTicketsOfEvent(EventId, EventType);
        }

        [WebMethod]
        public string AddTicket(string EventType, int EventId, int CustomerId)
        {

            return Ticket.AddTicket(new Ticket(EventType, EventId, CustomerId));
        }


        [WebMethod]
        [ScriptMethod(ResponseFormat = ResponseFormat.Json)]
        public string DeleteTicket(int TicketId)
        {
            return Ticket.DeleteTicket(new Ticket(TicketId));
        }

        #endregion

    }
}
