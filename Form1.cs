using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Net.NetworkInformation;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.DataFormats;

namespace HexTB2
{
    public partial class DragoneTB : Form
    {
        private readonly Timer _pingTimer;
        private readonly Timer _timeTimer;

        private bool isDragging = false;
        private Point lastCursor;
        private Point lastForm;

        private GameClientsMenu gameClientsMenu;
        private BrowserClientsMenu browserClientsMenu;
        private WinPower winPower;
        private SocialMenu socialMenu;
        private WinTweaks winTweaks;
        private ClearTF clearTF;
        private CusWin cusWin;
        private WinDepend winDepend;
        private CGTweaks cgtweaks;

        private static DragoneTB instance;

        public DragoneTB()
        {
            InitializeComponent();
            CheckDependencies();
            InitializeMenus();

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
            Drag1.MouseDown += Panel_MouseDown;
            Drag1.MouseMove += Panel_MouseMove;
            Drag1.MouseUp += Panel_MouseUp;

            Drag2.MouseDown += Panel_MouseDown;
            Drag2.MouseMove += Panel_MouseMove;
            Drag2.MouseUp += Panel_MouseUp;
            HELP.MouseUp += HELP_MouseUp;
            HELP.MouseDown += HELP_MouseDown;
            HELP.MouseMove += HELP_MouseMove;
        }

        public static DragoneTB GetInstance()
        {
            // Create a new instance if one doesn't exist
            if (instance == null)
            {
                instance = new DragoneTB();
            }
            return instance;
        }

        public void ShowDragoneTB()
        {
            // Show the DragoneTB form
            this.Show();
        }

        private void InitializeMenus()
        {
            // Initialize instances of the menus
            gameClientsMenu = new GameClientsMenu();
            browserClientsMenu = new BrowserClientsMenu();
            winPower = new WinPower();
            socialMenu = new SocialMenu();
            winTweaks = new WinTweaks();
            clearTF = new ClearTF();
            cusWin = new CusWin();
            winDepend = new WinDepend();
            cgtweaks = new CGTweaks();

        }

        private void ShowMenu(Form menu)
        {
            // Hide all menus
            gameClientsMenu.Hide();
            browserClientsMenu.Hide();
            winPower.Hide();
            socialMenu.Hide();
            winTweaks.Hide();
            clearTF.Hide();
            cusWin.Hide();
            winDepend.Hide();
            cgtweaks.Hide();

            // Show the selected menu
            menu.Show();
        }

        private void HELP_MouseDown5(object sender, MouseEventArgs e)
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

        private void TBD_Click(object sender, EventArgs e)
        {
            // Launch PowerShell as administrator
            RunAsAdministrator("powershell.exe", "-ExecutionPolicy Bypass -NoProfile -Command \"iex ((New-Object System.Net.WebClient).DownloadString('https://chocolatey.org/install.ps1')) | choco feature enable -n allowGlobalConfirmation\"");

            // Install winget
            RunAsAdministrator("powershell.exe", "-ExecutionPolicy Bypass -NoProfile -Command \"winget install --id Microsoft.Winget\"");

            // After installation, recheck dependencies
            CheckDependencies();
        }

        private void CheckDependencies()
        {
            bool chocolateyInstalled = IsChocolateyInstalled();
            bool wingetInstalled = IsWingetInstalled();

            // Set colors based on conditions
            chocoINS.ForeColor = chocolateyInstalled ? Color.Green : Color.Red;
            chocoINS.Text = chocolateyInstalled ? "Chocolatey is installed" : "Chocolatey is not installed";

            wingetINS.ForeColor = wingetInstalled ? Color.Green : Color.Red;
            wingetINS.Text = wingetInstalled ? "Winget is installed" : "Winget is not installed";

            PID.ForeColor = (chocolateyInstalled && wingetInstalled) ? Color.White : Color.Red;
            PID.Text = (chocolateyInstalled && wingetInstalled) ? "" : "Please install\ndependencies";
        }

        private bool IsChocolateyInstalled()
        {
            string[] paths = Environment.GetEnvironmentVariable("PATH").Split(';');
            foreach (string path in paths)
            {
                if (File.Exists(Path.Combine(path, "choco.exe")))
                {
                    return true;
                }
            }
            return false;
        }

        private bool IsWingetInstalled()
        {
            string[] paths = Environment.GetEnvironmentVariable("PATH").Split(';');
            foreach (string path in paths)
            {
                if (File.Exists(Path.Combine(path, "winget.exe")))
                {
                    return true;
                }
            }
            return false;
        }

        private void RunAsAdministrator(string fileName, string arguments)
        {
            Process process = new Process();
            process.StartInfo.FileName = fileName;
            process.StartInfo.Arguments = arguments;
            process.StartInfo.Verb = "runas"; // Run as administrator
            process.StartInfo.CreateNoWindow = false; // Do not create a window
            process.StartInfo.UseShellExecute = false; // Do not use shell execute
            try
            {
                process.Start();
                process.WaitForExit();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void closeBT_Click_1(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void GCB_Click(object sender, EventArgs e)
        {
            ShowMenu(gameClientsMenu);
            this.Hide();
        }

        private void TBD_Click_1(object sender, EventArgs e)
        {

        }

        private void BCB_Click(object sender, EventArgs e)
        {
            ShowMenu(browserClientsMenu);
            this.Hide();
        }

        private void UPB_Click(object sender, EventArgs e)
        {
            ShowMenu(winPower);
            this.Hide();
        }

        private void SCB_Click(object sender, EventArgs e)
        {
            ShowMenu(socialMenu);
            this.Hide();
        }

        private void WTB_Click(object sender, EventArgs e)
        {
            ShowMenu(winTweaks);
            this.Hide();
        }

        private void HELP_Click(object sender, EventArgs e)
        {

        }

        private void HELP_MouseUp(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                isDragging = false;
            }
        }

        private void HELP_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                isDragging = true;
                lastCursor = Cursor.Position;
                lastForm = Location;
            }
        }

        private void HELP_MouseMove(object sender, MouseEventArgs e)
        {
            if (isDragging)
            {
                int deltaX = Cursor.Position.X - lastCursor.X;
                int deltaY = Cursor.Position.Y - lastCursor.Y;
                Location = new Point(lastForm.X + deltaX, lastForm.Y + deltaY);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            using (MainHELP mainHELP = new MainHELP())
            {
                mainHELP.ShowDialog();
            }
        }

        private void CTFB_Click(object sender, EventArgs e)
        {
            ShowMenu(clearTF);
            this.Hide();
        }

        private void CWB_Click(object sender, EventArgs e)
        {
            ShowMenu(cusWin);
            this.Hide();
        }

        private void WDB_Click(object sender, EventArgs e)
        {
            ShowMenu(winDepend);
            this.Hide();
        }

        private void GCTB_Click(object sender, EventArgs e)
        {
            ShowMenu(cgtweaks);
            this.Hide();
        }
    }
}