using SupportTicket.Desktop.Models;
using SupportTicket.Desktop.Services;
using System.Text.Json;
using System.Threading.Tasks;

namespace SupportTicket.Desktop
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
        }

        private async void btnLogin_Click(object sender, EventArgs e)
        {
            try
            {
                var api = new ApiService();

                var login = new LoginRequest
                {
                    Username = txtUsername.Text,
                    Password = txtPassword.Text
                };

                var result = await api.PostAsync("auth/login", login);
                var loginResponse = JsonSerializer.Deserialize<LoginResponse>(result,
                                    new JsonSerializerOptions
                                    {
                                        PropertyNameCaseInsensitive = true
                                    });

                if (loginResponse != null)
                {
                    MessageBox.Show("Login Successful");

                    TicketListForm form = new TicketListForm(loginResponse.UserId,loginResponse.Role);
                    form.Show();

                    this.Hide();
                }
                else
                {
                    MessageBox.Show("Invalid login");
                }
            }
            catch (Exception ex)
            {

                MessageBox.Show(ex.Message);
            }
        }

        private void lblUsername_Click(object sender, EventArgs e)
        {

        }
    }
}
