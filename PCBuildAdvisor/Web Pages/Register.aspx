<%@ Page Title="Register" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Register.aspx.cs" Inherits="PCBuildAdvisor.Web_Pages.Register" %>

<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">
    <div class="row justify-content-center mt-5">
        <div class="col-md-6">
            <div class="card shadow">
                <div class="card-header bg-success text-white text-center">
                    <h4>Create an Account</h4>
                </div>
                <div class="card-body p-4">
                    <p class="text-muted text-center mb-4">Join us to save your PC builds and get personalized advice.</p>

                    <div class="mb-3">
                        <label for="txtRegEmail" class="form-label">Email Address</label>
                        <asp:TextBox ID="txtRegEmail" runat="server" CssClass="form-control" placeholder="name@example.com" TextMode="Email"></asp:TextBox>
                    </div>

                    <div class="mb-3">
                        <div class="row">
                            <div class="col-md-6">
                                <label for="txtRegPassword" class="form-label">Password</label>
                                <asp:TextBox ID="txtRegPassword" runat="server" CssClass="form-control" TextMode="Password"></asp:TextBox>
                            </div>
                            <div class="col-md-6">
                                <label for="txtConfirmPassword" class="form-label">Confirm Password</label>
                                <asp:TextBox ID="txtConfirmPassword" runat="server" CssClass="form-control" TextMode="Password"></asp:TextBox>
                            </div>
                        </div>
                    </div>

                    <div class="d-grid gap-2 mt-4">
                        <asp:Button ID="btnRegister" runat="server" Text="Create Account" CssClass="btn btn-success" OnClick="btnRegister_Click" />
                    </div>
                    
                    <div class="text-center mt-3">
                        <small>Already have an account? <a href="Login.aspx">Login here</a></small>
                    </div>
                </div>
            </div>
        </div>
    </div>
</asp:Content>