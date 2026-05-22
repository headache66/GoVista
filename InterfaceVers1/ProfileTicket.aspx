<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.Master" AutoEventWireup="true" CodeBehind="ProfileTicket.aspx.cs" Inherits="InterfaceVers1.ProfileTicket" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <link rel="stylesheet" href="./css/ProfilePageStyle.css">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="sec-1">
        <div class="container">
            <div class="content-box">
                <div class="profile-menu">
                    <a href="ProfileTicket.aspx">My Bookings</a>
                    <hr />
                    <a href="ProfileComment.aspx">My comments</a>
                    <hr />
                    <a href="ProfileCustomer.aspx">Customer Information</a>
                </div>
                <asp:HiddenField ID="hfCustomerId" runat="server" />
                <div class="tickets-block" id="tickets-block">
                    <div class="message-box">
                        <asp:Label ID="lblErrorMessage" runat="server" CssClass="lbl" />
                        <asp:Label ID="lblNoTickets" runat="server" CssClass="lbl" />
                        <asp:Button ID="btnCustomerInformation" runat="server" Text="Fill In Customer Information" onclick="CustomerInformationButton_Click" CssClass="but"/>
                    </div>
                </div>
            </div>
            <div class="profile-box">
                <div class="profile-card">
                    <div class="i-box">
                        <i class="fa-regular fa-circle-user"></i>
                    </div>
                    <div class="text-box">
                        <div id="profile-card-content"></div>
                        <button class="but" type="button" id="profile-card-but" onclick="OpenChangeDataForm();">Change User Data</button>
                    </div>
                </div>

                <div class="change-form" id="change-form">
                    <h4>Change User Data</h4>
                    <asp:HiddenField ID="hfUserId" runat="server" />
                    <input id="change-nick" placeholder="New Nickname" />
                    <input id="change-phone-num" placeholder="New Phone Number" />
                    <p>To change the password you have to enter the current password first</p>
                    <input id="current-password" placeholder="Current Password" />
                    <input id="change-password" placeholder="New Password" />
                    <button type="button" onclick="ChangeUserData();">Submit</button>
                    <div id="error-box"></div>
                </div>
            </div>
        </div>
    </div>
    <script>var hfCustomer = '<%= hfCustomerId.ClientID %>';</script>
    <script>var hfUser = '<%= hfUserId.ClientID %>';</script>
    <script src="/script/ProfileScript.js"></script>
    <script src="/script/ProfileTicketsScript.js"></script>
</asp:Content>
