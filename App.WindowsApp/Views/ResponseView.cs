using App.Core.Interfaces;
using App.Core.Models;
using App.Core.Services;
using App.WindowsApp.Forms;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace App.WindowsApp.Views
{
    public partial class ResponseView : UserControl
    {
        private readonly IResponseService service;
        private readonly ITicketService ticketService;
        private readonly IAdminService adminService;
        private readonly BindingSource _dgvBindingSource = new BindingSource();

        public ResponseView() : this(new ResponseService(), new TicketService(), new AdminService()) { }

        public ResponseView(IResponseService _service, ITicketService _ticketService, IAdminService _adminService)
        {
            service = _service; ticketService = _ticketService; adminService = _adminService;
            InitializeComponent();
            dataGridViewResponses.DataSource = _dgvBindingSource;
            dataGridViewResponses.ColumnHeaderMouseClick += Dgv_ColumnHeaderMouseClick;
            _ = RefreshGridAsync();
        }

        private async Task RefreshGridAsync()
        {
            toolStripButtonRefresh.Enabled = false;
            try
            {
                var responses = await service.GetAllResponsesAsync();
                var filtered = GetFiltered(responses);
                _dgvBindingSource.DataSource = filtered.ToList();
                (this.FindForm() as DashboardForm)?.SetStatusRecord($"Records: {filtered.Count()}");
            }
            catch (Exception ex) { MessageBox.Show(ex.Message, "Error loading responses", MessageBoxButtons.OK, MessageBoxIcon.Error); }
            finally { toolStripButtonRefresh.Enabled = true; }
        }

        private IEnumerable<Response> GetFiltered(IEnumerable<Response> responses)
        {
            string k = textBoxSearch.Text.Trim();
            if (string.IsNullOrWhiteSpace(k)) return responses;
            return responses.Where(r =>
                r.TicketSubject.Contains(k, StringComparison.OrdinalIgnoreCase) ||
                r.AdminName.Contains(k, StringComparison.OrdinalIgnoreCase) ||
                r.Message.Contains(k, StringComparison.OrdinalIgnoreCase));
        }

        private Response? GetSelectedResponse() => _dgvBindingSource.Current as Response;

        private void ShowResponseForm(ResponseFormModeEnum mode, Response? response = null, bool refresh = true)
        {
            using ResponseForm form = new ResponseForm(mode, response, service, ticketService, adminService);
            form.ShowDialog();
            if (refresh) _ = RefreshGridAsync();
        }

        private string _sortCol = ""; private System.Windows.Forms.SortOrder _sortOrder = System.Windows.Forms.SortOrder.None;
        private void Dgv_ColumnHeaderMouseClick(object? sender, DataGridViewCellMouseEventArgs e)
        {
            string col = dataGridViewResponses.Columns[e.ColumnIndex].DataPropertyName;
            _sortOrder = _sortCol == col && _sortOrder == System.Windows.Forms.SortOrder.Ascending
                ? System.Windows.Forms.SortOrder.Descending : System.Windows.Forms.SortOrder.Ascending;
            _sortCol = col;
            dataGridViewResponses.Columns[e.ColumnIndex].HeaderCell.SortGlyphDirection = _sortOrder;
            var list = (_dgvBindingSource.DataSource as List<Response>) ?? new();
            _dgvBindingSource.DataSource = _sortOrder == System.Windows.Forms.SortOrder.Ascending
                ? list.OrderBy(r => typeof(Response).GetProperty(col)?.GetValue(r)).ToList()
                : list.OrderByDescending(r => typeof(Response).GetProperty(col)?.GetValue(r)).ToList();
        }

        private void toolStripButtonAdd_Click(object sender, EventArgs e) => ShowResponseForm(ResponseFormModeEnum.Add);
        private void toolStripButtonEdit_Click(object sender, EventArgs e) { var s = GetSelectedResponse(); if (s == null) { MessageBox.Show("Select a response to edit.", "Edit Response", MessageBoxButtons.OK, MessageBoxIcon.Information); return; } ShowResponseForm(ResponseFormModeEnum.Edit, s); }
        private void toolStripButtonView_Click(object sender, EventArgs e) { var s = GetSelectedResponse(); if (s == null) { MessageBox.Show("Select a response to view.", "View Response", MessageBoxButtons.OK, MessageBoxIcon.Information); return; } ShowResponseForm(ResponseFormModeEnum.View, s, false); }
        private void toolStripButtonDelete_Click(object sender, EventArgs e)
        {
            var s = GetSelectedResponse();
            if (s == null) { MessageBox.Show("Select a response to delete.", "Delete Response", MessageBoxButtons.OK, MessageBoxIcon.Information); return; }
            if (MessageBox.Show("Delete the selected response?", "Delete Response", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes) { service.DeleteResponse(s.Id); _ = RefreshGridAsync(); }
        }
        private void toolStripButtonRefresh_Click(object sender, EventArgs e) => _ = RefreshGridAsync();
        private void textBoxSearch_TextChanged(object sender, EventArgs e) => _ = RefreshGridAsync();
    }
}
