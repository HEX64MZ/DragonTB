using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Net.NetworkInformation;
using System.Text;
using System.Windows.Forms;

namespace HexTB2
{
    public partial class SocialMenu : Form
    {
        private readonly Timer _pingTimer;
        private readonly Timer _timeTimer;

        private bool isDragging = false;
        private Point lastCursor;
        private Point lastForm;

        public SocialMenu()
        {
            InitializeComponent();

            _pingTimer = new Timer();
            _pingTimer.Interval = 1000; // 1 seconds interval for ping
            _pingTimer.Tick += new EventHandler(UpdatePing);

            _timeTimer = new Timer();
            _timeTimer.Interval = 1000; // 1 second interval for time update
            _timeTimer.Tick += new EventHandler(UpdateTime);
            _timeTimer.Start();

            // Start ping immediately on application startup
            UpdatePing(this, EventArgs.Empty);

            // Update current date on app startup
            UpdateDate();

            // Update Windows version on app startup
            UpdateWindowsVersion();

            // Assuming you have the panels named "Drag1" and "Drag2"
            Drag9.MouseDown += Panel_MouseDown;
            Drag9.MouseMove += Panel_MouseMove;
            Drag9.MouseUp += Panel_MouseUp;

            Drag10.MouseDown += Panel_MouseDown;
            Drag10.MouseMove += Panel_MouseMove;
            Drag10.MouseUp += Panel_MouseUp;
        }

        private void AppName_Click(object sender, EventArgs e)
        {

        }

        private void Panel_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                isDragging = true;
                lastCursor = Cursor.Position;
                lastForm = Location;
            }
        }

        private void Panel_MouseMove(object sender, MouseEventArgs e)
        {
            if (isDragging)
            {
                int deltaX = Cursor.Position.X - lastCursor.X;
                int deltaY = Cursor.Position.Y - lastCursor.Y;
                Location = new Point(lastForm.X + deltaX, lastForm.Y + deltaY);
            }
        }

        private void Panel_MouseUp(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                isDragging = false;
            }
        }

        private void UpdateWindowsVersion()
        {
            string windowsVersion = "Unknown";

            // Open the registry key that contains the Windows version information
            using (RegistryKey key = Registry.LocalMachine.OpenSubKey(@"SOFTWARE\Microsoft\Windows NT\CurrentVersion"))
            {
                if (key != null)
                {
                    // Read the value of the "ProductName" key, which contains the Windows version name
                    object productName = key.GetValue("ProductName");
                    if (productName != null)
                    {
                        // Extract only the version number
                        string fullProductName = productName.ToString();
                        int startIndex = fullProductName.IndexOf(" ") + 1;
                        int endIndex = fullProductName.LastIndexOf(" ");
                        windowsVersion = fullProductName.Substring(startIndex, endIndex - startIndex);
                    }
                }
            }

            // Display the Windows version in the label
            OSW.Text = "Windows " + windowsVersion;
        }

        private void UpdateDate()
        {
            DMY.Text = DateTime.Now.ToString("dd/MM/yyyy");
        }

        private async void UpdatePing(object sender, EventArgs e)
        {
            Ping pingSender = new Ping();
            try
            {
                PingReply reply = await pingSender.SendPingAsync("www.microsoft.com");

                if (reply.Status == IPStatus.Success)
                {
                    UpdatePingLabel(reply.RoundtripTime.ToString() + " ms");
                }
                else
                {
                    UpdatePingLabel("Ping Failed");
                }
            }
            catch (PingException ex)
            {
                UpdatePingLabel("Ping Error: " + ex.Message);
            }
        }

        private void UpdateTime(object sender, EventArgs e)
        {
            // Get current time and update the label
            UpdateLabel(TH, DateTime.Now.ToString("HH:mm"));
        }

        private void UpdateLabel(Label label, string text)
        {
            if (TH.InvokeRequired)
            {
                TH.Invoke(new MethodInvoker(delegate { TH.Text = text; }));
            }
            else
            {
                TH.Text = text;
            }
        }

        private void UpdatePingLabel(string pingValue)
        {
            if (PMS.InvokeRequired)
            {
                PMS.Invoke(new MethodInvoker(delegate { PMS.Text = pingValue; }));
            }
            else
            {
                PMS.Text = pingValue;
            }
        }

        private void backBT_Click(object sender, EventArgs e)
        {
            // Hide the current form (GameClientsMenu)
            this.Hide();

            // Show the DragoneTB form
            DragoneTB dragoneTBForm = DragoneTB.GetInstance();
            dragoneTBForm.Show();
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {

        }

        private void SocialMenu_Load_1(object sender, EventArgs e)
        {

        }

        private void SCMH_Click(object sender, EventArgs e)
        {
            using (MainHELP mainHELP = new MainHELP())
            {
                mainHELP.ShowDialog();
            }
        }
    }
}
