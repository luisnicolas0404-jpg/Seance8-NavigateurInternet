using CefSharp;
using CefSharp.WinForms;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO.Ports;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;



namespace Seance8_NavigateurInternet
{
    public partial class Form1 : Form
    {
        ChromiumWebBrowser browser;
        SerialPort port;

        public Form1()
        {
            InitializeComponent();
            comboBox1.Items.AddRange(SerialPort.GetPortNames());
            var settings = new CefSettings();
            Cef.Initialize(settings);

            browser = new ChromiumWebBrowser("https://www.google.com/maps");
            browser.Dock = DockStyle.Fill;

            panel1.Controls.Add(browser);

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (comboBox1.SelectedItem == null)
            {
                MessageBox.Show("Sélectionnez un port !");
                return;
            }

            port = new SerialPort(comboBox1.SelectedItem.ToString(), 4800);
            port.DataReceived += Port_DataReceived;

            try
            {
                port.Open();
                MessageBox.Show("Port ouvert !");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur : " + ex.Message);
            }


        }

        private void Port_DataReceived(object sender, SerialDataReceivedEventArgs e)
        {
            string data = port.ReadExisting();

            Invoke(new Action(() =>
            {
                textBox1.AppendText(data);

                if (data.Contains("$GPGGA"))
                {
                    var parts = data.Split(',');

                    string rawLat = parts[2];
                    string latDir = parts[3];

                    string rawLon = parts[4];
                    string lonDir = parts[5];

                    double lat = ConvertNmeaToDecimal(rawLat, latDir);
                    double lon = ConvertNmeaToDecimal(rawLon, lonDir);

                    UpdateMap(lat, lon);
                }
            }));

        }

        private double ConvertNmeaToDecimal(string raw, string dir)
        {
            double value = double.Parse(raw, System.Globalization.CultureInfo.InvariantCulture);

            double degrees = Math.Floor(value / 100);
            double minutes = value - (degrees * 100);

            double decimalValue = degrees + (minutes / 60);

            if (dir == "S" || dir == "W")
                decimalValue = -decimalValue;

            return decimalValue;
        }

        private void UpdateMap(double lat, double lon)
        {
            string url = $"https://www.google.com/maps/@{lat},{lon},15z";
            browser.Load(url);
        }


    }
}
