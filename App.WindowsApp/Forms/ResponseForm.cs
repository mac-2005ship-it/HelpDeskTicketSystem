using App.Core.Interfaces;
using App.Core.Models;
using System;
using System.Windows.Forms;

namespace App.WindowsApp.Forms
{
    public partial class ResponseForm : Form
    {
        private readonly ResponseFormModeEnum _mode;
        private readonly Response? _response;
        private readonly IResponseService _service;
        private readonly ITicketService _ticketService;
        private readonly IAdminService _adminService;

        public ResponseForm(ResponseFormModeEnum mode, Response? response, IResponseService service, ITicketService ticketService, IAdminService adminService)
        {
            _mode = mode;
            _response = response;
            _service = service;
            _ticketService = ticketService;
            _adminService = adminService;
            InitializeComponent();
            ConfigureMode();
            LoadDropdowns();
            if (response != null) PopulateFields(response);
        }

        private void LoadDropdowns()
        {
            comboBoxTicket.Items.Clear();
            foreach (var t in _ticketService.GetAllTickets())
                comboBoxTicket.Items.Add(t);
            comboBoxTicket.DisplayMember = "Subject";
            comboBoxTicket.ValueMember = "Id";

            comboBoxAdmin.Items.Clear();
            foreach (var a in _adminService.GetAllAdmins())
                comboBoxAdmin.Items.Add(a);
            comboBoxAdmin.DisplayMember = "Name";
            comboBoxAdmin.ValueMember = "Id";
        }

        private void ConfigureMode()
        {
            bool isView = _mode == ResponseFormModeEnum.View;
            textBoxMessage.ReadOnly = isView;
            comboBoxTicket.Enabled = !isView;
            comboBoxAdmin.Enabled = !isView;
            buttonSave.Visible = !isView;

            this.Text = _mode switch
            {
                ResponseFormModeEnum.Add => "Add Response",
                ResponseFormModeEnum.Edit => "Edit Response",
                _ => "View Response"
            };
        }

        private void PopulateFields(Response response)
        {
            textBoxId.Text = response.Id;
            textBoxMessage.Text = response.Message;
            labelResponseDateValue.Text = response.ResponseDate.ToString("yyyy-MM-dd HH:mm");

            foreach (var item in comboBoxTicket.Items)
            {
                if (item is Ticket t && t.Id == response.TicketId)
                { comboBoxTicket.SelectedItem = item; break; }
            }
            foreach (var item in comboBoxAdmin.Items)
            {
                if (item is Admin a && a.Id == response.AdminId)
                { comboBoxAdmin.SelectedItem = item; break; }
            }
        }

        private void buttonSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBoxMessage.Text))
            {
                MessageBox.Show("Message is required.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (comboBoxTicket.SelectedItem is not Ticket selectedTicket)
            {
                MessageBox.Show("Please select a ticket.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (comboBoxAdmin.SelectedItem is not Admin selectedAdmin)
            {
                MessageBox.Show("Please select an admin.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (_mode == ResponseFormModeEnum.Add)
            {
                Response resp = new Response
                {
                    TicketId = selectedTicket.Id,
                    AdminId = selectedAdmin.Id,
                    Message = textBoxMessage.Text.Trim(),
                    ResponseDate = DateTime.Now
                };
                _service.AddResponse(resp);
            }
            else
            {
                _response!.TicketId = selectedTicket.Id;
                _response.AdminId = selectedAdmin.Id;
                _response.Message = textBoxMessage.Text.Trim();
                _service.UpdateResponse(_response);
            }

            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}
