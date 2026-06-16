namespace App.WindowsApp.Views
{
    partial class DashboardView
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.labelTitle = new System.Windows.Forms.Label();
            this.panelCards = new System.Windows.Forms.Panel();
            this.panelStatusChart = new System.Windows.Forms.Panel();
            this.panelPriorityChart = new System.Windows.Forms.Panel();
            this.buttonRefresh = new System.Windows.Forms.Button();

            // Stat card labels
            this.labelTotalTickets = new System.Windows.Forms.Label();
            this.labelOpenTickets = new System.Windows.Forms.Label();
            this.labelInProgressTickets = new System.Windows.Forms.Label();
            this.labelClosedTickets = new System.Windows.Forms.Label();
            this.labelHighPriority = new System.Windows.Forms.Label();
            this.labelUsersCount = new System.Windows.Forms.Label();
            this.labelAdminsCount = new System.Windows.Forms.Label();
            this.labelResponsesCount = new System.Windows.Forms.Label();

            this.panelCards.SuspendLayout();
            this.SuspendLayout();

            // Title
            this.labelTitle.Text = "Dashboard Overview";
            this.labelTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.labelTitle.ForeColor = System.Drawing.Color.FromArgb(30, 40, 60);
            this.labelTitle.Location = new System.Drawing.Point(20, 16);
            this.labelTitle.Size = new System.Drawing.Size(400, 36);
            this.labelTitle.AutoSize = false;

            // Refresh button
            this.buttonRefresh.Text = "\u21bb  Refresh";
            this.buttonRefresh.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.buttonRefresh.Location = new System.Drawing.Point(820, 16);
            this.buttonRefresh.Size = new System.Drawing.Size(100, 32);
            this.buttonRefresh.BackColor = System.Drawing.Color.FromArgb(0, 120, 212);
            this.buttonRefresh.ForeColor = System.Drawing.Color.White;
            this.buttonRefresh.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonRefresh.FlatAppearance.BorderSize = 0;
            this.buttonRefresh.Click += new System.EventHandler(this.buttonRefresh_Click);

            // panelCards
            this.panelCards.Location = new System.Drawing.Point(20, 60);
            this.panelCards.Size = new System.Drawing.Size(930, 180);
            this.panelCards.BackColor = System.Drawing.Color.Transparent;

            // Charts
            this.panelStatusChart.Location = new System.Drawing.Point(20, 260);
            this.panelStatusChart.Size = new System.Drawing.Size(440, 180);
            this.panelStatusChart.BackColor = System.Drawing.Color.White;
            this.panelStatusChart.Paint += new System.Windows.Forms.PaintEventHandler(this.panelStatusChart_Paint);

            this.panelPriorityChart.Location = new System.Drawing.Point(480, 260);
            this.panelPriorityChart.Size = new System.Drawing.Size(470, 180);
            this.panelPriorityChart.BackColor = System.Drawing.Color.White;
            this.panelPriorityChart.Paint += new System.Windows.Forms.PaintEventHandler(this.panelPriorityChart_Paint);

            // UserControl
            this.Controls.Add(this.labelTitle);
            this.Controls.Add(this.buttonRefresh);
            this.Controls.Add(this.panelCards);
            this.Controls.Add(this.panelStatusChart);
            this.Controls.Add(this.panelPriorityChart);

            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(245, 247, 252);
            this.Name = "DashboardView";
            this.Size = new System.Drawing.Size(980, 680);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);

            this.panelCards.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        /// <summary>
        /// Builds a stat card panel and adds it to panelCards.
        /// Must be called AFTER InitializeComponent() — e.g. from the constructor or LoadCards().
        /// </summary>
        private void AddStatCard(
            System.Windows.Forms.Label valueLabel,
            string caption,
            string value,
            int x,
            System.Drawing.Color accent)
        {
            var card = new System.Windows.Forms.Panel();
            card.Location = new System.Drawing.Point(x, 0);
            card.Size = new System.Drawing.Size(108, 80);
            card.BackColor = System.Drawing.Color.White;
            card.Paint += (s, e) =>
            {
                using (var pen = new System.Drawing.Pen(accent, 3))
                {
                    e.Graphics.DrawLine(pen, 0, card.Height - 3, card.Width, card.Height - 3);
                }
            };

            var lblCaption = new System.Windows.Forms.Label();
            lblCaption.Text = caption;
            lblCaption.Font = new System.Drawing.Font("Segoe UI", 8F);
            lblCaption.ForeColor = System.Drawing.Color.Gray;
            lblCaption.Location = new System.Drawing.Point(8, 10);
            lblCaption.Size = new System.Drawing.Size(92, 16);

            valueLabel.Text = value;
            valueLabel.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            valueLabel.ForeColor = accent;
            valueLabel.Location = new System.Drawing.Point(8, 28);
            valueLabel.Size = new System.Drawing.Size(92, 36);

            card.Controls.Add(lblCaption);
            card.Controls.Add(valueLabel);
            this.panelCards.Controls.Add(card);
        }

        /// <summary>
        /// Call this from the DashboardView constructor, after InitializeComponent().
        /// </summary>
        private void LoadCards()
        {
            AddStatCard(labelTotalTickets, "Total Tickets", "0", 0, System.Drawing.Color.FromArgb(0, 120, 212));
            AddStatCard(labelOpenTickets, "Open", "0", 118, System.Drawing.Color.CornflowerBlue);
            AddStatCard(labelInProgressTickets, "In Progress", "0", 236, System.Drawing.Color.Goldenrod);
            AddStatCard(labelClosedTickets, "Closed", "0", 354, System.Drawing.Color.SlateGray);
            AddStatCard(labelHighPriority, "High Priority", "0", 472, System.Drawing.Color.Firebrick);
            AddStatCard(labelUsersCount, "Users", "0", 590, System.Drawing.Color.MediumSeaGreen);
            AddStatCard(labelAdminsCount, "Admins", "0", 708, System.Drawing.Color.MediumPurple);
            AddStatCard(labelResponsesCount, "Responses", "0", 826, System.Drawing.Color.SteelBlue);
        }

        private System.Windows.Forms.Label labelTitle;
        private System.Windows.Forms.Panel panelCards;
        private System.Windows.Forms.Panel panelStatusChart;
        private System.Windows.Forms.Panel panelPriorityChart;
        private System.Windows.Forms.Button buttonRefresh;
        private System.Windows.Forms.Label labelTotalTickets;
        private System.Windows.Forms.Label labelOpenTickets;
        private System.Windows.Forms.Label labelInProgressTickets;
        private System.Windows.Forms.Label labelClosedTickets;
        private System.Windows.Forms.Label labelHighPriority;
        private System.Windows.Forms.Label labelUsersCount;
        private System.Windows.Forms.Label labelAdminsCount;
        private System.Windows.Forms.Label labelResponsesCount;
    }
}