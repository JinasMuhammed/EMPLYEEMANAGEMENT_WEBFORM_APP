    <%@ Page Title="" Language="C#" MasterPageFile="~/MasterPages/Site.Master" AutoEventWireup="true" CodeBehind="UserDashboard.aspx.cs" Inherits="EmployeeManagement.Pages.UserDashboard" %>
    <asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
  <div class="container my-5" style="max-width: 900px;">
    <div class="card shadow-lg rounded-4 overflow-hidden">
      <div class="row g-0">
        <!-- Sidebar with photo and basic info -->
        <div class="col-md-4 bg-primary text-white d-flex flex-column align-items-center justify-content-center p-4">
          <asp:Image ID="imgProfile" runat="server" CssClass="rounded-circle border border-white" 
                     Style="width: 180px; height: 180px; object-fit: cover;" />
          <h2 id="lblName" runat="server" class="mt-3 fw-bold text-center"></h2>
          <p id="lblRole" runat="server" class="text-white-50 fst-italic"></p>
        </div>

        <!-- Main content -->
        <div class="col-md-8 bg-white p-4">
          <h3 class="mb-4 border-bottom pb-2 fw-bold">Employee Profile</h3>

          <div class="row gy-3">
            <div class="col-6 d-flex align-items-center">
              <i class="bi bi-envelope-fill text-primary fs-4 me-3"></i>
              <div>
                <div class="text-muted small">Email</div>
                <div id="lblEmail" runat="server" class="fw-semibold"></div>
              </div>
            </div>

            <div class="col-6 d-flex align-items-center">
              <i class="bi bi-telephone-fill text-primary fs-4 me-3"></i>
              <div>
                <div class="text-muted small">Phone</div>
                <div id="lblPhone" runat="server" class="fw-semibold"></div>
              </div>
            </div>

            <div class="col-6 d-flex align-items-center">
              <i class="bi bi-geo-alt-fill text-primary fs-4 me-3"></i>
              <div>
                <div class="text-muted small">Location</div>
                <div id="lblLocation" runat="server" class="fw-semibold"></div>
              </div>
            </div>

            <div class="col-6 d-flex align-items-center">
              <i class="bi bi-building text-primary fs-4 me-3"></i>
              <div>
                <div class="text-muted small">Department</div>
                <div id="lblDepartment" runat="server" class="fw-semibold"></div>
              </div>
            </div>

            <div class="col-6 d-flex align-items-center">
              <i class="bi bi-briefcase-fill text-primary fs-4 me-3"></i>
              <div>
                <div class="text-muted small">Position</div>
                <div id="lblPosition" runat="server" class="fw-semibold"></div>
              </div>
            </div>

            <div class="col-6 d-flex align-items-center">
              <i class="bi bi-calendar-check-fill text-primary fs-4 me-3"></i>
              <div>
                <div class="text-muted small">Hire Date</div>
                <div id="lblHireDate" runat="server" class="fw-semibold"></div>
              </div>
            </div>

            <div class="col-6 d-flex align-items-center">
              <i class="bi bi-gender-ambiguous text-primary fs-4 me-3"></i>
              <div>
                <div class="text-muted small">Gender</div>
                <div id="lblGender" runat="server" class="fw-semibold"></div>
              </div>
            </div>

            <div class="col-6 d-flex align-items-center">
              <i class="bi bi-person-lines-fill text-primary fs-4 me-3"></i>
              <div>
                <div class="text-muted small">Employment Type</div>
                <div id="lblEmploymentType" runat="server" class="fw-semibold"></div>
              </div>
            </div>

            <div class="col-6 d-flex align-items-center">
              <i class="bi bi-mortarboard-fill text-primary fs-4 me-3"></i>
              <div>
                <div class="text-muted small">Education Level</div>
                <div id="lblEducationLevel" runat="server" class="fw-semibold"></div>
              </div>
            </div>

            <div class="col-6 d-flex align-items-center">
              <i class="bi bi-bar-chart-fill text-primary fs-4 me-3"></i>
              <div>
                <div class="text-muted small">Performance Score</div>
                <div id="lblPerformanceScore" runat="server" class="fw-semibold"></div>
              </div>
            </div>

            <div class="col-12 d-flex align-items-center">
              <i class="bi bi-geo-alt text-primary fs-4 me-3"></i>
              <div>
                <div class="text-muted small">Address</div>
                <div id="lblAddress" runat="server" class="fw-semibold"></div>
              </div>
            </div>

            <div class="col-12 d-flex align-items-center">
              <i class="bi bi-calendar-x-fill text-primary fs-4 me-3"></i>
              <div>
                <div class="text-muted small">Termination Date</div>
                <div id="lblTerminationDate" runat="server" class="fw-semibold"></div>
              </div>
            </div>
          </div>
        </div>
      </div>
    </div>
  </div>

  <!-- Bootstrap Icons CDN for icons -->

</asp:Content>

