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
    public partial class UserView : UserControl
    {
        private readonly IUserService service;
        private readonly BindingSource _dgvBindingSource = new BindingSource();

        public UserView() : this(new UserService()) { }

        public UserView(IUserService _service)
        {
            service = _service;
            InitializeComponent();
            dataGridViewUsers.DataSource = _dgvBindingSource;
            dataGridViewUsers.ColumnHeaderMouseClick += DataGridViewUsers_ColumnHeaderMouseClick;
            _ = RefreshGridAsync();
        }

        private async Task RefreshGridAsync()
        {
            toolStripButtonRefresh.Enabled = false;
            try
            {
                var users = await service.GetAllUsersAsync();
                var filtered = GetFiltered(users);
                _dgvBindingSource.DataSource = filtered.ToList();
                (this.FindForm() as DashboardForm)?.SetStatusRecord($"Records: {filtered.Count()}");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error loading users", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally { toolStripButtonRefresh.Enabled = true; }
        }

        private IEnumerable<User> GetFiltered(IEnumerable<User> users)
        {
            string keyword = textBoxSearch.Text.Trim();
            if (string.IsNullOrWhiteSpace(keyword)) return users;
            return users.Where(u =>
                u.Name.Contains(keyword, StringComparison.OrdinalIgnoreCase) ||
                u.Email.Contains(keyword, StringComparison.OrdinalIgnoreCase) ||
                u.Phone.Contains(keyword, StringComparison.OrdinalIgnoreCase));
        }

        private User? GetSelectedUser() => _dgvBindingSource.Current as User;

        private void ShowUserForm(UserFormModeEnum mode, User? user = null, bool refresh = true)
        {
            using UserForm form = new UserForm(mode, user, service);
            form.ShowDialog();
            if (refresh) _ = RefreshGridAsync();
        }

        private string _sortCol = ""; private System.Windows.Forms.SortOrder _sortOrder = System.Windows.Forms.SortOrder.None;
        private void DataGridViewUsers_ColumnHeaderMouseClick(object? sender, DataGridViewCellMouseEventArgs e)
        {
            string col = dataGridViewUsers.Columns[e.ColumnIndex].DataPropertyName;
            _sortOrder = _sortCol == col && _sortOrder == System.Windows.Forms.SortOrder.Ascending
                ? System.Windows.Forms.SortOrder.Descending : System.Windows.Forms.SortOrder.Ascending;
            _sortCol = col;
            dataGridViewUsers.Columns[e.ColumnIndex].HeaderCell.SortGlyphDirection = _sortOrder;
            var list = (_dgvBindingSource.DataSource as List<User>) ?? new();
            _dgvBindingSource.DataSource = _sortOrder == System.Windows.Forms.SortOrder.Ascending
                ? list.OrderBy(u => typeof(User).GetProperty(col)?.GetValue(u)).ToList()
                : list.OrderByDescending(u => typeof(User).GetProperty(col)?.GetValue(u)).ToList();
        }

        private void toolStripButtonAdd_Click(object sender, EventArgs e) => ShowUserForm(UserFormModeEnum.Add);
        private void toolStripButtonEdit_Click(object sender, EventArgs e) { var s = GetSelectedUser(); if (s == null) { MessageBox.Show("Select a user to edit.", "Edit User", MessageBoxButtons.OK, MessageBoxIcon.Information); return; } ShowUserForm(UserFormModeEnum.Edit, s); }
        private void toolStripButtonView_Click(object sender, EventArgs e) { var s = GetSelectedUser(); if (s == null) { MessageBox.Show("Select a user to view.", "View User", MessageBoxButtons.OK, MessageBoxIcon.Information); return; } ShowUserForm(UserFormModeEnum.View, s, false); }
        private void toolStripButtonDelete_Click(object sender, EventArgs e)
        {
            var s = GetSelectedUser();
            if (s == null) { MessageBox.Show("Select a user to delete.", "Delete User", MessageBoxButtons.OK, MessageBoxIcon.Information); return; }
            if (MessageBox.Show("Delete the selected user?", "Delete User", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes) { service.DeleteUser(s.Id); _ = RefreshGridAsync(); }
        }
        private void toolStripButtonRefresh_Click(object sender, EventArgs e) => _ = RefreshGridAsync();
        private void textBoxSearch_TextChanged(object sender, EventArgs e) => _ = RefreshGridAsync();
    }
}
