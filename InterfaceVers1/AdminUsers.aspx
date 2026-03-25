<%@ Page Language="C#" AutoEventWireup="true" MasterPageFile="~/MasterAdmin.Master" CodeBehind="AdminUsers.aspx.cs" Inherits="InterfaceVers1.AdminUsers" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <link rel="stylesheet" href="./css/AdminUsersStyle.css">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainPlaceHolder" runat="server">
    <%--  --%>
    <div class="container">
    <div class="add-block">
        <h3>Add new user</h3>
        <hr />
        <div class="input-box">
            <h5>NickName: </h5><asp:TextBox CssClass="input" ID="tbNewNick" runat="server" /> 
        </div>
        <div class="input-box">
            <h5>Password: </h5> <asp:TextBox CssClass="input" ID="tbNewPassword" runat="server" />
        </div>
        <div class="input-box">
            <h5>Email: </h5> <asp:TextBox CssClass="input" ID="tbNewEmail" runat="server" />
        </div>
        <div class="input-box">
            <h5>Phone number: </h5> <asp:TextBox CssClass="input" ID="tbNewPhone" runat="server" /> 
        </div>
         <div class="input-box">
            <h5>Permission: </h5> <asp:TextBox CssClass="input" ID="tbNewPermission" runat="server" />
        </div>

        <asp:Button ID="btnAdd" CssClass="button" runat="server" Text="Add User" OnClick="btnAdd_Click" />
    </div>
    <div class="show-block">
        <h3>Admin: User</h3>
        <hr />
        <asp:ListView ID="lvUsers" runat="server"
            DataKeyNames="UserId"
            OnItemEditing="lvUsers_ItemEditing"
            OnItemUpdating="lvUsers_ItemUpdating"
            OnItemDeleting="lvUsers_ItemDeleting"
            OnItemCanceling="lvUsers_ItemCanceling">

            <LayoutTemplate>
                <asp:PlaceHolder runat="server" ID="itemPlaceholder" />
            </LayoutTemplate>
            
            <ItemTemplate>
                <div class="content-card">
                    <%--<p>ID: <%# Eval("UserId") %></p>--%>
                    <p>Nick: <%# Eval("UserNick") %></p>
                    <p>Password: <%# Eval("UserPassword") %></p>
                    <p>Email: <%# Eval("UserEmail") %></p>
                    <p>Phone: <%# Eval("UserPhoneNum") %> </p> 
                    <p>Permission: <%# Eval("UserPermission") %></p>
                    <div class="button-box">
                        <asp:LinkButton runat="server" CssClass="button" CommandName="Edit" Text="Edit" />
                        <asp:LinkButton runat="server" CssClass="button" CommandName="Delete" Text="Delete" />
                    </div>
                </div>
            </ItemTemplate>
            
            
            <EditItemTemplate>
                <div class="edit-block">
                    <h3>Edit user</h3>
                    <hr />
                    <div class="input-box">
                        <h5>NickName: </h5>
                        <asp:TextBox CssClass="input" ID="tbEditNick" runat="server" Text='<%# Bind("UserNick") %>' />
                    </div>
                    <div class="input-box">
                        <h5>Password: </h5>
                        <asp:TextBox CssClass="input" ID="tbEditPassword" runat="server" Text='<%# Bind("UserPassword") %>' />
                    </div>
                    <div class="input-box">
                        <h5>Email: </h5>
                        <asp:TextBox CssClass="input" ID="tbEditEmail" runat="server" Text='<%# Bind("UserEmail") %>' />
                    </div>
                    <div class="input-box">
                        <h5>Phone number: </h5>
                        <asp:TextBox CssClass="input" ID="tbEditPhone" runat="server" Text='<%# Bind("UserPhoneNum") %>' />
                    </div>
                    <div class="input-box">
                        <h5>Permission: </h5>
                        <asp:TextBox CssClass="input" ID="tbEditPermission" runat="server" Text='<%# Bind("UserPermission") %>' />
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
