<%@ Page Title="" Language="C#" MasterPageFile="~/MasterAdmin.Master" AutoEventWireup="true" CodeBehind="AdminComment.aspx.cs" Inherits="InterfaceVers1.WebForm2" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
        <link rel="stylesheet" href="./css/AdminUsersStyle.css">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainPlaceHolder" runat="server">
        <div class="container">
    <div class="add-block">
        <h3>Add new Comment</h3>
        <hr />
        <div class="input-box">
            <h5>Date: </h5>
            <asp:TextBox  CssClass="input" ID="tbNewDate" runat="server"  TextMode="Date" />
        </div>
        <div class="input-box">
            <h5>User Email: </h5> <asp:TextBox CssClass="input" ID="tbNewUserEmail" runat="server" />
        </div>
        <div class="input-box">
            <h5>Comment: </h5> <asp:TextBox TextMode="MultiLine" Rows="7" CssClass="input-comment input" ID="tbNewComment" runat="server" />
        </div>
        
        <div class="input-box-3-in-line">
        <div class="input-box">
            <h5>Stars: </h5> <asp:TextBox CssClass="input" ID="tbNewStars" runat="server" /> 
        </div>
        <div class="input-box">
             <h5>EventType: </h5>
             <asp:DropDownList CssClass="input input-eventtype" ID="tbNewTypeOfEvent" runat="server">
                <asp:ListItem Text="Event" Value="E" />
                <asp:ListItem Text="Concert" Value="C" />
                <asp:ListItem Text="QuestRoom" Value="Q" />
             </asp:DropDownList>
         </div>
         <div class="input-box">
            <h5>EventId: </h5> <asp:TextBox CssClass="input" ID="tbNewEventId" runat="server" />
        </div>
        </div>

        <asp:Button ID="btnAdd" CssClass="button" runat="server" Text="Add Comment" OnClick="btnAdd_Click" />
    </div>
    <div class="show-block">
        <h3>Admin: Comment</h3>
        <hr />
        <asp:ListView ID="lvComments" runat="server"
            DataKeyNames="CommentId"
            OnItemEditing="lvComments_ItemEditing"
            OnItemDeleting="lvComments_ItemDeleting"
            OnItemCanceling="lvComments_ItemCanceling">

            <LayoutTemplate>
                <asp:PlaceHolder runat="server" ID="itemPlaceholder" />
            </LayoutTemplate>
            
            <ItemTemplate>
                <div class="content-card">
                    <p>ID: <%# Eval("CommentId") %></p>
                    <p>Date: <%# Eval("CommentDate", "{0:dd.MM.yyyy}") %></p>
                    <p>User Email: <%# Eval("User.UserEmail") %></p>
                    <p>Comment: <%# Eval("CommentContent") %></p>
                    <p>Stars: <%# Eval("CommentStars") %> </p> 
                    <p>EventType: <%# Eval("Event").GetType().Name %></p>
                    <p>EventId: <%#Eval("Event.EventId") %></p>
                    <div class="single-button-box">
                        <asp:LinkButton runat="server" CssClass="button" CommandName="Delete" Text="Delete" />
                    </div>
                </div>
            </ItemTemplate>
            
            

        </asp:ListView>
        </div>
    </div>
</asp:Content>
