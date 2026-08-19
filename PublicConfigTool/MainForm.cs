// MainForm.cs — Public Config Tool (Final Version)
using System;
using System.Drawing;
using System.Drawing.Text;
using System.IO.Ports;
using System.Windows.Forms;

namespace PublicConfigTool
{
    public class MainForm : Form
    {
        private ComboBox cmbPort;
        private Button btnConnect, btnRefresh, btnClear, btnDisconnect;
        private Button btnGetParams, btnSetParams, btnDebug;
        private TextBox txtResponse;
        private TextBox txtDevType, txtVersion, txtDeviceId, txtSleepTime;
        private ComboBox cmbTxPower, cmbDataRate, cmbDeviceIdFormat;
        private Button btnViewInfo;

        private SerialPort _serialPort;
        private bool _showDebugLogs = false;
        private byte _devIdByte0, _devIdByte1; // Raw bytes for accurate parsing


        public MainForm()
        {
            this.Text = "Controlytics.ai";
            this.Size = new Size(1200, 700);// ← FULL WINDOW
            
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(245, 245, 220); // #f5f5dc



            SetupUI();
            
            RefreshPorts();
        }
        private void ClearAllFields()
        {
            // Clear logs
            txtResponse.Clear();

            // Clear config fields
            txtDevType.Text = "";
            txtVersion.Text = "";
            txtDeviceId.Text = "";
            txtSleepTime.Text = "";

            // Reset dropdowns to default
            cmbTxPower.SelectedIndex = 0;
            cmbDataRate.SelectedIndex = 0;
            cmbDeviceIdFormat.SelectedIndex = 0; // Hex

            // Optional: Reset raw bytes
            _devIdByte0 = _devIdByte1 = 0;
        }


        private void SetupUI()
        {
            // === Central responsive panel ===
            var centerPanel = new Panel
            {
                AutoSize = false,
                BackColor = Color.Transparent
            };

            // Resize logic — safe and clean
            void UpdateCenterPanel()
            {
                int maxWidth = 900; // Ideal content width
                int horizontalPadding = 70;
                int verticalPadding = 60;

                int panelWidth = Math.Min(maxWidth, this.ClientSize.Width - horizontalPadding);
                int panelHeight = Math.Max(500, this.ClientSize.Height - verticalPadding);

                centerPanel.Size = new Size(panelWidth, panelHeight);
                centerPanel.Location = new Point(
                    (this.ClientSize.Width - panelWidth) / 2,
                    30
                );
            }

            // Attach resize handler
            this.Resize += (s, e) => UpdateCenterPanel();
            UpdateCenterPanel(); // Initial layout

            // === Main layout inside centerPanel ===
            var mainLayout = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false,
                AutoSize = true,
                Padding = new Padding(0)
            };

            var titlePanel = new Panel
            {
                Height = 80,
                Dock = DockStyle.Top,
                BackColor = Color.Transparent
            };

            // === Company Name ===
            var companyNameLabel = new Label
            {
                Text = "Controlytics AI Private Limited",
                Font = new Font("Segoe UI", 30, FontStyle.Bold),
                ForeColor = Color.BlueViolet,
                TextAlign = ContentAlignment.MiddleCenter,

                AutoSize = true,
                Margin = new Padding(40, 0, 0, 40)
            };
            btnViewInfo = CreateGreenButton("View Info", 110);
            btnViewInfo.Location = new Point(titlePanel.Width - 120, 20);
            btnViewInfo.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnViewInfo.Click += (s, e) => ShowInfoPopup();

            titlePanel.Controls.Add(btnViewInfo);
            titlePanel.Controls.Add(companyNameLabel);
            mainLayout.Controls.Add(titlePanel);


            // === COM Port + Refresh ===
            var portFlow = new FlowLayoutPanel
            {
                FlowDirection = FlowDirection.LeftToRight,
                AutoSize = true,
                Margin = new Padding(120, 0, 40, 20)
            };
            cmbPort = new ComboBox { Width = 270,Height =86,Font = new Font("Segoe UI",10) };
            btnRefresh = CreateGreenButton("Refresh Port", 120);
            portFlow.Controls.Add(cmbPort);
            portFlow.Controls.Add(btnRefresh);
            mainLayout.Controls.Add(portFlow);

            // === Main Buttons ===
            var buttonFlow = new FlowLayoutPanel
            {
                FlowDirection = FlowDirection.LeftToRight,
                AutoSize = true,
                Margin = new Padding(120, 0, 40, 25)
            };
            btnConnect = CreateGreenButton("Connect", 100);
            btnClear = CreateGreenButton("Clear", 90);
            btnDisconnect = CreateGreenButton("Disconnect", 120);
            btnGetParams = CreateGreenButton("Get Params", 120);
            btnSetParams = CreateGreenButton("Set Params", 120);
            buttonFlow.Controls.AddRange(new Control[] { btnConnect, btnClear, btnDisconnect, btnGetParams, btnSetParams });
            mainLayout.Controls.Add(buttonFlow);

            // === Config Panel ===
            var configPanel = new TableLayoutPanel
            {
                ColumnCount = 5,
                RowCount = 3,
                AutoSize = true,
                Margin = new Padding(120, 0, 40, 20)
            };

            configPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 170));
            configPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 190));
            configPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 90));
            configPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 150));
            configPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 120));
            for (int i = 0; i < 3; i++)
                configPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 40));

            // Row 0: Device Type & Version
            configPanel.Controls.Add(CreateLabel("Device Type:"), 0, 0);
            txtDevType = CreateTextBox(true); txtDevType.Width = 170;
            configPanel.Controls.Add(txtDevType, 1, 0);
            configPanel.Controls.Add(new Label(), 2, 0);
            configPanel.Controls.Add(CreateLabel("Version:"), 3, 0);
            txtVersion = CreateTextBox(true); txtVersion.Width = 120;
            configPanel.Controls.Add(txtVersion, 4, 0);

            // Row 1: Device ID + Format (TIGHT)
            configPanel.Controls.Add(CreateLabel("Device ID:"), 0, 1);
            var deviceIdPanel = new Panel { Width = 180, Height = 26 };
            txtDeviceId = new TextBox { Width = 120, Height = 26, Location = new Point(0, 0) };
            cmbDeviceIdFormat = new ComboBox { Width = 60, Height = 26, Location = new Point(120, 0) };
            cmbDeviceIdFormat.Items.AddRange(new object[] { "Hex", "Decimal" });
            cmbDeviceIdFormat.SelectedIndex = 0;
            cmbDeviceIdFormat.SelectedIndexChanged += (s, e) => UpdateDeviceIdDisplay();
            deviceIdPanel.Controls.Add(txtDeviceId);
            deviceIdPanel.Controls.Add(cmbDeviceIdFormat);
            configPanel.Controls.Add(deviceIdPanel, 1, 1);
            configPanel.Controls.Add(new Label(), 2, 1);
            configPanel.Controls.Add(CreateLabel("Sleep Time (s):"), 3, 1);
            txtSleepTime = CreateTextBox(false); txtSleepTime.Width = 120;
            configPanel.Controls.Add(txtSleepTime, 4, 1);

            // Row 2: Tx Power & Data Rate
            configPanel.Controls.Add(CreateLabel("Tx Power (dB):[📡]"), 0, 2);
            cmbTxPower = CreateComboBox(0, 7); cmbTxPower.Width = 170;
            configPanel.Controls.Add(cmbTxPower, 1, 2);
            configPanel.Controls.Add(new Label(), 2, 2);
            configPanel.Controls.Add(CreateLabel("Data Rate: 📶"), 3, 2);
            cmbDataRate = CreateComboBox(0, 5);
            configPanel.Controls.Add(cmbDataRate, 4, 2);

            mainLayout.Controls.Add(configPanel);

            // === Debug Button ===
            var configCenterWrapper = new TableLayoutPanel
            {
                ColumnCount = 3,
                RowCount = 1,
                Dock = DockStyle.Top,
                AutoSize = true,
                Margin = new Padding(0, 0, 0, 25)
            };
            configCenterWrapper.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
            configCenterWrapper.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            configCenterWrapper.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
            configCenterWrapper.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            configCenterWrapper.Controls.Add(configPanel, 1, 0);

            var debugFlow = new FlowLayoutPanel
            {
                FlowDirection = FlowDirection.LeftToRight,
                AutoSize = true,
                Margin = new Padding(120, 0, 0, 10)
            };
            btnDebug = CreateGreenButton("Debug Logs", 120);
            btnDebug.Click += (s, e) =>
            {
                _showDebugLogs = !_showDebugLogs;
                btnDebug.Text = _showDebugLogs ? "Hide Debug" : "Debug Logs";
                txtResponse.Visible = _showDebugLogs;
                txtResponse.Height = _showDebugLogs ? 100 : 1;
            };
            mainLayout.Controls.Add(configCenterWrapper);
            debugFlow.Controls.Add(btnDebug);
            mainLayout.Controls.Add(debugFlow);
            

            // === Debug Log Box ===
            txtResponse = new TextBox
            {
                Multiline = true,
                ReadOnly = true,
                ScrollBars = ScrollBars.Vertical,
                Height = 100,
                Width = centerPanel.ClientSize.Width - 20, // Fit inside
                Font = new Font("Consolas", 9),
                BackColor = Color.White,
                Visible = false
            };
            mainLayout.Controls.Add(txtResponse);

            centerPanel.Controls.Add(mainLayout);
            this.Controls.Add(centerPanel);

            // Remove the old statusLabel
            // Add this panel instead:

            var statusPanel = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 25,
                BackColor = Color.FromArgb(240, 240, 240)
            };

            // Website link
            var linkWebsite = new LinkLabel
            {
                Text = "Controlytics.ai",
                Font = new Font("Segoe UI", 9, FontStyle.Regular),
                ForeColor = Color.Blue,
                VisitedLinkColor = Color.Purple,
                LinkBehavior = LinkBehavior.HoverUnderline,
                AutoSize = true,
                Location = new Point(10, 4)
            };
            linkWebsite.LinkClicked += (s, e) =>
            {
                try { System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo("https://controlytics.ai/") { UseShellExecute = true }); }
                catch { MessageBox.Show("Could not open website.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning); }
            };

            // Email link
            var linkEmail = new LinkLabel
            {
                Text = "support@controlytics.ai",
                Font = new Font("Segoe UI", 9, FontStyle.Regular),
                ForeColor = Color.Blue,
                VisitedLinkColor = Color.Purple,
                LinkBehavior = LinkBehavior.HoverUnderline,
                AutoSize = true,
                Location = new Point(linkWebsite.Right + 20, 4) // 20px gap after website
            };
            linkEmail.LinkClicked += (s, e) =>
            {
                try
                {
                    string mailto = "mailto:support@controlytics.ai";
                    System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo(mailto) { UseShellExecute = true });
                }
                catch
                {
                    MessageBox.Show("Could not open email client.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            };

            statusPanel.Controls.Add(linkWebsite);
            statusPanel.Controls.Add(linkEmail);
            this.Controls.Add(statusPanel);

            // === Event Handlers ===
            btnConnect.Click += BtnConnect_Click;
            btnDisconnect.Click += (s, e) => Disconnect();
            btnRefresh.Click += (s, e) => RefreshPorts();
            btnClear.Click += (s, e) => ClearAllFields();
            btnGetParams.Click += (s, e) => FetchConfig();
            btnSetParams.Click += (s, e) => SaveConfig();
        }
        // Helpers
        private Button CreateGreenButton(string text, int width, bool enabled = true)
        {
            var button = new RoundedButton
            {
                Text = text,
                Width = width,
                Enabled = enabled,
                BorderRadius = 8,
                Height = 36 // Ensure all buttons have same height
            };

            return button;
        }



        private Label CreateLabel(string text)
        {
            return new Label
            {
                Text = text,
                TextAlign = ContentAlignment.MiddleRight,
                Font = new Font("Segoe UI", 10),
                AutoSize = true
            };
        }

        private TextBox CreateTextBox(bool readOnly)
        {
            return new TextBox
            {
                Width = 110,
                ReadOnly = readOnly,
                BackColor = readOnly ? Color.WhiteSmoke : Color.White,
                Font = new Font("Segoe UI", 10)
            };
        }

        private ComboBox CreateComboBox(int start, int end)
        {
            var combo = new ComboBox
            {
                Width = 110,
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI", 10)
            };
            for (int i = start; i <= end; i++)
                combo.Items.Add(i.ToString());
            combo.SelectedIndex = 0;
            return combo;
        }
        private void ShowInfoPopup()
        {
            string infoText =
                "📡 Data Rate Mapping:\n" +
                "0 : SF12 - BW125\n" +
                "1 : SF11 - BW125\n" +
                "2 : SF10 - BW125\n" +
                "3 : SF9 - BW125\n" +
                "4 : SF8 - BW125\n" +
                "5 : SF7 - BW125\n\n" +
                "📶 Transmit Power Mapping:\n" +
                "0: 30 dB (Max EIRP)\n" +
                "1: 28 dB (Max EIRP -2)\n" +
                "2: 26 dB (Max EIRP -4)\n" +
                "3: 24 dB (Max EIRP -6)\n" +
                "4: 22 dB (Max EIRP -8)\n" +
                "5: 20 dB (Max EIRP -10)\n" +
                "6: 18 dB (Max EIRP -12)\n" +
                "7: 16 dB (Max EIRP -14)";

            MessageBox.Show(
                this,
                infoText,
                "Device Configuration Info",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );
        }



        // === Serial & Logic ===
        private void RefreshPorts()
        {
            cmbPort.Items.Clear();
            string[] ports = SerialPort.GetPortNames();
            if (ports.Length == 0)
            {
                cmbPort.Items.Add("No COM ports");
            }
            else
            {
                foreach (string port in ports)
                    cmbPort.Items.Add(port.Trim());
            }
            cmbPort.SelectedIndex = 0;
        }

        private void AppendLog(string message)
        {
            if (_showDebugLogs)
            {
                txtResponse.AppendText($"[{DateTime.Now:HH:mm:ss}] {message}{Environment.NewLine}");
                txtResponse.ScrollToCaret();
            }
        }

        private void BtnConnect_Click(object sender, EventArgs e)
        {
            string portName = cmbPort.Text?.Trim();
            if (string.IsNullOrEmpty(portName) || portName.Contains("No COM"))
            {
                AppendLog("No valid COM port selected.");
                return;
            }

            try
            {
                _serialPort = new SerialPort(portName, 9600, Parity.None, 8, StopBits.One)
                {
                    ReadTimeout = 2000,
                    WriteTimeout = 1000
                };
                _serialPort.Open();

                btnConnect.Enabled = false;
                btnDisconnect.Enabled = true;
                btnGetParams.Enabled = true;
                btnSetParams.Enabled = true;
                AppendLog($"Connected to {portName}");
            }
            catch (Exception ex)
            {
                AppendLog($"Error: {ex.Message}");
            }
        }

        private void Disconnect()
        {
            _serialPort?.Close();
            _serialPort = null;
            btnConnect.Enabled = true;
            btnDisconnect.Enabled = false;
            btnGetParams.Enabled = false;
            btnSetParams.Enabled = false;
            AppendLog("Disconnected.");
        }

        private void FetchConfig()
        {
            if (_serialPort?.IsOpen != true)
            {
                AppendLog("Not connected.");
                return;
            }

            try
            {
                _serialPort.DiscardInBuffer();
                _serialPort.Write(new byte[] { 0xA1, 0xA1, 0xA1 }, 0, 3);
                System.Threading.Thread.Sleep(200);

                byte[] buffer = new byte[100];
                int count = _serialPort.Read(buffer, 0, buffer.Length);
                if (count == 0) { AppendLog("No response."); return; }

                AppendLog($"Raw response ({count} bytes): {BitConverter.ToString(buffer, 0, count).Replace("-", " ")}");

                if (count < 25)
                {
                    AppendLog("Response too short (<25 bytes).");
                    return;
                }

                // CRC check
                byte[] payload = new byte[24];
                Array.Copy(buffer, 0, payload, 0, 24);
                byte receivedCrc = buffer[24];
                byte calculatedCrc = Crc8.Calculate(payload);

                if (receivedCrc == calculatedCrc)
                {
                    AppendLog($"CRC: received=0x{receivedCrc:X2}, calculated=0x{calculatedCrc:X2} → Verified");
                }
                else
                {
                    AppendLog($"CRC: received=0x{receivedCrc:X2}, calculated=0x{calculatedCrc:X2} → MISMATCH!");
                    AppendLog("❌ CRC mismatch! Ignoring data.");
                    return;
                }

                // Parse fields
                string deviceType = $"0x{buffer[0]:X2} 0x{buffer[1]:X2}";
                string version = $"{buffer[2]}.{buffer[3]}";
                ushort deviceId = (ushort)((buffer[8] << 8) | buffer[9]);
                uint sleepTime = (uint)((buffer[14] << 24) | (buffer[15] << 16) | (buffer[16] << 8) | buffer[17]);
                byte txPower = buffer[18];
                byte dataRate = buffer[19];

                // Update UI
                txtDevType.Text = deviceType;
                txtVersion.Text = version;
                _devIdByte0 = buffer[8];
                _devIdByte1 = buffer[9];
                UpdateDeviceIdDisplay();
                txtSleepTime.Text = $"{sleepTime}";
                cmbTxPower.SelectedItem = txPower.ToString();
                cmbDataRate.SelectedItem = dataRate.ToString();

                AppendLog("✅ Public config parsed successfully.");
            }
            catch (Exception ex)
            {
                AppendLog($"Parse error: {ex.Message}");
            }
        }

        private void SaveConfig()
        {
            try
            {
                string sleepText = txtSleepTime.Text.Replace(" sec", "").Trim();
                uint sleepTime = uint.Parse(sleepText);

                ushort devId;
                if (cmbDeviceIdFormat.SelectedItem.ToString() == "Hex")
                    devId = ushort.Parse(txtDeviceId.Text.Replace("0x", ""), System.Globalization.NumberStyles.HexNumber);
                else
                    devId = ushort.Parse(txtDeviceId.Text);

                byte txPower = byte.Parse(cmbTxPower.SelectedItem.ToString());
                byte dataRate = byte.Parse(cmbDataRate.SelectedItem.ToString());

                // Build packet
                var header = new byte[] { 0xCA, 0xA0, 0x01, 0x00, 0x00, 0x00, 0x00, 0x00 };
                var pubTag = System.Text.Encoding.ASCII.GetBytes("pub");
                byte[] devIdBytes = { (byte)(devId >> 8), (byte)(devId & 0xFF) };
                byte[] sleepBytes = {
                    (byte)(sleepTime >> 24),
                    (byte)(sleepTime >> 16),
                    (byte)(sleepTime >> 8),
                    (byte)(sleepTime & 0xFF)
                };

                var payload = new byte[27];
                Buffer.BlockCopy(header, 0, payload, 0, 8);
                Buffer.BlockCopy(pubTag, 0, payload, 8, 3);
                Buffer.BlockCopy(devIdBytes, 0, payload, 11, 2);
                Buffer.BlockCopy(sleepBytes, 0, payload, 17, 4);
                payload[21] = txPower;
                payload[22] = dataRate;

                byte crc = Crc8.Calculate(payload);
                var packet = new byte[28];
                Buffer.BlockCopy(payload, 0, packet, 0, 27);
                packet[27] = crc;

                _serialPort?.Write(packet, 0, packet.Length);
                AppendLog($"Sent save command: {BitConverter.ToString(packet).Replace("-", " ")}");
            }
            catch (Exception ex)
            {
                AppendLog($"Save error: {ex.Message}");
            }
        }

        private void UpdateDeviceIdDisplay()
        {
            ushort devId = (ushort)((_devIdByte0 << 8) | _devIdByte1);
            if (cmbDeviceIdFormat.SelectedItem.ToString() == "Hex")
                txtDeviceId.Text = $"0x{devId:X4}";
            else
                txtDeviceId.Text = devId.ToString();
        }
        
    }
}