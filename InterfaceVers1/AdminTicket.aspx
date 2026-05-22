<%@ Page Title="" Language="C#" MasterPageFile="~/MasterAdmin.Master" AutoEventWireup="true" CodeBehind="AdminTicket.aspx.cs" Inherits="InterfaceVers1.AdminTicket" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainPlaceHolder" runat="server">
    <div class="container">
        <div class="add-block">
            <h3>Add new Ticket</h3>
            <hr />
            <div class="input-box">
                <h5>Customer ID: </h5>
                <asp:TextBox CssClass="input" ID="tbNewCustomerId" runat="server" />
            </div>

                <div class="input-box">
                    <h5>EventType: </h5>
                    <asp:DropDownList CssClass="input input-eventtype-2" ID="tbNewTypeOfEvent" runat="server">
                        <asp:ListItem Text="Event" Value="E" />
                        <asp:ListItem Text="Concert" Value="C" />
                        <asp:ListItem Text="QuestRoom" Value="Q" />
                    </asp:DropDownList>
                </div>
                <div class="input-box">
                    <h5>EventId: </h5>
                    <asp:TextBox CssClass="input" ID="tbNewEventId" runat="server" />
                </div>

            <asp:Button ID="btnAdd" CssClass="button" runat="server" Text="Add Ticket" OnClick="btnAdd_Click" />
        </div>
        <div class="show-block">
            <h3>Admin: Ticket</h3>
            <hr />
            <asp:ListView ID="lvTickets" runat="server"
                DataKeyNames="TicketId"
                OnItemEditing="lvTickets_ItemEditing"
                OnItemDeleting="lvTickets_ItemDeleting"
                OnItemCanceling="lvTickets_ItemCanceling">

                <LayoutTemplate>
                    <asp:PlaceHolder runat="server" ID="itemPlaceholder" />
                </LayoutTemplate>

                <ItemTemplate>
                    <div class="content-card">
                        <p>ID: <%# Eval("TicketId") %></p>
                        <p>User Email: <%# Eval("Customer.CustomerId") %></p>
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
