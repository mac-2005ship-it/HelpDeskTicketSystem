namespace App.WindowsApp.Forms
{
    partial class TicketForm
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
            this.labelId = new System.Windows.Forms.Label();
            this.textBoxId = new System.Windows.Forms.TextBox();
            this.labelSubject = new System.Windows.Forms.Label();
            this.textBoxSubject = new System.Windows.Forms.TextBox();
            this.labelDescription = new System.Windows.Forms.Label();
            this.textBoxDescription = new System.Windows.Forms.TextBox();
            this.labelUser = new System.Windows.Forms.Label();
            this.comboBoxUser = new System.Windows.Forms.ComboBox();
            this.labelStatus = new System.Windows.Forms.Label();
            this.comboBoxStatus = new System.Windows.Forms.ComboBox();
            this.labelPriority = new System.Windows.Forms.Label();
            this.comboBoxPriority = new System.Windows.Forms.ComboBox();
            this.buttonSave = new System.Windows.Forms.Button();

            this.SuspendLayout();

            int labelX = 20;
            int inputX = 140;
            int labelW = 110;
            int inputW = 320;
            int rowH = 30;
            int startY = 20;
            int gap = 40;

            // Ticket ID
            AddRow(labelId, "Ticket ID:", textBoxId, startY, labelX, inputX, labelW, inputW, rowH);
            textBoxId.ReadOnly = true;
            textBoxId.BackColor = System.Drawing.Color.FromArgb(240, 240, 240);

            // User
            AddRow(labelUser, "User:", comboBoxUser, startY + gap, labelX, inputX, labelW, inputW, rowH);
            comboBoxUser.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;

            // Subject
            AddRow(labelSubject, "Subject:", textBoxSubject, startY + gap * 2, labelX, inputX, labelW, inputW, rowH);

            // Description
            AddRow(labelDescription, "Description:", textBoxDescription, startY + gap * 3, labelX, inputX, labelW, inputW, rowH);
            textBoxDescription.Multiline = true;
            textBoxDescription.Size = new System.Drawing.Size(inputW, 80);

            // Status
            AddRow(labelStatus, "Status:", comboBoxStatus, startY + gap * 3 + 90, labelX, inputX, labelW, inputW, rowH);
            comboBoxStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;

            // Priority
            AddRow(labelPriority, "Priority:", comboBoxPriority, startY + gap * 4 + 90, labelX, inputX, labelW, inputW, rowH);
            comboBoxPriority.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;

            // Save Button
            this.buttonSave.Location = new System.Drawing.Point(inputX, startY + gap * 5 + 100);
            this.buttonSave.Size = new System.Drawing.Size(100, 34);
            this.buttonSave.Text = "Save";
            this.buttonSave.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.buttonSave.BackColor = System.Drawing.Color.FromArgb(0, 120, 212);
            this.buttonSave.ForeColor = System.Drawing.Color.White;
            this.buttonSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonSave.FlatAppearance.BorderSize = 0;
            this.buttonSave.Click += new System.EventHandler(this.buttonSave_Click);

            // Add Controls
            this.Controls.AddRange(new System.Windows.Forms.Control[]
            {
                labelId, textBoxId,
                labelUser, comboBoxUser,
                labelSubject, textBoxSubject,
                labelDescription, textBoxDescription,
                labelStatus, comboBoxStatus,
                labelPriority, comboBoxPriority,
                buttonSave
            });

            // Form settings
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(490, 420);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "TicketForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Ticket";
            this.Font = new System.Drawing.Font("Segoe UI", 9F);

            this.ResumeLayout(false);
        }

        // ✅ FIXED helper method (MUST be outside InitializeComponent)
        private void AddRow(
            System.Windows.Forms.Label lbl,
            string lblText,
            System.Windows.Forms.Control ctrl,
            int y,
            int labelX,
            int inputX,
            int labelW,
            int inputW,
            int rowH)
        {
            lbl.Text = lblText;
            lbl.Location = new System.Drawing.Point(labelX, y + 4);
            lbl.Size = new System.Drawing.Size(labelW, rowH);
            lbl.Font = new System.Drawing.Font("Segoe UI", 9.5F);

            ctrl.Location = new System.Drawing.Point(inputX, y);
            ctrl.Size = new System.Drawing.Size(inputW, rowH);
            ctrl.Font = new System.Drawing.Font("Segoe UI", 9.5F);
        }

        // Controls
        private System.Windows.Forms.Label labelId;
        private System.Windows.Forms.TextBox textBoxId;
        private System.Windows.Forms.Label labelSubject;
        private System.Windows.Forms.TextBox textBoxSubject;
        private System.Windows.Forms.Label labelDescription;
        private System.Windows.Forms.TextBox textBoxDescription;
        private System.Windows.Forms.Label labelUser;
        private System.Windows.Forms.ComboBox comboBoxUser;
        private System.Windows.Forms.Label labelStatus;
        private System.Windows.Forms.ComboBox comboBoxStatus;
        private System.Windows.Forms.Label labelPriority;
        private System.Windows.Forms.ComboBox comboBoxPriority;
        private System.Windows.Forms.Button buttonSave;
    }
}