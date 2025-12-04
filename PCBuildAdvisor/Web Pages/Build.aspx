<%@ Page Title="Start Building" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Build.aspx.cs" Inherits="PCBuildAdvisor.Web_Pages.Build" %>

<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">

    <div class="container py-5">
        
        <div class="text-center mb-5">
            <h1 class="fw-bold text-primary">PC Configuration Advisor</h1>
            <p class="text-muted">Enter your preferences below to generate a custom parts list.</p>
        </div>

        <div class="row justify-content-center">
            <div class="col-lg-10">
                
                <div class="card shadow-lg border-0 mb-5">
                    <div class="card-header bg-white border-0 pt-4 px-5">
                        <h4 class="fw-bold text-dark">Preferences</h4>
                    </div>
                    <div class="card-body p-5">
                        
                        <div class="mb-5">
                            <label class="form-label fw-bold h5">1. Total Budget (USD)</label>
                            <div class="input-group input-group-lg mt-2">
                                <span class="input-group-text bg-light">$</span>
                                <asp:TextBox ID="txtBudget" runat="server" CssClass="form-control" placeholder="e.g. 1500" TextMode="Number"></asp:TextBox>
                            </div>
                            <small class="text-muted">Minimum recommendation: $500</small>
                        </div>

                        <!-- Step 2: Use Case -->
                        <div class="mb-4">
                            <label class="form-label fw-bold h5 mb-3">2. Primary Use Case</label>
                            <div class="row g-3">
                                <div class="col-md-4">
                                    <label class="card radio-card h-100 p-3 text-center border">
                                        <asp:RadioButton ID="rbGaming" runat="server" GroupName="UseCase" Checked="true" />
                                        <div class="card-body">
                                            <h6 class="fw-bold">🎮 Gaming</h6>
                                            <small class="text-muted d-block">Focus on GPU performance.</small>
                                        </div>
                                    </label>
                                </div>
                                <div class="col-md-4">
                                    <label class="card radio-card h-100 p-3 text-center border">
                                        <asp:RadioButton ID="rbCreation" runat="server" GroupName="UseCase" />
                                        <div class="card-body">
                                            <h6 class="fw-bold">🎬 Content Creation</h6>
                                            <small class="text-muted d-block">Balanced CPU/RAM power.</small>
                                        </div>
                                    </label>
                                </div>
                                <div class="col-md-4">
                                    <label class="card radio-card h-100 p-3 text-center border">
                                        <asp:RadioButton ID="rbOffice" runat="server" GroupName="UseCase" />
                                        <div class="card-body">
                                            <h6 class="fw-bold">💼 Office / Home</h6>
                                            <small class="text-muted d-block">Reliability & multitasking.</small>
                                        </div>
                                    </label>
                                </div>
                            </div>
                        </div>

                        <!-- Action Button -->
                        <div class="d-grid mt-5">
                            <asp:Button ID="btnGenerate" runat="server" Text="Generate Build" CssClass="btn btn-primary btn-lg py-3 fw-bold" OnClick="btnGenerate_Click" />
                        </div>
                        <asp:Label ID="lblError" runat="server" CssClass="text-danger mt-3 d-block text-center fw-bold"></asp:Label>
                    </div>
                </div>

                <!-- RESULT PANEL (Visible only after generation) -->
                <asp:Panel ID="pnlResult" runat="server" Visible="false">
                    <div class="card shadow-lg border-0 border-top border-5 border-success">
                        <div class="card-header bg-white pt-4 px-4 d-flex justify-content-between align-items-center">
                            <h3 class="fw-bold text-success mb-0">Your Recommended Build</h3>
                            <span class="badge bg-success fs-5">Total: $<asp:Literal ID="litTotalCost" runat="server"></asp:Literal></span>
                        </div>
                        <div class="card-body p-4">
                            
                            <div class="table-responsive">
                                <table class="table table-hover align-middle">
                                    <thead class="table-light">
                                        <tr>
                                            <th>Component</th>
                                            <th>Selection</th>
                                            <th class="text-end">Price</th>
                                        </tr>
                                    </thead>
                                    <tbody>
                                        <tr>
                                            <td><span class="badge bg-primary">CPU</span></td>
                                            <td><asp:Label ID="lblCPU" runat="server" Text="-" CssClass="fw-bold"></asp:Label></td>
                                            <td class="text-end text-muted">$<asp:Label ID="lblCPUPrice" runat="server" Text="0"></asp:Label></td>
                                        </tr>
                                        <tr>
                                            <td><span class="badge bg-danger">GPU</span></td>
                                            <td><asp:Label ID="lblGPU" runat="server" Text="-" CssClass="fw-bold"></asp:Label></td>
                                            <td class="text-end text-muted">$<asp:Label ID="lblGPUPrice" runat="server" Text="0"></asp:Label></td>
                                        </tr>
                                        <tr>
                                            <td><span class="badge bg-info text-dark">Motherboard</span></td>
                                            <td><asp:Label ID="lblMobo" runat="server" Text="-"></asp:Label></td>
                                            <td class="text-end text-muted">$<asp:Label ID="lblMoboPrice" runat="server" Text="0"></asp:Label></td>
                                        </tr>
                                        <tr>
                                            <td><span class="badge bg-warning text-dark">RAM</span></td>
                                            <td><asp:Label ID="lblRAM" runat="server" Text="-"></asp:Label></td>
                                            <td class="text-end text-muted">$<asp:Label ID="lblRAMPrice" runat="server" Text="0"></asp:Label></td>
                                        </tr>
                                        <tr>
                                            <td><span class="badge bg-secondary">Storage</span></td>
                                            <td><asp:Label ID="lblStorage" runat="server" Text="-"></asp:Label></td>
                                            <td class="text-end text-muted">$<asp:Label ID="lblStoragePrice" runat="server" Text="0"></asp:Label></td>
                                        </tr>
                                        <tr>
                                            <td><span class="badge bg-dark">PSU</span></td>
                                            <td><asp:Label ID="lblPSU" runat="server" Text="-"></asp:Label></td>
                                            <td class="text-end text-muted">$<asp:Label ID="lblPSUPrice" runat="server" Text="0"></asp:Label></td>
                                        </tr>
                                        <tr>
                                            <td><span class="badge bg-dark">Case</span></td>
                                            <td><asp:Label ID="lblCase" runat="server" Text="-"></asp:Label></td>
                                            <td class="text-end text-muted">$<asp:Label ID="lblCasePrice" runat="server" Text="0"></asp:Label></td>
                                        </tr>
                                    </tbody>
                                </table>
                            </div>

                            <div class="mt-4 text-end">
                                <asp:Button ID="btnSaveBuild" runat="server" Text="Save to My Profile" CssClass="btn btn-outline-success btn-lg" OnClick="btnSaveBuild_Click" />
                            </div>
                        </div>
                    </div>
                </asp:Panel>

            </div>
        </div>
    </div>

</asp:Content>