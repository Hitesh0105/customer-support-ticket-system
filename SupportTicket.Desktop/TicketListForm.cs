using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using SupportTicket.Desktop.Models;
using SupportTicket.Desktop.Services;
using System.Text.Json;

namespace SupportTicket.Desktop
{
    public partial class TicketListForm : Form
    {
        private int userId;
        private string role;
        public TicketListForm(int userId, string role)
        {
            InitializeComponent();
            this.userId = userId;
            this.role = role;
        }

        private async void TicketListForm_Load(object sender, EventArgs e)
        {
            await LoadTickets();
        }

        private async Task LoadTickets()
        {
            try
            {
                var api = new ApiService();
                var result = await api.GetAsync($"Ticket?userId={userId}&role={role}");
                var tickets = JsonSerializer.Deserialize<List<Ticket>>(result,
                                                        new JsonSerializerOptions
                                                        {
                                                            PropertyNameCaseInsensitive = true
                                                        });
                dgvTickets.DataSource = tickets;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void dgvTickets_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private async void btnRefresh_Click(object sender, EventArgs e)
        {
            await LoadTickets();
        }

        private void btnCreateTicket_Click(object sender, EventArgs e)
        {
            CreateTicketForm form = new CreateTicketForm(userId);
            form.ShowDialog();
        }

        private void btnViewDetails_Click(object sender, EventArgs e)
        {

            if (dgvTickets.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a ticket");
                return;
            }

            int ticketId = Convert.ToInt32(dgvTickets.SelectedRows[0].Cells["Id"].Value);

            TicketDetailsForm form = new TicketDetailsForm(ticketId,userId,role);
            form.ShowDialog();
        }
    }
}
