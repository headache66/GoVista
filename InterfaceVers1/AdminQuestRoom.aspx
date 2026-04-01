<%@ Page Title="" Language="C#" MasterPageFile="~/MasterAdmin.Master" AutoEventWireup="true" CodeBehind="AdminQuestRoom.aspx.cs" Inherits="InterfaceVers1.WebForm7" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
            <link rel="stylesheet" href="./css/AdminUsersStyle.css">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainPlaceHolder" runat="server">
                <div class="container">
    <div class="add-block">
        <h3>Add new Quest Room</h3>
        <hr />
        <div class="input-box-2-in-line">
            <div class="input-box two-in-two">
                <h5>Name: </h5>
                <asp:TextBox CssClass="input" ID="tbNewName" runat="server" />
            </div>
            <div class="input-box one-in-two">
                <h5>Available: </h5>
                <asp:TextBox CssClass="input" ID="tbNewAvailable" runat="server" />
            </div>
        </div>
        <div class="input-box-2-in-line">

            <div class=" input-box one-in-two">
                <h5>Place ID: </h5>
                <asp:TextBox CssClass="input" ID="tbNewPlaceId" runat="server" />
            </div>
            <div class="input-box two-in-two">
                <h5>Date: </h5>
                <asp:TextBox CssClass="input" ID="tbNewDate" runat="server" TextMode="DateTimeLocal" />
            </div>
        </div>
        <div class="input-box">
            <h5>Description: </h5>
            <asp:TextBox TextMode="MultiLine" Rows="2" CssClass="input-comment input" ID="tbNewDescription" runat="server" />
        </div>
        <div class="input-box-3-in-line">
            <div class="input-box">
                <h5>Price: </h5>
                <asp:TextBox CssClass="input" ID="tbNewPrice" runat="server" />
            </div>
            <div class="input-box">
                <h5>Min Age: </h5>
                <asp:TextBox CssClass="input" ID="tbNewMinAge" runat="server" />
            </div>
            <div class="input-box">
                <h5>Max Age: </h5>
                <asp:TextBox CssClass="input" ID="tbNewMaxAge" runat="server" />
            </div>
        </div>
        <div class="input-box">
            <h5>Image: </h5>
            <asp:TextBox CssClass="input" ID="tbNewImage" runat="server" />
        </div>
        <asp:Button ID="btnAdd" CssClass="button" runat="server" Text="Add Event" OnClick="btnAdd_Click" />
    </div>
                    <div class="show-block">
                        <h3>Admin: Quest Room</h3>
        <hr />
        <asp:ListView ID="lvQRs" runat="server"
            DataKeyNames="EventId"
            OnItemEditing="lvQRs_ItemEditing"
            OnItemUpdating="lvQRs_ItemUpdating"
            OnItemDeleting="lvQRs_ItemDeleting"
            OnItemCanceling="lvQRs_ItemCanceling">

            <LayoutTemplate>
                <asp:PlaceHolder runat="server" ID="itemPlaceholder" />
            </LayoutTemplate>

            <ItemTemplate>
                <div class="content-card">
                    <p>ID: <%# Eval("EventId") %></p>
                    <p>Name: <%# Eval("EventName") %></p>
                    <p>Price: <%# Eval("EventPrice") %> ₪</p>
                    <p>PlaceId: <%# Eval("Place.PlaceId") %> </p>
                    <p>Date: <%# Eval("EventDate", "{0:yyyy.MM.dd HH:mm}") %></p>
                    <p>Description: <%#Eval("EventDescription") %></p>
                    <p>Min Age: <%# Eval("QRAgeMin") %></p>
                    <p>Max Age: <%# Eval("QRAgeMax") %></p>
                    <p>Available: <%# Eval("Available") %></p>
                    <p>Image: </p>
                    <asp:Image
                        ID="imgEvent"
                        runat="server"
                        ImageUrl='<%# Eval("EventImage") %>' CssClass="image" />
                    <div class="button-box">
                        <asp:LinkButton runat="server" CssClass="button" CommandName="Edit" Text="Edit" />
                        <asp:LinkButton runat="server" CssClass="button" CommandName="Delete" Text="Delete" />
                    </div>
                </div>
            </ItemTemplate>


            <EditItemTemplate>
                <div class="edit-block">
                    <h3>Edit Quest Room</h3>
                    <hr />
                    <div class="input-box-2-in-line">
                        <div class="input-box two-in-two">
                            <h5>Name: </h5>
                            <asp:TextBox CssClass="input" ID="tbEditName" runat="server" Text='<%# Bind("EventName") %>' />
                        </div>
                        <div class="input-box one-in-two">
                            <h5>Available: </h5>
                            <asp:TextBox CssClass="input" ID="tbEditAvailable" runat="server" Text='<%# Bind("Available") %>' />

                        </div>
                    </div>
                    <div class="input-box-2-in-line">
                        <div class="input-box one-in-two">
                            <h5>Price: </h5>
                            <asp:TextBox CssClass="input" ID="tbEditPrice" runat="server" Text='<%# Bind("EventPrice") %>' />
                        </div>


                        <div class="input-box two-in-two">
                            <h5>Date: </h5>
                            <asp:TextBox
                                CssClass="input"
                                ID="tbEditDate"
                                runat="server"
                                Text='<%# Bind("EventDate", "{0:yyyy-MM-ddTHH:mm}") %>'
                                TextMode="DateTimeLocal" />
                        </div>
                    </div>
                    <div class="input-box">
                        <h5>Description: </h5>
                        <asp:TextBox TextMode="MultiLine" Rows="2" CssClass="input-comment input" ID="tbEditDescription" runat="server" Text='<%# Bind("EventDescription") %>' />
                    </div>
                    <div class="input-box-3-in-line">
                        <div class="input-box">
                            <h5>Place ID: </h5>
                            <asp:TextBox CssClass="input" ID="tbEditPlaceId" runat="server" Text='<%# Bind("Place.PlaceId") %>' />
                        </div>
                        <div class="input-box">
                            <h5>Min Age: </h5>
                            <asp:TextBox CssClass="input" ID="tbEditMinAge" runat="server" Text='<%# Bind("QRAgeMin") %>' />
                        </div>
                        <div class="input-box">
                            <h5>Max Age: </h5>
                            <asp:TextBox CssClass="input" ID="tbEditMaxAge" runat="server" Text='<%# Bind("QRAgeMax") %>' />
                        </div>
                    </div>
                    <div class="input-box-image input-box">
                        <h5>Image: </h5>
                        <asp:Image
                            ID="imgPreview"
                            runat="server"
                            ImageUrl='<%# Eval("EventImage") %>' 
                            CssClass="m-h-170px image" />
                        <br />
                        <asp:TextBox
                            ID="tbEditImage"
                            runat="server"
                            Text='<%# Bind("EventImage") %>'
                            CssClass="input" />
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
