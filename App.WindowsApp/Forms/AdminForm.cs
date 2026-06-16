using App.Core.Interfaces;
using App.Core.Models;
using System;
using System.Windows.Forms;

namespace App.WindowsApp.Forms
{
    public partial class AdminForm : Form
    {
        private readonly AdminFormModeEnum _mode;
        private readonly Admin? _admin;
        private readonly IAdminService _service;

        public AdminForm(AdminFormModeEnum mode, Admin? admin, IAdminService service)
        {
            _mode = mode;
            _admin = admin;
            _service = service;
            InitializeComponent();
            ConfigureMode();
            if (admin != null) PopulateFields(admin);
        }

        private void ConfigureMode()
        {
            bool isView = _mode == AdminFormModeEnum.View;
            textBoxName.ReadOnly = isView;
            textBoxEmail.ReadOnly = isView;
            buttonSave.Visible = !isView;

            this.Text = _mode switch
            {
                AdminFormModeEnum.Add => "Add Admin",
                AdminFormModeEnum.Edit => "Edit Admin",
                _ => "View Admin"
            };
        }

        private void PopulateFields(Admin admin)
        {
            textBoxId.Text = admin.Id;
            textBoxName.Text = admin.Name;
            textBoxEmail.Text = admin.Email;
        }

        private void buttonSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBoxName.Text))
            {
                MessageBox.Show("Name is required.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (_mode == AdminFormModeEnum.Add)
            {
                Admin admin = new Admin
                {
                    Name = textBoxName.Text.Trim(),
                    Email = textBoxEmail.Text.Trim()
                };
                _service.AddAdmin(admin);
            }
            else
            {
                _admin!.Name = textBoxName.Text.Trim();
                _admin.Email = textBoxEmail.Text.Trim();
                _service.UpdateAdmin(_admin);
            }

            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}
