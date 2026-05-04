<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.Master" AutoEventWireup="true" CodeBehind="ProfileTicket.aspx.cs" Inherits="InterfaceVers1.ProfileTicket" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <link rel="stylesheet" href="./css/ProfilePageStyle.css">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="sec-1">
        <div class="container">
            <div class="content-box">
                <div class="profile-menu">
                    <a href="ProfileTicket.aspx">My tickets</a>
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
            <div class="profile-card">
                <div class="i-box">
                    <i class="fa-regular fa-circle-user"></i>
                </div>
                <div class="text-box">
                    <h3>
                        <asp:Label ID="lblNick" runat="server" CssClass="lbl" /></h3>
                    <p>
                        Email adress:
                <asp:Label ID="lblEmail" runat="server" CssClass="lbl" />
                    </p>
                    <p>
                        Phone number: +972 
                <asp:Label ID="lblPhoneNum" runat="server" />
                    </p>
                    <a class="but">Change User Data</a>
                </div>
            </div>
        </div>
    </div>
    <script>
        var hfCustomer = '<%= hfCustomerId.ClientID %>';

    </script>
    <script src="/script/ProfileTicketsScript.js"></script>
</asp:Content>
