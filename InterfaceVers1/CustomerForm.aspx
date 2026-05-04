<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="CustomerForm.aspx.cs" Inherits="InterfaceVers1.CustomerForm" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <link rel="stylesheet" href="./css/LogInAndSignUpStyle.css">
    <link rel="stylesheet" href="./css/MasterStyle.css">
    <title>Customer Information</title>
</head>
<body>
    <form id="form1" runat="server">
            
            <div class="main-section">
                <div class="container">
                        <div class="customer-info-form">
                            <h2>Fill In Customer Information</h2>
                            <hr />
                            <div class="form-container">
                                <div class="input-box">
                                    <asp:TextBox CssClass="form-textbox" ID="FName" runat="server" Placeholder="First Name"></asp:TextBox>
                                    <asp:RequiredFieldValidator ID="rfvFName" CssClass="form-rfv" runat="server" ErrorMessage="  *" ControlToValidate="FName"></asp:RequiredFieldValidator>
                                </div>
                                <div class="input-box">
                                    <asp:TextBox CssClass="form-textbox" ID="LName" runat="server" Placeholder="Last Name"></asp:TextBox>
                                    <asp:RequiredFieldValidator ID="rfvLName" CssClass="form-rfv" runat="server" ErrorMessage="  *" ControlToValidate="LName"></asp:RequiredFieldValidator>
                                </div>
                                <div class="input-box">
                                    <asp:TextBox CssClass="form-textbox" ID="Adress" runat="server" Placeholder="Address"></asp:TextBox>
                                    <asp:RequiredFieldValidator ID="rfvAdress" CssClass="form-rfv" runat="server" ErrorMessage="  *" ControlToValidate="Adress"></asp:RequiredFieldValidator>
                                </div>
                                <div class="input-box">
                                    <asp:TextBox CssClass="form-textbox" ID="Passport" runat="server" Placeholder="Passport"></asp:TextBox>
                                    <asp:RequiredFieldValidator ID="rfvPassport" CssClass="form-rfv" runat="server" ErrorMessage="  *" ControlToValidate="Passport"></asp:RequiredFieldValidator>
                                </div>
                                <div class="rev-box">
                                    <asp:RegularExpressionValidator
                                        CssClass="form-rev"
                                        ID="revFName"
                                        runat="server"
                                        ControlToValidate="FName"
                                        ErrorMessage="* First Name is not valid"
                                        ValidationExpression="^[A-Za-zА-Яа-яЁё\u0590-\u05FF]{1,20}$">
                                    </asp:RegularExpressionValidator>
                                    <br />
                                    <asp:RegularExpressionValidator
                                        CssClass="form-rev"
                                        ID="revLName"
                                        runat="server"
                                        ControlToValidate="LName"
                                        ErrorMessage="* Last Name is not valid"
                                        ValidationExpression="^[A-Za-zА-Яа-яЁё\u0590-\u05FF]{1,20}$">
                                    </asp:RegularExpressionValidator>
                                    <br />
                                    <asp:RegularExpressionValidator
                                        CssClass="form-rev"
                                        ID="revPassport"
                                        runat="server"
                                        ControlToValidate="Passport"
                                        ErrorMessage="* Passport is not valid"
                                        ValidationExpression="^\d{9}$"> 
                                    </asp:RegularExpressionValidator>
                                </div>
                                <asp:Label ID="ErrorMessage" runat="server"></asp:Label>
                                <div class="button-box">
                                    <asp:Button CssClass="form-button" ID="SaveDetailsButton" runat="server" Text="Save Customer Details" OnClick="SaveDetailsButton_Click" BackColor="white" /><br />
                                </div>
                            </div>
                        </div>
                    </div>
            </div>
    </form>
</body>
</html>
