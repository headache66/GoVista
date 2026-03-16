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
            <h5>UserId: </h5> <asp:TextBox CssClass="input" ID="tbNewUserId" runat="server" />
        </div>
        <div class="input-box">
            <h5>Comment: </h5> <asp:TextBox TextMode="MultiLine" Rows="7" CssClass="input-comment input" ID="tbNewComment" runat="server" />
        </div>
        <div class="input-box">
            <h5>Stars: </h5> <asp:TextBox CssClass="input" ID="tbNewStars" runat="server" /> 
        </div>
        <div class="input-box-3-in-line">
         <div class="input-box">
            <h5>EventId: </h5> <asp:TextBox CssClass="input" ID="tbNewEventId" runat="server" />
        </div>
         <div class="input-box">
            <h5>ConcertId: </h5> <asp:TextBox CssClass="input" ID="tbNewConcertId" runat="server" />
        </div>
         <div class="input-box">
            <h5>QRId: </h5> <asp:TextBox CssClass="input" ID="tbNewQRId" runat="server" />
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
            OnItemUpdating="lvComments_ItemUpdating"
            OnItemDeleting="lvComments_ItemDeleting"
            OnItemCanceling="lvComments_ItemCanceling">

            <LayoutTemplate>
                <asp:PlaceHolder runat="server" ID="itemPlaceholder" />
            </LayoutTemplate>
            
            <ItemTemplate>
                <div class="content-card">
                    <p>ID: <%# Eval("CommentId") %></p>
                    <p>Date: <%# Eval("CommentDate", "{0:dd.MM.yyyy}") %></p>
                    <p>UserId: <%# Eval("UserId") %></p>
                    <p>Comment: <%# Eval("CommentContent") %></p>
                    <p>Stars: <%# Eval("CommentStars") %> </p> 
                    <p>EventId: <%#Eval("EventId") %></p>
                    <p>ConcertId: <%#Eval("ConcertId") %></p>
                    <p>QRId: <%#Eval("QRId") %></p>
<%--                    <p>ConcertId: <%# Eval("ConcertId") %></p>
                    <p>QRId: <%# Eval("QRId") %></p>--%>
                    <div class="button-box">
                        <asp:LinkButton runat="server" CssClass="button" CommandName="Edit" Text="Edit" />
                        <asp:LinkButton runat="server" CssClass="button" CommandName="Delete" Text="Delete" />
                    </div>
                </div>
            </ItemTemplate>
            
            
            <EditItemTemplate>
                <div class="edit-block">
                    <h3>Edit Comment</h3>
                    <hr />
                    <div class="input-box">
                        <h5>Date: </h5>
                        <asp:TextBox
                             CssClass="input"
                            ID="tbEditDate"
                            runat="server"
                            Text='<%# Bind("CommentDate", "{0:yyyy-MM-dd}") %>'
                            TextMode="Date" />
                    </div>
                    <div class="input-box">
                        <h5>UserId: </h5>
                        <asp:TextBox CssClass="input" ID="tbEditUserId" runat="server" Text='<%# Bind("UserId") %>' />
                    </div>
                    <div class="input-box">
                        <h5>Comment: </h5>
                        <asp:TextBox TextMode="MultiLine" Rows="7" CssClass="input-comment input" ID="tbEditComment" runat="server" Text='<%# Bind("CommentContent") %>' />
                    </div>
                    <div class="input-box">
                        <h5>Stars: </h5>
                        <asp:TextBox CssClass="input" ID="tbEditStars" runat="server" Text='<%# Bind("CommentStars") %>' />
                    </div>
                    <div class="input-box-3-in-line">
                    <div class="input-box">
                        <h5>EventId: </h5>
                        <asp:TextBox CssClass="input" ID="tbEditEventId" runat="server" Text='<%# Bind("EventId") %>' />
                    </div>
                    <div class="input-box">
                        <h5>ConcertId: </h5>
                        <asp:TextBox CssClass="input" ID="tbEditConcertId" runat="server" Text='<%# Bind("ConcertId") %>' />
                    </div>
                    <div class="input-box">
                        <h5>QRId: </h5>
                        <asp:TextBox CssClass="input" ID="tbEditQRId" runat="server" Text='<%# Bind("QRId") %>' />
                    </div>
                    </div>
                    <div class="but-box">
                        <asp:LinkButton CssClass="button" runat="server" CommandName="Update" Text="Save" />
                        <asp:LinkButton CssClass="button" runat="server" CommandName="Cancel" Text="Cancel" />
                    </div>
                </div>
            </EditItemTemplate>
        </asp:ListView>
        </div>
    </div>
</asp:Content>
