using App.WindowsApp.Views;
using System;
using System.Windows.Forms;

namespace App.WindowsApp.Forms
{
    public partial class DashboardForm : Form
    {
        private Button? _activeButton;

        public DashboardForm()
        {
            InitializeComponent();
            // Update status time every minute
            var timer = new System.Windows.Forms.Timer { Interval = 60000 };
            timer.Tick += (s, e) => statusLabelTime.Text = DateTime.Now.ToString("HH:mm");
            timer.Start();

            ShowView(new DashboardView(), buttonDashboard, "Dashboard");
        }

        private void ShowView(UserControl view, Button sender, string section)
        {
            this.panelContent.Controls.Clear();
            view.Dock = DockStyle.Fill;
            this.panelContent.Controls.Add(view);

            // Highlight active button
            if (_activeButton != null)
                _activeButton.BackColor = System.Drawing.Color.FromArgb(30, 40, 60);
            _activeButton = sender;
            sender.BackColor = System.Drawing.Color.FromArgb(0, 90, 160);

            statusLabelInfo.Text = $"Section: {section}";
            statusLabelTime.Text = DateTime.Now.ToString("HH:mm");
        }

        /// <summary>Called by child views to update the record-count label in the status bar.</summary>
        public void SetStatusRecord(string text) => statusLabelRecord.Text = text;

        /// <summary>Called by child views to update the info label in the status bar.</summary>
        public void SetStatusInfo(string text) => statusLabelInfo.Text = text;

        private void buttonDashboard_Click(object sender, EventArgs e) =>
            ShowView(new DashboardView(), buttonDashboard, "Dashboard");

        private void buttonTickets_Click(object sender, EventArgs e) =>
            ShowView(new TicketView(), buttonTickets, "Tickets");

        private void buttonUsers_Click(object sender, EventArgs e) =>
            ShowView(new UserView(), buttonUsers, "Users");

        private void buttonAdmins_Click(object sender, EventArgs e) =>
            ShowView(new AdminView(), buttonAdmins, "Admins");

        private void buttonResponses_Click(object sender, EventArgs e) =>
            ShowView(new ResponseView(), buttonResponses, "Responses");

        private void buttonCharts_Click(object sender, EventArgs e) =>
            ShowView(new LiveChartView(), buttonCharts, "Charts");
    }
}
