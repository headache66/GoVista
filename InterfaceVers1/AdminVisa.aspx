<%@ Page Title="" Language="C#" MasterPageFile="~/MasterAdmin.Master" AutoEventWireup="true" CodeBehind="AdminVisa.aspx.cs" Inherits="InterfaceVers1.WebForm3" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
            <link rel="stylesheet" href="./css/AdminUsersStyle.css">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainPlaceHolder" runat="server">
    <div class="container">
        <div class="add-block">
            <h3>Add new Visa</h3>
            <hr />
            <div class="input-box">
                <h5>Card number: </h5>
                <asp:TextBox CssClass="input" ID="tbNewCardNum" runat="server" />
            </div>
            <div class="input-box">
                <h5>Visa date: </h5>
                <asp:TextBox  CssClass="input" ID="tbNewDate" runat="server" TextMode="Date" />
            </div>
            <div class="input-box">
                <h5>CustomerId: </h5>
                <asp:TextBox CssClass="input" ID="tbNewCustomerId" runat="server" />
            </div>
            <asp:Button ID="btnAdd" CssClass="button" runat="server" Text="Add Visa" OnClick="btnAdd_Click" />
        </div>
        <div class="show-block">
            <h3>Admin: Visa</h3>
            <hr />
            <asp:ListView ID="lvVisas" runat="server"
                DataKeyNames="VisaId"
                OnItemEditing="lvVisas_ItemEditing"
                OnItemUpdating="lvVisas_ItemUpdating"
                OnItemDeleting="lvVisas_ItemDeleting"
                OnItemCanceling="lvVisas_ItemCanceling">

                <LayoutTemplate>
                    <asp:PlaceHolder runat="server" ID="itemPlaceholder" />
                </LayoutTemplate>

                <ItemTemplate>
                    <div class="content-card">
                        <p>ID: <%# Eval("VisaId") %></p>
                        <p>Card number: <%# Eval("VisaCardNum") %></p>
                        <p>Card date: <%# Eval("VisaCardDate", "{0:dd.MM.yyyy}") %></p>
                        <p>Customer ID: <%# Eval("Customer.CustomerId") %></p>
                        <div class="button-box">
                            <asp:LinkButton runat="server" CssClass="button" CommandName="Edit" Text="Edit" />
                            <asp:LinkButton runat="server" CssClass="button" CommandName="Delete" Text="Delete" />
                        </div>
                    </div>
                </ItemTemplate>


                <EditItemTemplate>
                    <div class="edit-block">
                        <h3>Edit Visa</h3>
                        <hr />
                        <div class="input-box">
                            <h5>Card number: </h5>
                            <asp:TextBox CssClass="input" ID="tbEditCardNum" runat="server" Text='<%# Bind("VisaCardNum") %>' />
                        </div>
                        <div class="input-box">
                            <h5>Card date: </h5>
                            <asp:TextBox
                                 CssClass="input"
                                ID="tbEditDate"
                                runat="server"
                                Text='<%# Bind("VisaCardDate", "{0:yyyy-MM-dd}") %>'
                                TextMode="Date" />
                        </div>
                        <div class="input-box">
                            <h5>CustomerId: </h5>
                            <asp:TextBox CssClass="input" ID="tbEditCustomerId" runat="server" Text='<%# Bind("Customer.CustomerId") %>' />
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
