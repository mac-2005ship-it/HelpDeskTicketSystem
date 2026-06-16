namespace App.WindowsApp.Forms
{
    partial class ResponseForm
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Label labelId;
        private System.Windows.Forms.TextBox textBoxId;
        private System.Windows.Forms.Label labelTicket;
        private System.Windows.Forms.ComboBox comboBoxTicket;
        private System.Windows.Forms.Label labelAdmin;
        private System.Windows.Forms.ComboBox comboBoxAdmin;
        private System.Windows.Forms.Label labelMessage;
        private System.Windows.Forms.TextBox textBoxMessage;
        private System.Windows.Forms.Label labelResponseDate;
        private System.Windows.Forms.Label labelResponseDateValue;
        private System.Windows.Forms.Button buttonSave;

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
            this.labelTicket = new System.Windows.Forms.Label();
            this.comboBoxTicket = new System.Windows.Forms.ComboBox();
            this.labelAdmin = new System.Windows.Forms.Label();
            this.comboBoxAdmin = new System.Windows.Forms.ComboBox();
            this.labelMessage = new System.Windows.Forms.Label();
            this.textBoxMessage = new System.Windows.Forms.TextBox();
            this.labelResponseDate = new System.Windows.Forms.Label();
            this.labelResponseDateValue = new System.Windows.Forms.Label();
            this.buttonSave = new System.Windows.Forms.Button();

            this.SuspendLayout();

            // labelId
            this.labelId.AutoSize = true;
            this.labelId.Location = new System.Drawing.Point(20, 25);
            this.labelId.Name = "labelId";
            this.labelId.Size = new System.Drawing.Size(75, 15);
            this.labelId.Text = "Response ID:";

            // textBoxId
            this.textBoxId.Location = new System.Drawing.Point(130, 20);
            this.textBoxId.Name = "textBoxId";
            this.textBoxId.ReadOnly = true;
            this.textBoxId.Size = new System.Drawing.Size(320, 23);

            // labelTicket
            this.labelTicket.AutoSize = true;
            this.labelTicket.Location = new System.Drawing.Point(20, 67);
            this.labelTicket.Name = "labelTicket";
            this.labelTicket.Size = new System.Drawing.Size(41, 15);
            this.labelTicket.Text = "Ticket:";

            // comboBoxTicket
            this.comboBoxTicket.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBoxTicket.Location = new System.Drawing.Point(130, 62);
            this.comboBoxTicket.Name = "comboBoxTicket";
            this.comboBoxTicket.Size = new System.Drawing.Size(320, 23);

            // labelAdmin
            this.labelAdmin.AutoSize = true;
            this.labelAdmin.Location = new System.Drawing.Point(20, 109);
            this.labelAdmin.Name = "labelAdmin";
            this.labelAdmin.Size = new System.Drawing.Size(49, 15);
            this.labelAdmin.Text = "Admin:";

            // comboBoxAdmin
            this.comboBoxAdmin.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBoxAdmin.Location = new System.Drawing.Point(130, 104);
            this.comboBoxAdmin.Name = "comboBoxAdmin";
            this.comboBoxAdmin.Size = new System.Drawing.Size(320, 23);

            // labelMessage
            this.labelMessage.AutoSize = true;
            this.labelMessage.Location = new System.Drawing.Point(20, 151);
            this.labelMessage.Name = "labelMessage";
            this.labelMessage.Size = new System.Drawing.Size(59, 15);
            this.labelMessage.Text = "Message:";

            // textBoxMessage
            this.textBoxMessage.Location = new System.Drawing.Point(130, 146);
            this.textBoxMessage.Multiline = true;
            this.textBoxMessage.Name = "textBoxMessage";
            this.textBoxMessage.Size = new System.Drawing.Size(320, 80);

            // labelResponseDate
            this.labelResponseDate.AutoSize = true;
            this.labelResponseDate.Location = new System.Drawing.Point(20, 245);
            this.labelResponseDate.Name = "labelResponseDate";
            this.labelResponseDate.Size = new System.Drawing.Size(34, 15);
            this.labelResponseDate.Text = "Date:";

            // labelResponseDateValue
            this.labelResponseDateValue.AutoSize = true;
            this.labelResponseDateValue.Location = new System.Drawing.Point(130, 245);
            this.labelResponseDateValue.Name = "labelResponseDateValue";
            this.labelResponseDateValue.Size = new System.Drawing.Size(12, 15);
            this.labelResponseDateValue.Text = "-";

            // buttonSave
            this.buttonSave.Location = new System.Drawing.Point(130, 290);
            this.buttonSave.Name = "buttonSave";
            this.buttonSave.Size = new System.Drawing.Size(100, 35);
            this.buttonSave.Text = "Save";
            this.buttonSave.UseVisualStyleBackColor = true;
            this.buttonSave.Click += new System.EventHandler(this.buttonSave_Click);

            // ResponseForm
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(490, 400);
            this.Controls.Add(this.buttonSave);
            this.Controls.Add(this.labelResponseDateValue);
            this.Controls.Add(this.labelResponseDate);
            this.Controls.Add(this.textBoxMessage);
            this.Controls.Add(this.labelMessage);
            this.Controls.Add(this.comboBoxAdmin);
            this.Controls.Add(this.labelAdmin);
            this.Controls.Add(this.comboBoxTicket);
            this.Controls.Add(this.labelTicket);
            this.Controls.Add(this.textBoxId);
            this.Controls.Add(this.labelId);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "ResponseForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Response";

            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}