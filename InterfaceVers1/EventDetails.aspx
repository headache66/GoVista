<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.Master" AutoEventWireup="true" CodeBehind="EventDetails.aspx.cs" Inherits="InterfaceVers1.EventDetails" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <link rel="stylesheet" href="./css/EventDetailsStyle.css">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <div class="sec-1">
        <div class="header-sec">
        </div>
        <div class="container">
            <div class="img-box">
                <asp:Label ID="lblEventImage" runat="server" />
                <asp:Label ID="lblPlaceImage" runat="server" />
                <div class="add-comment-block">
                    <div class="title-box">
                        <h6>Have something to say?<br /> Leave your comment!</h6>
                    </div>
                    <div class="content-box">
                        <div class="rating">
                            <input type="radio" name="rating" id="star5" value="5">
                            <label for="star5"><i class="fa-solid fa-star"></i></label>

                            <input type="radio" name="rating" id="star4" value="4">
                            <label for="star4"><i class="fa-solid fa-star"></i></label>

                            <input type="radio" name="rating" id="star3" value="3">
                            <label for="star3"><i class="fa-solid fa-star"></i></label>

                            <input type="radio" name="rating" id="star2" value="2">
                            <label for="star2"><i class="fa-solid fa-star"></i></label>

                            <input type="radio" name="rating" id="star1" value="1">
                            <label for="star1"><i class="fa-solid fa-star"></i></label>
                        </div>

                        <div class="input-box">
                            <asp:TextBox TextMode="MultiLine" Placeholder="Your comment..." Rows="7" CssClass="input-comment" ID="tbNewComment" runat="server" />
                        </div>
                        <asp:Button ID="btnAdd" CssClass="add-button" runat="server" Text="Add Comment" OnClick="btnAdd_Click" />
                        <p class="error-message"><asp:Label ID="ErrorMessage" runat="server" CssClass="error-message"/></p>
                    </div>
                </div>
            </div>
            <div class="hr">
            </div>
            <div class="text-box">
                <div class="title-box">
                    <h3><asp:Label ID="lblName" runat="server" /></h3>
                    <div class="rating-box" id="rating-box">
                    </div>
                </div>
                <div class="content-box">
                    <div class="p-box">
                        <p>
                            <asp:Label ID="lblDate" runat="server" /></p>
                        <p>
                            <asp:Label ID="lblPlaceAdress" runat="server" /></p>
                    </div>
                    <p>
                        <asp:Label ID="lblDescription" runat="server" /></p>
                    <p>
                        <asp:Label ID="lblQRAgeMin" runat="server" /><asp:Label ID="lblQRAgeMax" runat="server" /></p>
                    <div class="p-box-three">
                        <p class="available fl">
                            <asp:Label ID="lblQRIsAvailable" runat="server" /></p>
                        <p class="fl">
                            <asp:Label ID="lblConcertPerformer" runat="server" /></p>
                        <p class="fr">
                            <asp:Label ID="lblPlaceContacts" runat="server" /></p>
                    </div>
                    <div class="but-box">
                        <p>Available for <asp:Label CssClass="price-animation" ID="lblPrice" runat="server" /></p>
                        <asp:Button ID="btnBook" CssClass="b-t-button" runat="server" Text="Book a ticket for free" OnClick="btnBookTicket_Click"  />
                    </div>
                    <div class="message-box">
                       <h6><asp:Label ID="lblmessage" runat="server"></asp:Label></h6>
                    </div>
                </div>
                <div class="comments-block" id="comments-block">
                    <div class="card">
                        <h5>No comments yet</h5>
                    </div>
                </div>
            </div>
        </div>
    </div>
        <script src="/script/EventDetailsScript.js"></script>

</asp:Content>
