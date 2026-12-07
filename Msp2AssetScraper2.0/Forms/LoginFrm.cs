using Guna.UI2.WinForms;
using System;
using System.Diagnostics;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Net;

namespace Msp2AssetScraper2._0.Forms
{
    public partial class LoginFrm : Form
    {
        public LoginFrm()
        {
            CheckForIllegalCrossThreadCalls = false;
            HttpWebRequest.DefaultWebProxy = new WebProxy();
            InitializeComponent();
            server.SelectedIndex = 0;
        }

        private void closeBtn_Click(object sender, EventArgs e)
            => Process.GetCurrentProcess().Kill();

        private async void loginBtn_Click(object sender, EventArgs e)
        => await Task.Run(async () =>
        {
            if(loginBtn.Text == "Login")
            {
                if(string.IsNullOrEmpty(user.Text) || string.IsNullOrEmpty(pass.Text) || server.SelectedIndex == 0)
                {
                    new Guna2MessageDialog() { Style = MessageDialogStyle.Dark, Icon = MessageDialogIcon.Error, Parent = this }.Show("Please ensure that all data is valid!", "Uh Oh!");
                    return;
                }

                loginBtn.Text = "Logging In ...";
                server.Enabled = false;
                await MSP2.Server.InitEndpoints(server.Text);

                if(!MSP2.Server.EndpointsAvailable())
                {
                    loginBtn.Text = "Login";
                    server.Enabled = true;
                    new Guna2MessageDialog() { Style = MessageDialogStyle.Dark, Icon = MessageDialogIcon.Error, Parent = this }.Show("Unable to grab endpoint data.", "Uh Oh!");
                    return;
                }

                if(!await MSP2.Server.LoginConnectAsync(user.Text, pass.Text))
                {
                    loginBtn.Text = "Login";
                    server.Enabled = true;
                    new Guna2MessageDialog() { Style = MessageDialogStyle.Dark, Icon = MessageDialogIcon.Error, Parent = this }.Show("Incorrect username or password/Account is locked.", "Uh Oh!");
                    return;
                }

                Close();
            }
        });
    }
}
