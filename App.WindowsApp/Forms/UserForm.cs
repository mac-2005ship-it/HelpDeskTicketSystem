using App.Core.Interfaces;
using App.Core.Models;
using System;
using System.Windows.Forms;

namespace App.WindowsApp.Forms
{
    public partial class UserForm : Form
    {
        private readonly UserFormModeEnum _mode;
        private readonly User? _user;
        private readonly IUserService _service;

        public UserForm(UserFormModeEnum mode, User? user, IUserService service)
        {
            _mode = mode;
            _user = user;
            _service = service;
            InitializeComponent();
            ConfigureMode();
            if (user != null) PopulateFields(user);
        }

        private void ConfigureMode()
        {
            bool isView = _mode == UserFormModeEnum.View;
            textBoxName.ReadOnly = isView;
            textBoxEmail.ReadOnly = isView;
            textBoxPhone.ReadOnly = isView;
            buttonSave.Visible = !isView;

            this.Text = _mode switch
            {
                UserFormModeEnum.Add => "Add User",
                UserFormModeEnum.Edit => "Edit User",
                _ => "View User"
            };
        }

        private void PopulateFields(User user)
        {
            textBoxId.Text = user.Id;
            textBoxName.Text = user.Name;
            textBoxEmail.Text = user.Email;
            textBoxPhone.Text = user.Phone;
        }

        private void buttonSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBoxName.Text))
            {
                MessageBox.Show("Name is required.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (_mode == UserFormModeEnum.Add)
            {
                User user = new User
                {
                    Name = textBoxName.Text.Trim(),
                    Email = textBoxEmail.Text.Trim(),
                    Phone = textBoxPhone.Text.Trim()
                };
                _service.AddUser(user);
            }
            else
            {
                _user!.Name = textBoxName.Text.Trim();
                _user.Email = textBoxEmail.Text.Trim();
                _user.Phone = textBoxPhone.Text.Trim();
                _service.UpdateUser(_user);
            }

            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}
