<%@ Page Title="" Language="C#" MasterPageFile="~/MasterAdmin.Master" AutoEventWireup="true" CodeBehind="AdminPlace.aspx.cs" Inherits="InterfaceVers1.WebForm4" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
            <link rel="stylesheet" href="./css/AdminUsersStyle.css">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainPlaceHolder" runat="server">
    <%--  --%>
    <div class="container"> 
        <div class="add-block">
            <h3>Add new Place</h3>
            <hr />
            <div class="input-box">
                <h5>City: </h5>
                <asp:TextBox CssClass="input" ID="tbNewCity" runat="server" />
            </div>
            <div class="input-box">
                <h5>Adress: </h5>
                <asp:TextBox CssClass="input" ID="tbNewAdress" runat="server" />
            </div>
            <div class="input-box">
                <h5>Contacts: </h5>
                <asp:TextBox CssClass="input" ID="tbNewContacts" runat="server" />
            </div>
                <div class="input-box">
                    <h5>Image: </h5>
                    <asp:TextBox CssClass="input" ID="tbNewImage" runat="server" />
                </div>
            <asp:Button ID="btnAdd" CssClass="button" runat="server" Text="Add Place" OnClick="btnAdd_Click" />
        </div>
        <div class="show-block">
            <h3>Admin: Place</h3>
            <hr />
            <asp:ListView ID="lvPlaces" runat="server"
                DataKeyNames="PlaceId"
                OnItemEditing="lvPlaces_ItemEditing"
                OnItemUpdating="lvPlaces_ItemUpdating"
                OnItemDeleting="lvPlaces_ItemDeleting"
                OnItemCanceling="lvPlaces_ItemCanceling">

                <LayoutTemplate>
                    <asp:PlaceHolder runat="server" ID="itemPlaceholder" />
                </LayoutTemplate>

                <ItemTemplate>
                    <div class="content-card">
                        <p>ID: <%# Eval("PlaceId") %></p>
                        <p>City: <%# Eval("PlaceCity") %></p>
                        <p>Adress: <%# Eval("PlaceAdress") %></p>
                        <p>Contacts: <%# Eval("PlaceContacts") %></p>
                        <p>Image: </p>
                        <asp:Image
                            ID="imgPlace"
                            runat="server"
                            ImageUrl='<%# Eval("PlaceImage") %>' CssClass="image"/>
                        <div class="button-box">
                            <asp:LinkButton runat="server" CssClass="button" CommandName="Edit" Text="Edit" />
                            <asp:LinkButton runat="server" CssClass="button" CommandName="Delete" Text="Delete" />
                        </div>
                    </div>
                </ItemTemplate>


                <EditItemTemplate>
                    <div class="edit-block">
                        <h3>Edit Place</h3>
                        <hr />
                        
                        <div class="input-box">
                            <h5>City: </h5>
                            <asp:TextBox CssClass="input" ID="tbEditCity" runat="server" Text='<%# Bind("PlaceCity") %>' />
                        </div>
                        <div class="input-box">
                            <h5>Adress: </h5>
                            <asp:TextBox CssClass="input" ID="tbEditAdress" runat="server" Text='<%# Bind("PlaceAdress") %>' />
                        </div>
                        <div class="input-box">
                            <h5>Contacts: </h5>
                            <asp:TextBox CssClass="input" ID="tbEditContacts" runat="server" Text='<%# Bind("PlaceContacts") %>' />
                        </div>
                        <div class="input-box-image input-box">
                            <h5>Image: </h5>
                            <asp:Image
                                ID="imgPreview"
                                runat="server"
                                ImageUrl='<%# Eval("PlaceImage") %>' 
                                 CssClass="image"/>
                            <br />
                            <asp:TextBox
                                ID="tbEditImage"
                                runat="server"
                                Text='<%# Bind("PlaceImage") %>'
                                CssClass="input"
                                />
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
