<%@ Page Title="" Language="C#" MasterPageFile="~/MasterAdmin.Master" AutoEventWireup="true" CodeBehind="AdminCustomer.aspx.cs" Inherits="InterfaceVers1.WebForm1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
        <%--<link rel="stylesheet" href="./css/AdminUsersStyle.css">--%>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainPlaceHolder" runat="server">
    <div class="container">
        <div class="add-block">
            <h3>Add new Customer</h3>
            <hr />
            <div class="input-box">
                <h5>First name: </h5>
                <asp:TextBox CssClass="input" ID="tbFName" runat="server" />
            </div>
            <div class="input-box">
                <h5>Last name: </h5>
                <asp:TextBox CssClass="input" ID="tbLName" runat="server" />
            </div>
            <div class="input-box">
                <h5>Adress: </h5>
                <asp:TextBox CssClass="input" ID="tbAdress" runat="server" />
            </div>
            <div class="input-box">
                <h5>User Email: </h5>
                <asp:TextBox CssClass="input" ID="tbUserEmail" runat="server" />
            </div>
            <div class="input-box">
                <h5>Passport: </h5>
                <asp:TextBox CssClass="input" ID="tbPassport" runat="server" />
            </div>

            <asp:Button ID="btnAdd" CssClass="button" runat="server" Text="Add Customer" OnClick="btnAdd_Click" />
        </div>
        <div class="show-block">
            <h3>Admin: Customer</h3>
            <hr />
            <asp:ListView ID="lvCustomers" runat="server"
                DataKeyNames="CustomerId"
                OnItemEditing="lvCustomers_ItemEditing"
                OnItemUpdating="lvCustomers_ItemUpdating"
                OnItemDeleting="lvCustomers_ItemDeleting"
                OnItemCanceling="lvCustomers_ItemCanceling">

                <LayoutTemplate>
                    <asp:PlaceHolder runat="server" ID="itemPlaceholder" />
                </LayoutTemplate>

                <ItemTemplate>
                    <div class="content-card">
                        <p>ID: <%# Eval("CustomerId") %></p>
                        <p>First name: <%# Eval("CustomerFName") %></p>
                        <p>Last name: <%# Eval("CustomerLName") %></p>
                        <p>Adress: <%# Eval("CustomerAdress") %> </p>
                        <p>User Email: <%# Eval("User.UserEmail") %></p>
                        <p>Passport: <%# Eval("CustomerPassport") %></p>
                        <div class="button-box">
                            <asp:LinkButton runat="server" CssClass="button" CommandName="Edit" Text="Edit" />
                            <asp:LinkButton runat="server" CssClass="button" CommandName="Delete" Text="Delete" />
                        </div>
                    </div>
                </ItemTemplate>


                <EditItemTemplate>
                    <div class="edit-block">
                        <h3>Edit Customer</h3>
                        <hr />
                        <div class="input-box">
                            <h5>First name: </h5>
                            <asp:TextBox CssClass="input" ID="tbFName" runat="server" Text='<%# Bind("CustomerFName") %>' />
                        </div>
                        <div class="input-box">
                            <h5>Last name: </h5>
                            <asp:TextBox CssClass="input" ID="tbLName" runat="server" Text='<%# Bind("CustomerLName") %>' />
                        </div>
                        <div class="input-box">
                            <h5>Adress: </h5>
                            <asp:TextBox CssClass="input" ID="tbAdress" runat="server" Text='<%# Bind("CustomerAdress") %>' />
                        </div>
                        <div class="input-box">
                            <h5>User Email: </h5>
                            <asp:TextBox CssClass="input" ID="tbUserId" runat="server" Text='<%# Bind("User.UserEmail") %>' />
                        </div>
                        <div class="input-box">
                            <h5>Passport: </h5>
                            <asp:TextBox CssClass="input" ID="tbPassport" runat="server" Text='<%# Bind("CustomerPassport") %>' />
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
