using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Configuration;
using System.Globalization;
using System.Text.Json;
using System.Threading;
using Azure.Messaging.EventHubs.Consumer;
using System.Windows.Forms.DataVisualization.Charting;
using Microsoft.Azure.Devices;

namespace TemperatureDashboard
{
    public partial class Form2 : Form
    {
        private EventHubConsumerClient _consumer;
        private CancellationTokenSource _cts;
        private ServiceClient _serviceClient;
        private const string DeviceId = "temperaturesensor01";   // exact name from Azure

        private double _minTemp = double.MaxValue;
        private double _maxTemp = double.MinValue;
        private double _sumTemp = 0;
        private int _count = 0;

        public Form2()
        {
            InitializeComponent();
            SetupChart();
            Load += Form2_Load;
            FormClosing += Form2_FormClosing;
            btnApply.Click += btnApply_Click;
            btnPause.Click += btnPause_Click;
            btnResume.Click += btnResume_Click;
            btnCloseAll.Click += btnCloseAll_Click;
        }

        private void SetupChart()
        {
            Series series = chartTemperature.Series["Temperature"];
            series.Points.Clear();
            series.ChartType = SeriesChartType.Spline;
            series.BorderWidth = 2;
            series.Color = Color.LimeGreen;

            chartTemperature.Legends.Clear();

            ChartArea area = chartTemperature.ChartAreas[0];
            area.AxisY.Minimum = 10;
            area.AxisY.Maximum = 40;
            area.AxisY.Interval = 5;
            area.AxisY.MajorGrid.LineColor = Color.Gainsboro;
            area.AxisX.MajorGrid.LineColor = Color.Gainsboro;
            area.AxisX.LabelStyle.Angle = -45;
        }

        private string Fmt(double value)
        {
            return value.ToString("F1", CultureInfo.InvariantCulture) + "°";
        }

        private void ProcessMessage(string json)
        {
            // 1) Read the temperature from the JSON message
            double temperature;
            using (JsonDocument doc = JsonDocument.Parse(json))
            {
                temperature = doc.RootElement.GetProperty("temperature").GetDouble();
            }

            // 2) Update statistics
            _count++;
            _sumTemp += temperature;
            if (temperature < _minTemp) _minTemp = temperature;
            if (temperature > _maxTemp) _maxTemp = temperature;

            // 3) Choose the color by status
            Color color;
            if (temperature < 25) color = Color.LimeGreen;       // green: Normal
            else if (temperature <= 30) color = Color.FromArgb(239, 159, 39); // orange: Medium
            else color = Color.FromArgb(226, 75, 74);                         // red: High

            // 4) Progress bar: width = temperature / 40
            double ratio = Math.Max(0, Math.Min(1, temperature / 40.0));
            pnlFill.Width = (int)(pnlTrack.Width * ratio);
            pnlFill.BackColor = color;

            // 5) Moving value under the end of the bar
            lblBarValue.Text = Fmt(temperature);
            lblBarValue.ForeColor = color;
            int x = pnlTrack.Left + pnlFill.Width - lblBarValue.Width / 2;
            lblBarValue.Left = Math.Max(pnlTrack.Left, Math.Min(x, pnlTrack.Right - lblBarValue.Width));

            // 6) Chart: add a point, keep only the last 30
            Series series = chartTemperature.Series["Temperature"];
            series.Points.AddXY(DateTime.Now.ToString("HH:mm:ss"), temperature);
            if (series.Points.Count > 30) series.Points.RemoveAt(0);
            series.Color = color;

            // 7) Stats panel
            lblMin.Text = Fmt(_minTemp);
            lblMax.Text = Fmt(_maxTemp);
            lblAvg.Text = Fmt(_sumTemp / _count);
            lblCount.Text = _count.ToString();
        }

        private async Task ReadMessagesAsync(CancellationToken token)
        {
            try
            {
                // 1) Create the reader using the connection string from App.config
                string connectionString = ConfigurationManager.AppSettings["ReceiverConnectionString"];
                _consumer = new EventHubConsumerClient(EventHubConsumerClient.DefaultConsumerGroupName, connectionString);
                lblConnection.Text = "Connected";
                lblConnection.ForeColor = Color.LimeGreen;

                // 2) Read only NEW messages, one by one
                var enumerator = _consumer.ReadEventsAsync(startReadingAtEarliestEvent: false, cancellationToken: token).GetAsyncEnumerator(token);
                try
                {
                    while (await enumerator.MoveNextAsync())
                    {
                        string json = enumerator.Current.Data.EventBody.ToString();
                        ProcessMessage(json);
                    }
                }
                finally
                {
                    await enumerator.DisposeAsync();
                }
            }
            catch (OperationCanceledException)
            {
                // 3) Normal stop when the form is closing
            }
            catch (Exception ex)
            {
                // 4) Real error: show it
                lblConnection.Text = "Error";
                lblConnection.ForeColor = Color.FromArgb(226, 75, 74);
                MessageBox.Show(ex.Message, "Connection error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void Form2_Load(object sender, EventArgs e)
        {
            _cts = new CancellationTokenSource();
            _serviceClient = ServiceClient.CreateFromConnectionString(
                ConfigurationManager.AppSettings["ControlConnectionString"]);
            await ReadMessagesAsync(_cts.Token);
        }

        private async void Form2_FormClosing(object sender, FormClosingEventArgs e)
        {
            _cts?.Cancel();
            if (_consumer != null) await _consumer.CloseAsync();
            if (_serviceClient != null) await _serviceClient.CloseAsync();
        }

        // Sends a command to the sensor through IoT Hub and shows its reply
        private async Task SendCommandAsync(string methodName, string payload = null)
        {
            try
            {
                var method = new CloudToDeviceMethod(methodName) { ResponseTimeout = TimeSpan.FromSeconds(10) };
                if (payload != null) method.SetPayloadJson(payload);

                CloudToDeviceMethodResult result = await _serviceClient.InvokeDeviceMethodAsync(DeviceId, method);

                using (JsonDocument doc = JsonDocument.Parse(result.GetPayloadAsJson()))
                {
                    lblSensorStatus.Text = "Sensor status:" + Environment.NewLine + doc.RootElement.GetProperty("message").GetString();
                }
            }
            catch (Exception ex)
            {
                lblSensorStatus.Text = "Sensor status:" + Environment.NewLine + "Command could not be sent";
                MessageBox.Show(ex.Message, "Command error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void btnApply_Click(object sender, EventArgs e)
        {
            await SendCommandAsync("SetInterval", ((int)numInterval.Value).ToString());
        }

        private async void btnPause_Click(object sender, EventArgs e)
        {
            await SendCommandAsync("Pause");
        }

        private async void btnResume_Click(object sender, EventArgs e)
        {
            await SendCommandAsync("Resume");
        }

        private async void btnCloseAll_Click(object sender, EventArgs e)
        {
            await SendCommandAsync("Shutdown");   // close the sensor first
            Close();                              // then close this screen
        }    }
}
