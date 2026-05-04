<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.Master" AutoEventWireup="true" CodeBehind="ProfileCustomer.aspx.cs" Inherits="InterfaceVers1.ProfileCustomer" %>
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
                <div class="customer-information">
                    <h3>Customer Information</h3>
                    <hr />
                    <p><asp:Label ID="lblFName" runat="server" CssClass="lbl" /></p>
                    <p><asp:Label ID="lblLName" runat="server" CssClass="lbl" /></p>
                    <p><asp:Label ID="lblAdress" runat="server" CssClass="lbl" /></p>
                    <p><asp:Label ID="lblPassport" runat="server" CssClass="lbl" /></p>
                    <div class="error-message-box">
                    <p><asp:Label ID="ErrorMessage" runat="server" CssClass="lbl error-message" /></p>
                        </div>
                    <asp:Button ID="btnCustomerInformation" runat="server" Text="Text" OnClick="CustomerInformationButton_Click" CssClass="but"/>
                </div>
                <div class="visa-selection">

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
</asp:Content>
