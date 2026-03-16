using SupportTicket.Desktop.Models;
using SupportTicket.Desktop.Services;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SupportTicket.Desktop
{
    public partial class TicketDetailsForm : Form
    {
        private int ticketId;

        private int userId;
        private string role;
        public TicketDetailsForm(int ticketId, int userId, string role)
        {
            InitializeComponent();
            this.ticketId = ticketId;
            this.userId = userId;
            this.role = role;

            if (role != "Admin")
            {
                btnAssign.Visible = false;
                btnUpdateStatus.Visible = false;
            }
        }

        private async void TicketDetailsForm_Load(object sender, EventArgs e)
        {
            await LoadTicketDetails();
            LoadStatusDropdown();
            LoadAssignUsers();
        }

        private void LoadStatusDropdown()
        {
            cmbStatus.Items.Add("Open");
            cmbStatus.Items.Add("InProgress");
            cmbStatus.Items.Add("Closed");

            cmbStatus.SelectedIndex = 0;
        }

        private void LoadAssignUsers()
        {
            cmbAssignTo.Items.Add(1); // Admin userId
            cmbAssignTo.SelectedIndex = 0;
        }

        private async Task LoadTicketDetails()
        {
            try
            {
                var api = new ApiService();
                var result = await api.GetAsync($"Ticket/{ticketId}");
                var ticketDetails = JsonSerializer.Deserialize<TicketDetailsResponse>(result, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });

                lblTicketNumber.Text = ticketDetails.Ticket.TicketNumber;
                lblSubject.Text = ticketDetails.Ticket.Subject;
                lblPriority.Text = ticketDetails.Ticket.Priority;
                lblStatus.Text = ticketDetails.Ticket.Status;
                lblCreatedDate.Text = ticketDetails.Ticket.CreatedDate.ToString();
                lblAssignedTo.Text = ticketDetails.Ticket.AssignedTo?.ToString() ?? "Not Assigned";
                txtDescription.Text = ticketDetails.Ticket.Description;

                dgvComments.DataSource = ticketDetails.Comments;
                dgvComments.RowHeadersVisible = false;

                dgvComments.Columns["TicketId"].Visible = false;
                dgvComments.Columns["Id"].Visible = false;

                dgvHistory.DataSource = ticketDetails.StatusHistory;
                dgvHistory.RowHeadersVisible = false;

                dgvHistory.Columns["TicketId"].Visible = false;
                dgvHistory.Columns["Id"].Visible = false;
            }
            catch (Exception ex)
            {

                MessageBox.Show(ex.Message);
            }
        }

        private void dgvComments_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private async void btnAssign_Click(object sender, EventArgs e)
        {
            try
            {
                var api = new ApiService();

                var request = new
                {
                    ticketId = ticketId,
                    adminId = cmbAssignTo.SelectedItem.ToString(),
                };

                await api.PutAsync("Ticket/assign", request);

                MessageBox.Show("Ticket Assigned");

                await LoadTicketDetails();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private async void btnUpdateStatus_Click(object sender, EventArgs e)
        {
            try
            {
                var api = new ApiService();

                var request = new
                {
                    ticketId = ticketId,
                    status = cmbStatus.SelectedItem.ToString(),
                    updatedBy = userId
                };

                await api.PutAsync("Ticket/status", request);

                MessageBox.Show("Status Updated");

                await LoadTicketDetails();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private async void btnAddComment_Click(object sender, EventArgs e)
        {
            try
            {
                var api = new ApiService();

                if (string.IsNullOrWhiteSpace(txtComment.Text))
                {
                    MessageBox.Show("Please enter a comment");
                    return;
                }

                var request = new
                {
                    ticketId = ticketId,
                    comment = txtComment.Text,
                    commentedBy = userId
                };

                await api.PostAsync("Ticket/comment", request);

                MessageBox.Show("Comment Added");

                txtComment.Clear();

                await LoadTicketDetails();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }


}
