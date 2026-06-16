namespace App.WindowsApp.Forms
{
    partial class DashboardForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            panelSidebar = new Panel();
            labelAppTitle = new Label();
            buttonDashboard = new Button();
            buttonTickets = new Button();
            buttonUsers = new Button();
            buttonAdmins = new Button();
            buttonResponses = new Button();
            buttonCharts = new Button();
            panelContent = new Panel();
            statusStrip = new StatusStrip();
            statusLabelInfo = new ToolStripStatusLabel();
            statusLabelRecord = new ToolStripStatusLabel();
            statusLabelTime = new ToolStripStatusLabel();
            panelSidebar.SuspendLayout();
            statusStrip.SuspendLayout();
            SuspendLayout();
            // 
            // panelSidebar
            // 
            panelSidebar.BackColor = Color.FromArgb(30, 40, 60);
            panelSidebar.Controls.Add(labelAppTitle);
            panelSidebar.Controls.Add(buttonDashboard);
            panelSidebar.Controls.Add(buttonTickets);
            panelSidebar.Controls.Add(buttonUsers);
            panelSidebar.Controls.Add(buttonAdmins);
            panelSidebar.Controls.Add(buttonResponses);
            panelSidebar.Controls.Add(buttonCharts);
            panelSidebar.Dock = DockStyle.Left;
            panelSidebar.Location = new Point(0, 0);
            panelSidebar.Name = "panelSidebar";
            panelSidebar.Size = new Size(185, 702);
            panelSidebar.TabIndex = 0;
            // 
            // labelAppTitle
            // 
            labelAppTitle.BackColor = Color.FromArgb(20, 30, 50);
            labelAppTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            labelAppTitle.ForeColor = Color.White;
            labelAppTitle.Location = new Point(0, 0);
            labelAppTitle.Name = "labelAppTitle";
            labelAppTitle.Size = new Size(185, 65);
            labelAppTitle.TabIndex = 0;
            labelAppTitle.Text = "  Help Desk\r\n  System";
            labelAppTitle.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // buttonDashboard
            // 
            buttonDashboard.BackColor = Color.FromArgb(30, 40, 60);
            buttonDashboard.FlatAppearance.BorderSize = 0;
            buttonDashboard.FlatStyle = FlatStyle.Flat;
            buttonDashboard.Font = new Font("Segoe UI", 10F);
            buttonDashboard.ForeColor = Color.FromArgb(210, 220, 240);
            buttonDashboard.Image = Properties.Resources.icons8_dashboard_32;
            buttonDashboard.Location = new Point(0, 75);
            buttonDashboard.Name = "buttonDashboard";
            buttonDashboard.Padding = new Padding(20, 0, 0, 0);
            buttonDashboard.Size = new Size(185, 44);
            buttonDashboard.TabIndex = 1;
            buttonDashboard.Text = "Dashboard";
            buttonDashboard.TextAlign = ContentAlignment.MiddleLeft;
            buttonDashboard.TextImageRelation = TextImageRelation.ImageBeforeText;
            buttonDashboard.UseVisualStyleBackColor = false;
            buttonDashboard.Click += buttonDashboard_Click;
            // 
            // buttonTickets
            // 
            buttonTickets.BackColor = Color.FromArgb(30, 40, 60);
            buttonTickets.FlatAppearance.BorderSize = 0;
            buttonTickets.FlatStyle = FlatStyle.Flat;
            buttonTickets.Font = new Font("Segoe UI", 10F);
            buttonTickets.ForeColor = Color.FromArgb(210, 220, 240);
            buttonTickets.Image = Properties.Resources.icons8_tickets_32;
            buttonTickets.Location = new Point(0, 125);
            buttonTickets.Name = "buttonTickets";
            buttonTickets.Padding = new Padding(20, 0, 0, 0);
            buttonTickets.Size = new Size(185, 44);
            buttonTickets.TabIndex = 2;
            buttonTickets.Text = "Tickets";
            buttonTickets.TextAlign = ContentAlignment.MiddleLeft;
            buttonTickets.TextImageRelation = TextImageRelation.ImageBeforeText;
            buttonTickets.UseVisualStyleBackColor = false;
            buttonTickets.Click += buttonTickets_Click;
            // 
            // buttonUsers
            // 
            buttonUsers.BackColor = Color.FromArgb(30, 40, 60);
            buttonUsers.FlatAppearance.BorderSize = 0;
            buttonUsers.FlatStyle = FlatStyle.Flat;
            buttonUsers.Font = new Font("Segoe UI", 10F);
            buttonUsers.ForeColor = Color.FromArgb(210, 220, 240);
            buttonUsers.Image = Properties.Resources.icons8_users_32;
            buttonUsers.Location = new Point(0, 175);
            buttonUsers.Name = "buttonUsers";
            buttonUsers.Padding = new Padding(20, 0, 0, 0);
            buttonUsers.Size = new Size(185, 44);
            buttonUsers.TabIndex = 3;
            buttonUsers.Text = "Users";
            buttonUsers.TextAlign = ContentAlignment.MiddleLeft;
            buttonUsers.TextImageRelation = TextImageRelation.ImageBeforeText;
            buttonUsers.UseVisualStyleBackColor = false;
            buttonUsers.Click += buttonUsers_Click;
            // 
            // buttonAdmins
            // 
            buttonAdmins.BackColor = Color.FromArgb(30, 40, 60);
            buttonAdmins.FlatAppearance.BorderSize = 0;
            buttonAdmins.FlatStyle = FlatStyle.Flat;
            buttonAdmins.Font = new Font("Segoe UI", 10F);
            buttonAdmins.ForeColor = Color.FromArgb(210, 220, 240);
            buttonAdmins.Image = Properties.Resources.icons8_admin_32;
            buttonAdmins.Location = new Point(0, 225);
            buttonAdmins.Name = "buttonAdmins";
            buttonAdmins.Padding = new Padding(20, 0, 0, 0);
            buttonAdmins.Size = new Size(185, 44);
            buttonAdmins.TabIndex = 4;
            buttonAdmins.Text = "Admins";
            buttonAdmins.TextAlign = ContentAlignment.MiddleLeft;
            buttonAdmins.TextImageRelation = TextImageRelation.ImageBeforeText;
            buttonAdmins.UseVisualStyleBackColor = false;
            buttonAdmins.Click += buttonAdmins_Click;
            // 
            // buttonResponses
            // 
            buttonResponses.BackColor = Color.FromArgb(30, 40, 60);
            buttonResponses.FlatAppearance.BorderSize = 0;
            buttonResponses.FlatStyle = FlatStyle.Flat;
            buttonResponses.Font = new Font("Segoe UI", 10F);
            buttonResponses.ForeColor = Color.FromArgb(210, 220, 240);
            buttonResponses.Image = Properties.Resources.icons8_response_32;
            buttonResponses.Location = new Point(0, 275);
            buttonResponses.Name = "buttonResponses";
            buttonResponses.Padding = new Padding(20, 0, 0, 0);
            buttonResponses.Size = new Size(185, 44);
            buttonResponses.TabIndex = 5;
            buttonResponses.Text = "Responses";
            buttonResponses.TextAlign = ContentAlignment.MiddleLeft;
            buttonResponses.TextImageRelation = TextImageRelation.ImageBeforeText;
            buttonResponses.UseVisualStyleBackColor = false;
            buttonResponses.Click += buttonResponses_Click;
            // 
            // buttonCharts
            // 
            buttonCharts.BackColor = Color.FromArgb(30, 40, 60);
            buttonCharts.FlatAppearance.BorderSize = 0;
            buttonCharts.FlatStyle = FlatStyle.Flat;
            buttonCharts.Font = new Font("Segoe UI", 10F);
            buttonCharts.ForeColor = Color.FromArgb(210, 220, 240);
            buttonCharts.Image = Properties.Resources.icons8_charts_32;
            buttonCharts.Location = new Point(0, 325);
            buttonCharts.Name = "buttonCharts";
            buttonCharts.Padding = new Padding(20, 0, 0, 0);
            buttonCharts.Size = new Size(185, 44);
            buttonCharts.TabIndex = 6;
            buttonCharts.Text = "Charts";
            buttonCharts.TextAlign = ContentAlignment.MiddleLeft;
            buttonCharts.TextImageRelation = TextImageRelation.ImageBeforeText;
            buttonCharts.UseVisualStyleBackColor = false;
            buttonCharts.Click += buttonCharts_Click;
            // 
            // panelContent
            // 
            panelContent.BackColor = Color.FromArgb(245, 247, 252);
            panelContent.Dock = DockStyle.Fill;
            panelContent.Location = new Point(185, 0);
            panelContent.Name = "panelContent";
            panelContent.Size = new Size(925, 678);
            panelContent.TabIndex = 0;
            // 
            // statusStrip
            // 
            statusStrip.Items.AddRange(new ToolStripItem[] { statusLabelInfo, statusLabelRecord, statusLabelTime });
            statusStrip.Location = new Point(185, 678);
            statusStrip.Name = "statusStrip";
            statusStrip.Size = new Size(925, 24);
            statusStrip.TabIndex = 1;
            // 
            // statusLabelInfo
            // 
            statusLabelInfo.Name = "statusLabelInfo";
            statusLabelInfo.Size = new Size(868, 19);
            statusLabelInfo.Spring = true;
            statusLabelInfo.Text = "Ready";
            // 
            // statusLabelRecord
            // 
            statusLabelRecord.BorderSides = ToolStripStatusLabelBorderSides.Left;
            statusLabelRecord.Name = "statusLabelRecord";
            statusLabelRecord.Size = new Size(4, 19);
            // 
            // statusLabelTime
            // 
            statusLabelTime.BorderSides = ToolStripStatusLabelBorderSides.Left;
            statusLabelTime.Name = "statusLabelTime";
            statusLabelTime.Size = new Size(38, 19);
            statusLabelTime.Text = "18:01";
            // 
            // DashboardForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(1110, 702);
            Controls.Add(panelContent);
            Controls.Add(statusStrip);
            Controls.Add(panelSidebar);
            MinimumSize = new Size(900, 600);
            Name = "DashboardForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Help Desk Ticket System";
            panelSidebar.ResumeLayout(false);
            statusStrip.ResumeLayout(false);
            statusStrip.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        private System.Windows.Forms.Panel panelSidebar;
        private System.Windows.Forms.Panel panelContent;
        private System.Windows.Forms.Button buttonDashboard;
        private System.Windows.Forms.Button buttonTickets;
        private System.Windows.Forms.Button buttonUsers;
        private System.Windows.Forms.Button buttonAdmins;
        private System.Windows.Forms.Button buttonResponses;
        private System.Windows.Forms.Button buttonCharts;
        private System.Windows.Forms.Label labelAppTitle;
        private System.Windows.Forms.StatusStrip statusStrip;
        private System.Windows.Forms.ToolStripStatusLabel statusLabelInfo;
        private System.Windows.Forms.ToolStripStatusLabel statusLabelRecord;
        private System.Windows.Forms.ToolStripStatusLabel statusLabelTime;
    }
}