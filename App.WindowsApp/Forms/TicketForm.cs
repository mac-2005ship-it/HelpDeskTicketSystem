using App.Core.Enums;
using App.Core.Interfaces;
using App.Core.Models;
using App.Core.Services;
using System;
using System.Windows.Forms;

namespace App.WindowsApp.Forms
{
    public partial class TicketForm : Form
    {
        private readonly TicketFormModeEnum _mode;
        private readonly Ticket? _ticket;
        private readonly ITicketService _service;
        private readonly IUserService _userService;

        public TicketForm(TicketFormModeEnum mode, Ticket? ticket, ITicketService service, IUserService userService)
        {
            _mode = mode;
            _ticket = ticket;
            _service = service;
            _userService = userService;
            InitializeComponent();
            ConfigureMode();
            LoadUsers();
            if (ticket != null) PopulateFields(ticket);
        }

        private void LoadUsers()
        {
            comboBoxUser.Items.Clear();
            foreach (var user in _userService.GetAllUsers())
            {
                comboBoxUser.Items.Add(user);
            }
            comboBoxUser.DisplayMember = "Name";
            comboBoxUser.ValueMember = "Id";
        }

        private void ConfigureMode()
        {
            bool isView = _mode == TicketFormModeEnum.View;
            bool isAdd = _mode == TicketFormModeEnum.Add;

            textBoxSubject.ReadOnly = isView;
            textBoxDescription.ReadOnly = isView;
            comboBoxUser.Enabled = !isView;
            comboBoxStatus.Enabled = !isView;
            comboBoxPriority.Enabled = !isView;
            buttonSave.Visible = !isView;

            // Load status and priority combos
            comboBoxStatus.Items.Clear();
            foreach (TicketStatus s in Enum.GetValues(typeof(TicketStatus)))
                comboBoxStatus.Items.Add(s);
            comboBoxStatus.SelectedIndex = 0;

            comboBoxPriority.Items.Clear();
            foreach (TicketPriority p in Enum.GetValues(typeof(TicketPriority)))
                comboBoxPriority.Items.Add(p);
            comboBoxPriority.SelectedIndex = 1; // Medium default

            this.Text = _mode switch
            {
                TicketFormModeEnum.Add => "Add Ticket",
                TicketFormModeEnum.Edit => "Edit Ticket",
                _ => "View Ticket"
            };
        }

        private void PopulateFields(Ticket ticket)
        {
            textBoxId.Text = ticket.Id;
            textBoxSubject.Text = ticket.Subject;
            textBoxDescription.Text = ticket.Description;
            comboBoxStatus.SelectedItem = ticket.Status;
            comboBoxPriority.SelectedItem = ticket.Priority;

            foreach (var item in comboBoxUser.Items)
            {
                if (item is User u && u.Id == ticket.UserId)
                {
                    comboBoxUser.SelectedItem = item;
                    break;
                }
            }
        }

        private void buttonSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBoxSubject.Text))
            {
                MessageBox.Show("Subject is required.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (comboBoxUser.SelectedItem is not User selectedUser)
            {
                MessageBox.Show("Please select a user.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (_mode == TicketFormModeEnum.Add)
            {
                Ticket ticket = new Ticket
                {
                    UserId = selectedUser.Id,
                    Subject = textBoxSubject.Text.Trim(),
                    Description = textBoxDescription.Text.Trim(),
                    Status = (TicketStatus)comboBoxStatus.SelectedItem!,
                    Priority = (TicketPriority)comboBoxPriority.SelectedItem!,
                    CreatedDate = DateTime.Today
                };
                _service.AddTicket(ticket);
            }
            else
            {
                _ticket!.UserId = selectedUser.Id;
                _ticket.Subject = textBoxSubject.Text.Trim();
                _ticket.Description = textBoxDescription.Text.Trim();
                _ticket.Status = (TicketStatus)comboBoxStatus.SelectedItem!;
                _ticket.Priority = (TicketPriority)comboBoxPriority.SelectedItem!;
                _service.UpdateTicket(_ticket);
            }

            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}
