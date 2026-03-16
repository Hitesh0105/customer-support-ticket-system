using SupportTicket.Desktop.Models;
using SupportTicket.Desktop.Services;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SupportTicket.Desktop
{
    public partial class CreateTicketForm : Form
    {
        private int userId;
        public CreateTicketForm(int userId)
        {
            InitializeComponent();
            this.userId = userId;
        }

        private void CreateTicketForm_Load(object sender, EventArgs e)
        {
            cmbPriority.Items.Add("Low");
            cmbPriority.Items.Add("Medium");
            cmbPriority.Items.Add("High");

            cmbPriority.SelectedIndex = 0;
        }

        private async void btnSubmit_Click(object sender, EventArgs e)
        {
            try
            {
                var api = new ApiService();

                if (string.IsNullOrWhiteSpace(txtSubject.Text))
                {
                    MessageBox.Show("Subject is required");
                    return;
                }

                if (string.IsNullOrWhiteSpace(txtDescription.Text))
                {
                    MessageBox.Show("Description is required");
                    return;
                }
                if (cmbPriority.SelectedItem == null)
                {
                    MessageBox.Show("Please select priority");
                    return;
                }
                var ticket = new CreateTicketRequest
                {
                    Subject = txtSubject.Text,
                    Description = txtDescription.Text,
                    Priority = cmbPriority.Text,
                    CreatedBy = userId
                };

                var result = await api.PostAsync("Ticket", ticket);

                MessageBox.Show("Ticket Created Successfully");

                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void txtSubject_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
