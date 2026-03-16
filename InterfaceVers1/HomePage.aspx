<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.Master" AutoEventWireup="true" CodeBehind="HomePage.aspx.cs" Inherits="InterfaceVers1.HomePage" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
        <link rel="stylesheet" href="./css/HomePageStyle.css">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="greeting-container">
        <div class="container">
            <asp:Label CssClass="greeting-message" ID="Aaa" runat="server" Visible="false"></asp:Label><br />
        </div>
    </div>
    <div id="sec-1"></div>
    <div class="section-1">
        <div class="text-box">
            <h2 class="text-animation">Relevant Propositions</h2>
            <h3 class="text-animation">for this week</h3>
        </div>
        <div class="container">

            <div id="slider" class="slider slide-in-left">
            </div>
            <div class="slider-button" onclick="MoveSlider(-1)">
                <i class="fa-solid fa-angles-left"></i>
            </div>
            <div class="slider-button-2" onclick="MoveSlider(1)">
                <i class="fa-solid fa-angles-right"></i>
            </div>
        </div>
    </div>
    
    <div id="sec-2"></div>
    <div class="section-2">
        <div class="container">
            <h2>About us</h2>
            <hr />
            <div class="info-box">
                <div class="text-box">
                    <p>Welcome to GoVista — a platform created to make discovering local activities simple,
                        inspiring, and convenient. Our mission is to connect people with meaningful experiences,
                        offering everything from escape rooms and concerts to exhibitions, workshops, and festivals.
                        </p>
                </div>
                <div class="image-box">
                    <img src="img/posters-sec-1-3.png" class="img-1"/>
                </div>
            </div>
            <div class="info-box">
                
                <div class="image-box">
                    <img src="img/image1-9-5.png" class="img-2"/>
                </div>
                <div class="text-box tb-2">
                    <p>GoVista was designed as a clear and user-friendly space for both administrators and visitors. Administrators can quickly publish new events, while users can just as easily find
                        activities that match their interests, schedule, and mood. We focus on simplicity, accessibility, and a clean 
                        interface to ensure a smooth and enjoyable experience for everyone.</p>
                </div>
            </div>
        </div>
    </div>
    <script src="/script/HomeScript.js"></script>
</asp:Content>