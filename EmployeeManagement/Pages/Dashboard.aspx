<%@ Page Title="Dashboard"
    Language="C#"
    MasterPageFile="~/MasterPages/Site.master"
    AutoEventWireup="true"
    CodeBehind="Dashboard.aspx.cs"
    Inherits="EmployeeManagement.Pages.Dashboard" %>

<asp:Content ID="C1" ContentPlaceHolderID="TitleContent" runat="server">
    Admin Dashboard
</asp:Content>

<asp:Content ID="C2" ContentPlaceHolderID="MainContent" runat="server">
    <div class="container-fluid px-4">
        <h2 class="mt-4">Admin Dashboard</h2>
        <hr />

        <!-- Quick Stats Cards -->
        <div class="row g-3 mb-4">
            <div class="col-md-3 col-sm-6">
                <div class="card bg-success text-white shadow">
                    <div class="card-body">
                        Employees
                        <div class="h4 mt-2"><%= TotalEmployees %></div>
                    </div>
                </div>
            </div>
            <div class="col-md-3 col-sm-6">
                <div class="card bg-primary text-white shadow">
                    <div class="card-body">
                        Departments
                        <div class="h4 mt-2"><%= TotalDepartments %></div>
                    </div>
                </div>
            </div>
            <!-- New Card 1 -->
            <div class="col-md-3 col-sm-6">
                <div class="card bg-warning text-white shadow">
                    <div class="card-body">
                        Projects
                        <div class="h4 mt-2">24</div>
                    </div>
                </div>
            </div>
            <!-- New Card 2 -->
            <div class="col-md-3 col-sm-6">
                <div class="card bg-danger text-white shadow">
                    <div class="card-body">
                        Full Time Employees
                        <div class="h4 mt-2">15</div>
                    </div>
                </div>
            </div>
        </div>

        <!-- Charts Section -->
        <div class="row g-4">
            <!-- Bar Chart -->
            <div class="col-lg-6 col-md-12">
                <div class="card">
                    <div class="card-header">Employees by Department</div>
                    <div class="card-body">
                        <canvas id="barChart" height="200"></canvas>
                    </div>
                </div>
            </div>

            <!-- Pie Chart -->
            <div class="col-lg-6 col-md-12">
                <div class="card">
                    <div class="card-header">Employee Status</div>
                    <div class="card-body">
                        <canvas id="pieChart" height="200"></canvas>
                    </div>
                </div>
            </div>

            <!-- New Chart 1: Line Chart -->
            <div class="col-lg-6 col-md-12">
                <div class="card">
                    <div class="card-header">Monthly Hires</div>
                    <div class="card-body">
                        <canvas id="lineChart" height="200"></canvas>
                    </div>
                </div>
            </div>

            <!-- New Chart 2: Doughnut Chart -->
            <div class="col-lg-6 col-md-12">
                <div class="card">
                    <div class="card-header">Project Status</div>
                    <div class="card-body">
                        <canvas id="doughnutChart" height="200"></canvas>
                    </div>
                </div>
            </div>
        </div>
    </div>

    <!-- Chart.js Script -->
    <script src="https://cdn.jsdelivr.net/npm/chart.js"></script>
    <script>
        // Bar Chart: Employees by Department
        const barCtx = document.getElementById('barChart').getContext('2d');
        new Chart(barCtx, {
            type: 'bar',
            data: {
                labels: ['HR', 'IT', 'Finance', 'Admin'],
                datasets: [{
                    label: 'Employees',
                    data: [12, 19, 8, 14],
                    backgroundColor: 'rgba(54, 162, 235, 0.7)',
                    borderColor: 'rgba(54, 162, 235, 1)',
                    borderWidth: 1
                }]
            },
            options: {
                responsive: true,
                plugins: { legend: { display: false } },
                scales: { y: { beginAtZero: true } }
            }
        });

        // Pie Chart: Employee Status
        const pieCtx = document.getElementById('pieChart').getContext('2d');
        new Chart(pieCtx, {
            type: 'pie',
            data: {
                labels: ['Active', 'On Leave', 'Inactive'],
                datasets: [{
                    data: [70, 20, 10],
                    backgroundColor: [
                        'rgba(40, 167, 69, 0.7)',
                        'rgba(255, 193, 7, 0.7)',
                        'rgba(220, 53, 69, 0.7)'
                    ],
                    borderColor: '#fff',
                    borderWidth: 1
                }]
            },
            options: { responsive: true }
        });

        // Line Chart: Monthly Hires
        const lineCtx = document.getElementById('lineChart').getContext('2d');
        new Chart(lineCtx, {
            type: 'line',
            data: {
                labels: ['Jan', 'Feb', 'Mar', 'Apr', 'May', 'Jun'],
                datasets: [{
                    label: 'Hires',
                    data: [5, 8, 6, 10, 7, 9],
                    fill: false,
                    borderColor: 'rgba(75, 192, 192, 1)',
                    tension: 0.1
                }]
            },
            options: {
                responsive: true,
                plugins: { legend: { display: true } },
                scales: { y: { beginAtZero: true } }
            }
        });

        // Doughnut Chart: Project Status
        const doughnutCtx = document.getElementById('doughnutChart').getContext('2d');
        new Chart(doughnutCtx, {
            type: 'doughnut',
            data: {
                labels: ['Completed', 'In Progress', 'Delayed'],
                datasets: [{
                    data: [40, 35, 25],
                    backgroundColor: [
                        'rgba(40, 167, 69, 0.7)',
                        'rgba(54, 162, 235, 0.7)',
                        'rgba(255, 99, 132, 0.7)'
                    ],
                    borderColor: '#fff',
                    borderWidth: 1
                }]
            },
            options: { responsive: true }
        });
    </script>
</asp:Content>
