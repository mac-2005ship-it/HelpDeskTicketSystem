namespace App.WindowsApp.Forms
{
    partial class UserForm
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
            this.labelName = new System.Windows.Forms.Label();
            this.textBoxName = new System.Windows.Forms.TextBox();
            this.labelEmail = new System.Windows.Forms.Label();
            this.textBoxEmail = new System.Windows.Forms.TextBox();
            this.labelPhone = new System.Windows.Forms.Label();
            this.textBoxPhone = new System.Windows.Forms.TextBox();
            this.buttonSave = new System.Windows.Forms.Button();

            this.SuspendLayout();

            int labelX = 20;
            int inputX = 110;
            int labelW = 80;
            int inputW = 280;
            int rowH = 28;
            int gap = 42;
            int startY = 20;

            // ID
            AddRow(labelId, "User ID:", textBoxId, startY, labelX, inputX, labelW, inputW, rowH);
            textBoxId.ReadOnly = true;
            textBoxId.BackColor = System.Drawing.Color.FromArgb(240, 240, 240);

            // Name
            AddRow(labelName, "Name:", textBoxName, startY + gap, labelX, inputX, labelW, inputW, rowH);

            // Email
            AddRow(labelEmail, "Email:", textBoxEmail, startY + gap * 2, labelX, inputX, labelW, inputW, rowH);

            // Phone
            AddRow(labelPhone, "Phone:", textBoxPhone, startY + gap * 3, labelX, inputX, labelW, inputW, rowH);

            // Save Button
            this.buttonSave.Location = new System.Drawing.Point(inputX, startY + gap * 4 + 10);
            this.buttonSave.Size = new System.Drawing.Size(100, 34);
            this.buttonSave.Text = "Save";
            this.buttonSave.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.buttonSave.BackColor = System.Drawing.Color.FromArgb(0, 120, 212);
            this.buttonSave.ForeColor = System.Drawing.Color.White;
            this.buttonSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonSave.FlatAppearance.BorderSize = 0;
            this.buttonSave.Click += new System.EventHandler(this.buttonSave_Click);

            this.Controls.AddRange(new System.Windows.Forms.Control[]
            {
                labelId, textBoxId,
                labelName, textBoxName,
                labelEmail, textBoxEmail,
                labelPhone, textBoxPhone,
                buttonSave
            });

            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(420, 260);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "UserForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "User";
            this.Font = new System.Drawing.Font("Segoe UI", 9F);

            this.ResumeLayout(false);
        }

        // ✅ FIXED helper method (safe for WinForms)
        private void AddRow(
            System.Windows.Forms.Label lbl,
            string text,
            System.Windows.Forms.Control ctrl,
            int y,
            int labelX,
            int inputX,
            int labelW,
            int inputW,
            int rowH)
        {
            lbl.Text = text;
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
        private System.Windows.Forms.Label labelName;
        private System.Windows.Forms.TextBox textBoxName;
        private System.Windows.Forms.Label labelEmail;
        private System.Windows.Forms.TextBox textBoxEmail;
        private System.Windows.Forms.Label labelPhone;
        private System.Windows.Forms.TextBox textBoxPhone;
        private System.Windows.Forms.Button buttonSave;
    }
}