using InterfaceVers1.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace InterfaceVers1
{
    public partial class EventDetails : System.Web.UI.Page
    {
        Services.WebService ws = new Services.WebService();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                int eventId;
                string type = Request.QueryString["type"];
                if ((int.TryParse(Request.QueryString["EventId"], out eventId)))
                {
                    LoadEvent(eventId, type);
                }
                lblmessage.Visible = false;
            }
        }

        private void LoadEvent(int eventId, string type)
        {
            Event @event = GetEvent(eventId, type);
            lblName.Text = @event.EventName;
            lblPlaceAdress.Text = @event.Place.PlaceCity + ", " + @event.Place.PlaceAdress;
            lblDate.Text = @event.EventDate.ToString("dd/MM/yyyy HH:mm");
            lblDescription.Text = @event.EventDescription;
            lblPrice.Text = @event.EventPrice.ToString() + " ₪";
            lblPlaceContacts.Text = "<b>Contacts: </b> +972 " + @event.Place.PlaceContacts.ToString();
            lblEventImage.Text = "<img src= \"" + @event.EventImage + "\"";
            lblPlaceImage.Text = "<img src= \"" + @event.Place.PlaceImage + "\"";

            if (type == "concert")
            {
                Concert concert = ws.GetConcertById(eventId);
                lblConcertPerformer.Text = "<b>Performer: </b>" + concert.ConcertPerformer + "<br>";
            }
            else lblConcertPerformer.Visible = false;

            if (type == "qr")
            {
                QuestRoom qr = ws.GetQuestRoomById(eventId);
                if (qr.Available) lblQRIsAvailable.Text = "Is Available";
                else lblQRIsAvailable.Text = "Is not Available";
                lblQRAgeMin.Text = "Available for peole aged " + qr.QRAgeMin.ToString();
                lblQRAgeMax.Text = " to " + qr.QRAgeMax.ToString() + " y. o.";
            }
            else {
                lblQRIsAvailable.Visible = false;
                lblQRAgeMin.Visible = false;
                lblQRAgeMax.Visible = false;
            }
        }

        private Event GetEvent(int id, string type)
        {
            switch (type)
            {
                case "concert":
                    return ws.GetConcertById(id);

                case "qr":
                    return ws.GetQuestRoomById(id);

                default:
                    return ws.GetEventById(id);
            }
        }

        protected void btnAdd_Click(object sender, EventArgs e)
        {

            string type = "";
            if (Request.QueryString["type"] == "concert") type = "C";
            if (Request.QueryString["type"] == "qr") type = "Q";
            if (Request.QueryString["type"] == "event") type = "E";

            string result = "";

            if (Session["User"] != null)
            {
                int rating = int.Parse(Request.Form["rating"]);

                if (rating == 0) ErrorMessage.Text = "Please rate the event to leave a comment.";
                else
                {
                    if (!ws.IfUserCommentedAboutEvent(((MyUser)Session["User"]).UserId, int.Parse(Request.QueryString["EventId"]), Request.QueryString["type"]))
                    {
                        result = ws.AddComment(
                        DateTime.Now,
                        ((MyUser)Session["User"]).UserId,
                        tbNewComment.Text.Trim(),
                        rating,
                        type,
                        int.Parse(Request.QueryString["EventId"]));
                    }
                    else ErrorMessage.Text = "You have already left a comment about this event. According to our platform's policy, you can only leave one comment per event.";
                }
            }
            else
            {
                ErrorMessage.Text = "You have to be logged in to leave a comment.";
            }

            tbNewComment.Text = "";
        }

        protected void btnBookTicket_Click(object sender, EventArgs e)
        {
            if (Session["User"] != null)
            {
                MyUser user = (MyUser)(Session["User"]); 
                if (ws.GetCustomerByUserId(user.UserId) != null)
                {
                    string type = "";
                    if (Request.QueryString["type"] == "concert") type = "C";
                    if (Request.QueryString["type"] == "qr") type = "Q";
                    if (Request.QueryString["type"] == "event") type = "E";

                    int eventId = int.Parse(Request.QueryString["EventId"]);

                    Customer customer = ws.GetCustomerByUserId(user.UserId);

                    string result = ws.AddTicket(type, eventId, customer.CustomerId);

                    if (result == "Added successfully")
                    {
                        lblmessage.Visible = true;
                        lblmessage.Text = "Ticket has been booked successfully ✔";
                        return;
                    }

                    if (result == "Ticket alredy exists")
                    {
                        lblmessage.Visible = true;
                        lblmessage.Text = "You have already booked a ticket. Check your profile!";
                        return;
                    }

                    else
                    {
                        lblmessage.Visible = true;
                        lblmessage.Text = "Something went wrong! Try again later.";
                    }
                }
                else
                {
                    lblmessage.Visible = true;
                    lblmessage.Text = "You have to fill customer information before booking a ticket. Check your profile!";
                }
            }
            else
            {
                lblmessage.Visible = true;
                lblmessage.Text = "You have to sign up before booking a ticket.";
            }
        }

        protected string GetStarsRating(object sender, EventArgs e)
        {
            string ratingValue = Request.Form["rating"];

            int rating = 0;

            if (!string.IsNullOrEmpty(ratingValue))
            {
                rating = int.Parse(ratingValue);
            }

            if (rating == 0)
            {
                return "Please rate the event to leave a comment.";
            }

            return rating.ToString();
        }

    }
}