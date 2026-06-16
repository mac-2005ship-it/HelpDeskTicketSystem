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
    public partial class AdminView : UserControl
    {
        private readonly IAdminService service;
        private readonly BindingSource _dgvBindingSource = new BindingSource();

        public AdminView() : this(new AdminService()) { }

        public AdminView(IAdminService _service)
        {
            service = _service;
            InitializeComponent();
            dataGridViewAdmins.DataSource = _dgvBindingSource;
            dataGridViewAdmins.ColumnHeaderMouseClick += Dgv_ColumnHeaderMouseClick;
            _ = RefreshGridAsync();
        }

        private async Task RefreshGridAsync()
        {
            toolStripButtonRefresh.Enabled = false;
            try
            {
                var admins = await service.GetAllAdminsAsync();
                var filtered = GetFiltered(admins);
                _dgvBindingSource.DataSource = filtered.ToList();
                (this.FindForm() as DashboardForm)?.SetStatusRecord($"Records: {filtered.Count()}");
            }
            catch (Exception ex) { MessageBox.Show(ex.Message, "Error loading admins", MessageBoxButtons.OK, MessageBoxIcon.Error); }
            finally { toolStripButtonRefresh.Enabled = true; }
        }

        private IEnumerable<Admin> GetFiltered(IEnumerable<Admin> admins)
        {
            string k = textBoxSearch.Text.Trim();
            if (string.IsNullOrWhiteSpace(k)) return admins;
            return admins.Where(a => a.Name.Contains(k, StringComparison.OrdinalIgnoreCase) || a.Email.Contains(k, StringComparison.OrdinalIgnoreCase));
        }

        private Admin? GetSelectedAdmin() => _dgvBindingSource.Current as Admin;

        private void ShowAdminForm(AdminFormModeEnum mode, Admin? admin = null, bool refresh = true)
        {
            using AdminForm form = new AdminForm(mode, admin, service);
            form.ShowDialog();
            if (refresh) _ = RefreshGridAsync();
        }

        private string _sortCol = ""; private System.Windows.Forms.SortOrder _sortOrder = System.Windows.Forms.SortOrder.None;
        private void Dgv_ColumnHeaderMouseClick(object? sender, DataGridViewCellMouseEventArgs e)
        {
            string col = dataGridViewAdmins.Columns[e.ColumnIndex].DataPropertyName;
            _sortOrder = _sortCol == col && _sortOrder == System.Windows.Forms.SortOrder.Ascending
                ? System.Windows.Forms.SortOrder.Descending : System.Windows.Forms.SortOrder.Ascending;
            _sortCol = col;
            dataGridViewAdmins.Columns[e.ColumnIndex].HeaderCell.SortGlyphDirection = _sortOrder;
            var list = (_dgvBindingSource.DataSource as List<Admin>) ?? new();
            _dgvBindingSource.DataSource = _sortOrder == System.Windows.Forms.SortOrder.Ascending
                ? list.OrderBy(a => typeof(Admin).GetProperty(col)?.GetValue(a)).ToList()
                : list.OrderByDescending(a => typeof(Admin).GetProperty(col)?.GetValue(a)).ToList();
        }

        private void toolStripButtonAdd_Click(object sender, EventArgs e) => ShowAdminForm(AdminFormModeEnum.Add);
        private void toolStripButtonEdit_Click(object sender, EventArgs e) { var s = GetSelectedAdmin(); if (s == null) { MessageBox.Show("Select an admin to edit.", "Edit Admin", MessageBoxButtons.OK, MessageBoxIcon.Information); return; } ShowAdminForm(AdminFormModeEnum.Edit, s); }
        private void toolStripButtonView_Click(object sender, EventArgs e) { var s = GetSelectedAdmin(); if (s == null) { MessageBox.Show("Select an admin to view.", "View Admin", MessageBoxButtons.OK, MessageBoxIcon.Information); return; } ShowAdminForm(AdminFormModeEnum.View, s, false); }
        private void toolStripButtonDelete_Click(object sender, EventArgs e)
        {
            var s = GetSelectedAdmin();
            if (s == null) { MessageBox.Show("Select an admin to delete.", "Delete Admin", MessageBoxButtons.OK, MessageBoxIcon.Information); return; }
            if (MessageBox.Show("Delete the selected admin?", "Delete Admin", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes) { service.DeleteAdmin(s.Id); _ = RefreshGridAsync(); }
        }
        private void toolStripButtonRefresh_Click(object sender, EventArgs e) => _ = RefreshGridAsync();
        private void textBoxSearch_TextChanged(object sender, EventArgs e) => _ = RefreshGridAsync();
    }
}
