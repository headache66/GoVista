<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="SignUp.aspx.cs" Inherits="InterfaceVers1.SignUp" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <link rel="stylesheet" href="./css/LogInAndSignUpStyle.css">
    <link rel="stylesheet" href="./css/MasterStyle.css">
    <title>Sign Up</title>
</head>
<body>
    <form id="form1" runat="server">
            
            <div class="main-section">
                <div class="container">
                    <div class="sign-up-or-log-in-from">
                        <div class="sign-up-form">
                            <h2>Sign Up</h2>
                            <hr />
                            <div class="form-container">
                                <%--                        <asp:Label CssClass="form-label" ID="ErrorMessage" runat="server" ForeColor="Red" Visible="false"></asp:Label><br />--%>
                                <div class="input-box">
                                    <asp:TextBox CssClass="form-textbox" ID="Nick" runat="server" Placeholder="Nick"></asp:TextBox>
                                    <asp:RequiredFieldValidator ID="rfvNick" CssClass="form-rfv" runat="server" ErrorMessage="  *" ControlToValidate="Nick"></asp:RequiredFieldValidator>
                                </div>
                                <div class="input-box">
                                    <asp:TextBox CssClass="form-textbox" ID="Email" runat="server" Placeholder="Email"></asp:TextBox>
                                    <asp:RequiredFieldValidator ID="rfvEmail" CssClass="form-rfv" runat="server" ErrorMessage="  *" ControlToValidate="Email"></asp:RequiredFieldValidator>
                                </div>
                                <div class="input-box">
                                    <asp:TextBox CssClass="form-textbox" ID="PhoneNum" runat="server" Placeholder="PhoneNum"></asp:TextBox>
                                    <asp:RequiredFieldValidator ID="rfvPhoneNum" CssClass="form-rfv" runat="server" ErrorMessage="  *" ControlToValidate="PhoneNum"></asp:RequiredFieldValidator>
                                </div>
                                <div class="input-box">
                                    <asp:TextBox CssClass="form-textbox" ID="Password" runat="server" Placeholder="Password"></asp:TextBox>
                                    <asp:RequiredFieldValidator ID="rfvPassword" CssClass="form-rfv" runat="server" ErrorMessage="  *" ControlToValidate="Password"></asp:RequiredFieldValidator>
                                </div>

                                <div class="rev-box">
                                    
                                    <asp:RegularExpressionValidator
                                        CssClass="form-rev"
                                        ID="RegularExpressionValidator1"
                                        runat="server"
                                        ControlToValidate="Email"
                                        ErrorMessage="* Email is mot valid"
                                        ValidationExpression="^[^@\s]+@[^@\s]+\.[^@\s]+$">
                                    </asp:RegularExpressionValidator>
                                    <br />
                                    <asp:RegularExpressionValidator
                                        CssClass="form-rev"
                                        ID="revPhoneNum"
                                        runat="server"
                                        ControlToValidate="PhoneNum"
                                        ErrorMessage="* Phone number is not valid"
                                        ValidationExpression="^0\d{9}$">
                                    </asp:RegularExpressionValidator>
                                    <br />
                                    <asp:RegularExpressionValidator
                                        CssClass="form-rev"
                                        ID="revPassword"
                                        runat="server"
                                        ControlToValidate="Password"
                                        ErrorMessage="* Password must contain 6-8 symbols: numbers, small and capital letters"
                                        ValidationExpression="^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)[A-Za-z0-9]{6,8}$">
                                    </asp:RegularExpressionValidator>
                                </div>
                               
                                <div class="button-box">
                                    <asp:Button CssClass="form-button" ID="SignUpButton" runat="server" Text="Sign Up" OnClick="SignUpButton_Click" BackColor="white" /><br />
                                </div>
                            </div>
                        </div>
                        <div class="log-in-suggestion">
                            <div class="form-container">
                                <h2>Log in</h2>                            
                                <hr />
                                <p>If you alredy have an account, you should lod in. Please follow the Log in page.</p>
<%--                                <asp:Button CssClass="form-button" ID="LogInButton" runat="server" Text="Log In" /><br />--%>
                                <a  href="LogInVers2.aspx" class="a-logIn">Log In</a>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
    </form>
</body>
</html>
