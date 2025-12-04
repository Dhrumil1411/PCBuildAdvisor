<%@ Page Title="Home" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Default.aspx.cs" Inherits="PCBuildAdvisor.Web_Pages.Default" %>

<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">

    <!-- Hero Section -->
    <div class="hero-section text-white text-center d-flex flex-column justify-content-center align-items-center" 
         style="background: linear-gradient(rgba(0,0,0,0.7), rgba(0,0,0,0.7)), url('https://images.unsplash.com/photo-1593640408182-31c70c8268f5?auto=format&fit=crop&w=1920&q=80'); height: 500px; border-radius: 0 0 20px 20px; background-size: cover; background-position: center;">
        <h1 class="display-3 fw-bold mb-3">Build Your Ultimate PC</h1>
        <p class="lead mb-4" style="max-width: 700px;">Stop guessing. Start building. Get AI-driven part recommendations tailored to your budget and performance needs.</p>
        <div class="d-flex gap-3">
            <a href="Build.aspx" class="btn btn-warning btn-lg px-5 fw-bold shadow-lg">Start Advisor</a>
            <a href="Register.aspx" class="btn btn-outline-light btn-lg px-5 fw-bold">Join Now</a>
        </div>
    </div>

    <!-- Features Section -->
    <div class="container mt-5 mb-5">
        <div class="row text-center g-4">
            <div class="col-md-4">
                <div class="card h-100 border-0 shadow-sm p-4 hover-effect">
                    <div class="card-body">
                        <div class="mb-3 fs-1">💰</div>
                        <h3 class="h4 fw-bold">Smart Budgeting</h3>
                        <p class="text-muted">We intelligently allocate your money to the parts that matter most for your specific use case.</p>
                    </div>
                </div>
            </div>
            <div class="col-md-4">
                <div class="card h-100 border-0 shadow-sm p-4 hover-effect">
                    <div class="card-body">
                        <div class="mb-3 fs-1">✅</div>
                        <h3 class="h4 fw-bold">100% Compatible</h3>
                        <p class="text-muted">No more incompatible sockets or bottlenecking. Our system verifies every connection.</p>
                    </div>
                </div>
            </div>
            <div class="col-md-4">
                <div class="card h-100 border-0 shadow-sm p-4 hover-effect">
                    <div class="card-body">
                        <div class="mb-3 fs-1">⚡</div>
                        <h3 class="h4 fw-bold">Max Performance</h3>
                        <p class="text-muted">Whether it's gaming, editing, or office work, get the maximum performance per dollar.</p>
                    </div>
                </div>
            </div>
        </div>
    </div>

    <style>
        .hover-effect { transition: transform 0.3s; }
        .hover-effect:hover { transform: translateY(-10px); }
    </style>

</asp:Content>