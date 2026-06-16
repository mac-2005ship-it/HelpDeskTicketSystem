using App.Core.Enums;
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
    public partial class TicketView : UserControl
    {
        private const string AllStatuses = "--All--";

        private readonly ITicketService service;
        private readonly IUserService userService;
        private readonly BindingSource _dgvBindingSource = new BindingSource();

        public TicketView() : this(new TicketService(), new UserService()) { }

        public TicketView(ITicketService _service, IUserService _userService)
        {
            service = _service;
            userService = _userService;
            InitializeComponent();
            LoadStatusFilter();
            dataGridViewTickets.DataSource = _dgvBindingSource;

            // Column sorting: allow clicking column headers
            dataGridViewTickets.ColumnHeaderMouseClick += DataGridViewTickets_ColumnHeaderMouseClick;

            _ = RefreshGridAsync();
        }

        private void LoadStatusFilter()
        {
            comboBoxStatusFilter.Items.Clear();
            comboBoxStatusFilter.Items.Add(AllStatuses);
            foreach (TicketStatus s in Enum.GetValues(typeof(TicketStatus)))
                comboBoxStatusFilter.Items.Add(s);
            comboBoxStatusFilter.SelectedIndex = 0;
        }

        private async Task RefreshGridAsync()
        {
            SetLoadingState(true);
            try
            {
                var tickets = await service.GetAllTicketsAsync();
                var filtered = ApplyFilter(tickets);
                _dgvBindingSource.DataSource = filtered.ToList();
                UpdateStatusBar(filtered.Count());
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error loading tickets", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                SetLoadingState(false);
            }
        }

        private void SetLoadingState(bool loading)
        {
            toolStripButtonRefresh.Enabled = !loading;
            toolStripButtonAdd.Enabled = !loading;
            toolStripButtonRefresh.Text = loading ? "Loading..." : "↻ Refresh";
        }

        private IEnumerable<Ticket> ApplyFilter(IEnumerable<Ticket> tickets)
        {
            string keyword = textBoxSearch.Text.Trim();
            TicketStatus? selectedStatus = GetSelectedStatus();

            if (!string.IsNullOrWhiteSpace(keyword))
                tickets = tickets.Where(t =>
                    t.Id.Contains(keyword, StringComparison.OrdinalIgnoreCase) ||
                    t.Subject.Contains(keyword, StringComparison.OrdinalIgnoreCase) ||
                    t.UserName.Contains(keyword, StringComparison.OrdinalIgnoreCase));

            if (selectedStatus.HasValue)
                tickets = tickets.Where(t => t.Status == selectedStatus.Value);

            return tickets;
        }

        private void UpdateStatusBar(int count)
        {
            var dashboard = this.FindForm() as DashboardForm;
            dashboard?.SetStatusRecord($"Records: {count}");
        }

        private TicketStatus? GetSelectedStatus() =>
            comboBoxStatusFilter.SelectedItem is TicketStatus s ? s : null;

        private Ticket? GetSelectedTicket() => _dgvBindingSource.Current as Ticket;

        private void ShowTicketForm(TicketFormModeEnum mode, Ticket? ticket = null, bool refreshAfterClose = true)
        {
            using TicketForm form = new TicketForm(mode, ticket, service, userService);
            form.ShowDialog();
            if (refreshAfterClose) _ = RefreshGridAsync();
        }

        // Column sort support
        private string _sortColumn = "";
        private System.Windows.Forms.SortOrder _sortOrder = System.Windows.Forms.SortOrder.None;

        private void DataGridViewTickets_ColumnHeaderMouseClick(object? sender, DataGridViewCellMouseEventArgs e)
        {
            string colName = dataGridViewTickets.Columns[e.ColumnIndex].DataPropertyName;
            if (_sortColumn == colName)
                _sortOrder = _sortOrder == System.Windows.Forms.SortOrder.Ascending
                    ? System.Windows.Forms.SortOrder.Descending
                    : System.Windows.Forms.SortOrder.Ascending;
            else
            {
                _sortColumn = colName;
                _sortOrder = System.Windows.Forms.SortOrder.Ascending;
            }

            dataGridViewTickets.Columns[e.ColumnIndex].HeaderCell.SortGlyphDirection = _sortOrder;

            var list = (_dgvBindingSource.DataSource as List<Ticket>) ?? new List<Ticket>();
            List<Ticket> sorted = (_sortOrder == System.Windows.Forms.SortOrder.Ascending)
                ? list.OrderBy(t => typeof(Ticket).GetProperty(colName)?.GetValue(t, null)).ToList()
                : list.OrderByDescending(t => typeof(Ticket).GetProperty(colName)?.GetValue(t, null)).ToList();
            _dgvBindingSource.DataSource = sorted;
        }

        private void toolStripButtonAdd_Click(object sender, EventArgs e) => ShowTicketForm(TicketFormModeEnum.Add);

        private void toolStripButtonEdit_Click(object sender, EventArgs e)
        {
            Ticket? selected = GetSelectedTicket();
            if (selected == null) { MessageBox.Show("Please select a ticket to edit.", "Edit Ticket", MessageBoxButtons.OK, MessageBoxIcon.Information); return; }
            ShowTicketForm(TicketFormModeEnum.Edit, selected);
        }

        private void toolStripButtonView_Click(object sender, EventArgs e)
        {
            Ticket? selected = GetSelectedTicket();
            if (selected == null) { MessageBox.Show("Please select a ticket to view.", "View Ticket", MessageBoxButtons.OK, MessageBoxIcon.Information); return; }
            ShowTicketForm(TicketFormModeEnum.View, selected, refreshAfterClose: false);
        }

        private void toolStripButtonDelete_Click(object sender, EventArgs e)
        {
            Ticket? selected = GetSelectedTicket();
            if (selected == null) { MessageBox.Show("Please select a ticket to delete.", "Delete Ticket", MessageBoxButtons.OK, MessageBoxIcon.Information); return; }
            if (MessageBox.Show("Delete the selected ticket?", "Delete Ticket", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                service.DeleteTicket(selected.Id);
                _ = RefreshGridAsync();
            }
        }

        private void toolStripButtonRefresh_Click(object sender, EventArgs e) => _ = RefreshGridAsync();
        private void textBoxSearch_TextChanged(object sender, EventArgs e) => _ = RefreshGridAsync();
        private void comboBoxStatusFilter_SelectedIndexChanged(object sender, EventArgs e) => _ = RefreshGridAsync();
    }
}
