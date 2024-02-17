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
    public partial class MainHELP : Form
    {
        private bool isDragging = false;
        private Point lastCursor;
        private Point lastForm;

        public MainHELP()
        {
            InitializeComponent();

            panel1.MouseDown += Panel_MouseDown;
            panel1.MouseMove += Panel_MouseMove;
            panel1.MouseUp += Panel_MouseUp;
        }
        private void closeHELP_Click(object sender, EventArgs e)
        {

        }

        private void closeHELP_Click_1(object sender, EventArgs e)
        {
            this.Close();
        }

        private void label7_Click(object sender, EventArgs e)
        {
            // Define the URL to open in the browser
            string url = "https://github.com/HEX64MZ";

            try
            {
                // Open the URL using the default web browser
                Process.Start(new ProcessStartInfo
                {
                    FileName = url,
                    UseShellExecute = true
                });
            }
            catch (Exception ex)
            {
                // Handle any exceptions that may occur
                MessageBox.Show("Error opening link: " + ex.Message);
            }
        }

        // Method to get the default browser path


        private void label9_Click(object sender, EventArgs e)
        {
            // Define the URL to open in the browser
            string url = "https://www.instagram.com/hxtedme27/";

            try
            {
                // Open the URL using the default web browser
                Process.Start(new ProcessStartInfo
                {
                    FileName = url,
                    UseShellExecute = true
                });
            }
            catch (Exception ex)
            {
                // Handle any exceptions that may occur
                MessageBox.Show("Error opening link: " + ex.Message);
            }
        }

        private void label11_Click(object sender, EventArgs e)
        {
            // Define the URL to open in the browser
            string url = "https://discordapp.com/users/869049805089939496";

            try
            {
                // Open the URL using the default web browser
                Process.Start(new ProcessStartInfo
                {
                    FileName = url,
                    UseShellExecute = true
                });
            }
            catch (Exception ex)
            {
                // Handle any exceptions that may occur
                MessageBox.Show("Error opening link: " + ex.Message);
            }
        }

        private string GetDefaultBrowserPath()
        {
            string browserPath = string.Empty;

            // Read the registry to get the default browser
            Microsoft.Win32.RegistryKey key = Microsoft.Win32.Registry.ClassesRoot.OpenSubKey(@"HTTP\shell\open\command");
            if (key != null)
            {
                // Get the default browser path
                browserPath = key.GetValue(null).ToString().ToLower().Replace("\"", "");
                if (!browserPath.EndsWith("exe"))
                {
                    // Remove any parameters
                    browserPath = browserPath.Substring(0, browserPath.LastIndexOf(".exe") + 4);
                }
                key.Close();
            }

            return browserPath;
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

        private void Panel_MouseUp(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                isDragging = false;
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
    }
}
