<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="LogInVers2.aspx.cs" Inherits="InterfaceVers1.LogInVers2" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Log In</title>
    <link rel="stylesheet" href="./css/LogInAndSignUpStyle.css">
    <link rel="stylesheet" href="./css/MasterStyle.css">

</head>
<body>
    <form id="form1" runat="server">
        <div class="main-section">
            <div class="container">
                <div class="sign-up-or-log-in-from">
                    <div class="log-in-form">
                        <h2>Log In</h2> <hr />
                        <div class="form-container">
                            <div class="input-box">
                                <asp:TextBox CssClass="form-textbox" ID="Email" runat="server" Placeholder="Email"></asp:TextBox>
                                <asp:RequiredFieldValidator ID="rfvEmail" CssClass="form-rfv" runat="server" ErrorMessage="  *" ControlToValidate="Email"></asp:RequiredFieldValidator>
                            </div>
                            <div class="input-box">
                                <asp:Textbox CssClass="form-textbox" ID="Password" runat="server" Placeholder="Password"></asp:Textbox>
                                <asp:RequiredFieldValidator ID="rfvPassword" CssClass="form-rfv" runat="server" ErrorMessage="  *" ControlToValidate="Password"></asp:RequiredFieldValidator>
                            </div>
                            <div class="button-box">
                                <asp:Button CssClass="form-button" ID="LogInButtonMain" runat="server" Text="Log In" OnClick="LogInButton_Click" />
                            </div>
                            <div class="errorMessage-box">
                                <asp:Label CssClass="errormessage" ID="ErrorMessage" runat="server" Visible="false"></asp:Label>
                            </div>

                        </div>
                    </div>
                    <div class="sign-up-suggestion">
                        <div class="form-container">
                            <h2>Sign Up</h2><hr />
                            <p>If you still don't have an account, you should sign up. Please follow the button and get to Sign Up form.</p>
                            <a href="SignUp.aspx" class="a-signUp">Sign Up</a>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </form>
</body>
</html>
