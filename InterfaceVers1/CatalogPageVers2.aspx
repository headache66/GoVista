<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.Master" AutoEventWireup="true" CodeBehind="CatalogPageVers2.aspx.cs" Inherits="InterfaceVers1.WebForm10" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <link rel="stylesheet" href="./css/CatalogPageStyleVers2.css">
 
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    
    <div class="main-sec">
        <div class="header-sec">
            <div class="container">
                
                <h4>On the GoVista website, you can discover listings for concerts,
                    escape rooms, and a wide range of engaging events — from charity auctions to board game clubs. Convenient filters let you sort events by type making it easy to find exactly what you’re looking for. You may also search by key word if you are looking for something specific.</h4>
            </div>
        </div>
        <div class="container">
            
            <div class="sort-menu">
                <button type="button" id="eventBtn">Events</button>
                <button type="button" id="concertBtn">Concerts</button>
                <button type="button" id="qrBtn">Quest Rooms</button>
                <div class="input-box" id="input-box">
                    <input id="search-input" placeholder="Event name..."/>
                    <button type="button" id="search-button"><i class="fa-solid fa-magnifying-glass"></i></button>
                </div>
            </div>
            <div id="cardsContainer" runat="server" ClientIDMode="Static">
                <div class="column" id="c-1"></div>
                <div class="column" id="c-2"></div>
                <div class="column" id="c-3"></div>
            </div>
        </div>
    </div>
    <script src="/script/CatalogPageScript.js"></script>

</asp:Content>

