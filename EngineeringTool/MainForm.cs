// MainForm.cs — Public/Private Mode with Radio Buttons
using System;
using System.Drawing;
using System.IO.Ports;
using System.Windows.Forms;

namespace EngineeringTool
{
    public class MainForm : Form
    {
        private ComboBox cmbPort;
        private Button btnConnect, btnDisconnect, btnRefresh, btnClear;
        private TextBox txtResponse;

        private RadioButton radioPublic, radioPrivate;
        private Panel panelPublic, panelPrivate;

        private Button btnDebugPublic;
        private Button btnDebugPrivate;
        private Button btnHelp;


        // Public UI controls
        private TextBox txtDevTypePub, txtVersionPub, txtDeviceId, txtSleepTime;
        private ComboBox cmbTxPower, cmbDataRate, cmbDeviceIdFormat;
        private Button btnGetPublic, btnSetPublic;

        // Private UI controls
        private TextBox txtDevTypePriv, txtVersionPriv, txtTemp1Offset, txtTemp2Offset;
        private ComboBox cmbSensorType, cmbPtType, cmbNoOfWires;
        private Button btnGetPrivate, btnSetPrivate;

        private SerialPort _serialPort;
        private byte _devIdByte0, _devIdByte1; // For Device ID parsing

        public MainForm()
        {
            this.Text = "Engineering Tool - Controlytics.ai";
            this.Size = new Size(1000, 700);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(245, 245, 220); // #f5f5dc



            SetupUI();
            RefreshPorts();
        }

        private void SetupUI()
        {
            // === Centering Container ===
            var centerPanel = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.FromArgb(245, 245, 220),
                AutoScroll = true
            };
            var btnViewInfo = new RoundedButton
            {
                Text = "View Info",
                Width = 100,
                Height = 35,
                BorderRadius = 8,
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                Location = new Point(this.ClientSize.Width - 110, 10)
            };
            btnViewInfo.Click += (s, e) => ShowInfoPopup();
            this.Controls.Add(btnViewInfo);

            // Update position on resize
            this.Resize += (s, e) =>
            {
                btnViewInfo.Location = new Point(this.ClientSize.Width - 110, 10);
            };





            var contentPanel = new FlowLayoutPanel
            {
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false,
                AutoSize = true,
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right,
                MaximumSize = new Size(900, 0),
                Margin = new Padding(0)
            };

            // === Company Name ===
            var companyNameLabel = new Label
            {
                Text = "Controlytics AI Private Limited",
                Font = new Font("Segoe UI", 30, FontStyle.Bold),
                ForeColor = Color.Green,
                TextAlign = ContentAlignment.MiddleCenter,
                AutoSize = true,
                Margin = new Padding(0, 20, 0, 40)
            };
            contentPanel.Controls.Add(companyNameLabel);

            // === COM Port + Refresh ===
            var comPanel = new FlowLayoutPanel
            {
                FlowDirection = FlowDirection.LeftToRight,
                AutoSize = true,
                Margin = new Padding(120, 0, 0, 25)
            };
            cmbPort = new ComboBox { Width = 200 };
            btnRefresh = CreateGreenButton("Refresh Port", 120);
            comPanel.Controls.AddRange(new Control[] { cmbPort, btnRefresh });
            contentPanel.Controls.Add(comPanel);

            // === Action Buttons ===
            var actionPanel = new FlowLayoutPanel
            {
                FlowDirection = FlowDirection.LeftToRight,
                AutoSize = true,
                Margin = new Padding(120, 0, 0, 25)
            };
            btnConnect = CreateGreenButton("Connect", 110);
            btnDisconnect = CreateGreenButton("Disconnect", 110, false);
            btnClear = CreateGreenButton("Clear Log", 110);
            actionPanel.Controls.AddRange(new Control[] { btnConnect, btnDisconnect, btnClear });
            contentPanel.Controls.Add(actionPanel);

            // === Mode Selector ===
            var modePanel = new FlowLayoutPanel
            {
                FlowDirection = FlowDirection.LeftToRight,
                AutoSize = true,
                Margin = new Padding(120, 10, 0, 25)
            };
            radioPublic = new RadioButton { Text = "Public Configuration", Font = new Font("Segoe UI", 10, FontStyle.Bold) };
            radioPrivate = new RadioButton { Text = "Private Configuration", Font = new Font("Segoe UI", 10, FontStyle.Bold) };
            radioPublic.Checked = true;
            radioPublic.CheckedChanged += (s, e) => SwitchMode();
            radioPrivate.CheckedChanged += (s, e) => SwitchMode();
            modePanel.Controls.AddRange(new Control[] { radioPublic, radioPrivate });
            contentPanel.Controls.Add(modePanel);

            // === PUBLIC CONFIG PANEL ===
            panelPublic = new Panel
            {
                AutoSize = false,
                Visible = true,
                Width = 860,
                Padding = new Padding(120, 0, 0, 0)
            };
            var pubTable = new TableLayoutPanel
            {
                ColumnCount = 5,
                RowCount = 3,
                AutoSize = true
            };
            SetupTableColumns(pubTable, new int[] { 130, 110, 70, 160, 110 });
            for (int i = 0; i < 3; i++)
                pubTable.RowStyles.Add(new RowStyle(SizeType.Absolute, 50));

            pubTable.Controls.Add(CreateLabel("Device Type:"), 0, 0);
            txtDevTypePub = CreateTextBox(true);
            pubTable.Controls.Add(txtDevTypePub, 1, 0);
            pubTable.Controls.Add(CreateLabel("Version:"), 3, 0);
            txtVersionPub = CreateTextBox(true);
            pubTable.Controls.Add(txtVersionPub, 4, 0);

            pubTable.Controls.Add(CreateLabel("Device ID:"), 0, 1);
            txtDeviceId = CreateTextBox(false);
            pubTable.Controls.Add(txtDeviceId, 1, 1);
            cmbDeviceIdFormat = new ComboBox { Width = 65, DropDownStyle = ComboBoxStyle.DropDownList };
            cmbDeviceIdFormat.Items.AddRange(new object[] { "Hex", "Decimal" });
            cmbDeviceIdFormat.SelectedIndex = 0;
            cmbDeviceIdFormat.SelectedIndexChanged += (s, e) => UpdateDeviceIdDisplay();
            pubTable.Controls.Add(cmbDeviceIdFormat, 2, 1);
            pubTable.Controls.Add(CreateLabel("Sleep Time (s):"), 3, 1);
            txtSleepTime = CreateTextBox(false);
            pubTable.Controls.Add(txtSleepTime, 4, 1);

            pubTable.Controls.Add(CreateLabel("Tx Power (dB):[📡]"), 0, 2);
            cmbTxPower = CreateComboBoxRange(0, 7);
            pubTable.Controls.Add(cmbTxPower, 1, 2);
            pubTable.Controls.Add(new Label(), 2, 2);
            pubTable.Controls.Add(CreateLabel("Data Rate:[📶]"), 3, 2);
            cmbDataRate = CreateComboBoxRange(0, 5);
            pubTable.Controls.Add(cmbDataRate, 4, 2);

            var pubBtnPanel = new FlowLayoutPanel { FlowDirection = FlowDirection.LeftToRight, AutoSize = true };
            btnGetPublic = CreateGreenButton("Get Params", 110, false);
            btnSetPublic = CreateGreenButton("Set Params", 110, false);
            pubBtnPanel.Controls.AddRange(new Control[] { btnGetPublic, btnSetPublic });

            var pubDebugPanel = new FlowLayoutPanel { FlowDirection = FlowDirection.LeftToRight, AutoSize = true };
            btnDebugPublic = CreateGreenButton("Debug Logs", 120);
            btnDebugPublic.Click += (s, e) => ToggleDebugLogs();
            pubDebugPanel.Controls.Add(btnDebugPublic);

            panelPublic.Controls.Add(pubTable);
            panelPublic.Controls.Add(pubBtnPanel);
            panelPublic.Controls.Add(pubDebugPanel);

            // ✅ Position with 120px offset
            pubTable.Location = new Point(120, 0);
            pubBtnPanel.Location = new Point(120, pubTable.Bottom + 10);
            pubDebugPanel.Location = new Point(120, pubBtnPanel.Bottom + 10);
            panelPublic.Height = pubDebugPanel.Bottom + 10;

            contentPanel.Controls.Add(panelPublic);

            // === PRIVATE CONFIG PANEL ===
            panelPrivate = new Panel
            {
                AutoSize = false,
                Visible = false,
                Width = 860,
                Padding = new Padding(120, 0, 0, 0)
            };
            var privTable = new TableLayoutPanel
            {
                ColumnCount = 4,
                RowCount = 4,
                AutoSize = true
            };
            SetupTableColumns(privTable, new int[] { 130, 110, 130, 110 });
            for (int i = 0; i < 4; i++)
                privTable.RowStyles.Add(new RowStyle(SizeType.Absolute, 50));

            privTable.Controls.Add(CreateLabel("Device Type:"), 0, 0);
            txtDevTypePriv = CreateTextBox(true);
            privTable.Controls.Add(txtDevTypePriv, 1, 0);
            privTable.Controls.Add(CreateLabel("Version:"), 2, 0);
            txtVersionPriv = CreateTextBox(true);
            privTable.Controls.Add(txtVersionPriv, 3, 0);

            privTable.Controls.Add(CreateLabel("Sensor Type:"), 0, 1);
            cmbSensorType = CreateComboBox(new string[] { "RTD", "Thermocouple", "NTC" });
            privTable.Controls.Add(cmbSensorType, 1, 1);
            privTable.Controls.Add(CreateLabel("PT Type:"), 2, 1);
            cmbPtType = CreateComboBox(new string[] { "PT100", "PT1000" });
            privTable.Controls.Add(cmbPtType, 3, 1);

            privTable.Controls.Add(CreateLabel("No. of Wires:"), 0, 2);
            cmbNoOfWires = CreateComboBox(new string[] { "1", "2", "3", "4" });
            privTable.Controls.Add(cmbNoOfWires, 1, 2);
            privTable.Controls.Add(CreateLabel("Temp1 Offset:"), 2, 2);
            txtTemp1Offset = CreateTextBox(false);
            privTable.Controls.Add(txtTemp1Offset, 3, 2);

            privTable.Controls.Add(CreateLabel("Temp2 Offset:"), 2, 3);
            txtTemp2Offset = CreateTextBox(false);
            privTable.Controls.Add(txtTemp2Offset, 3, 3);

            var privBtnPanel = new FlowLayoutPanel { FlowDirection = FlowDirection.LeftToRight, AutoSize = true };
            btnGetPrivate = CreateGreenButton("Get Params", 110, false);
            btnSetPrivate = CreateGreenButton("Set Params", 110, false);
            privBtnPanel.Controls.AddRange(new Control[] { btnGetPrivate, btnSetPrivate });

            var privDebugPanel = new FlowLayoutPanel { FlowDirection = FlowDirection.LeftToRight, AutoSize = true };
            btnDebugPrivate = CreateGreenButton("Debug Logs", 120);
            btnDebugPrivate.Click += (s, e) => ToggleDebugLogs();
            privDebugPanel.Controls.Add(btnDebugPrivate);

            panelPrivate.Controls.Add(privTable);
            panelPrivate.Controls.Add(privBtnPanel);
            panelPrivate.Controls.Add(privDebugPanel);

            // ✅ Position with 120px offset
            privTable.Location = new Point(120, 0);
            privBtnPanel.Location = new Point(120, privTable.Bottom + 10);
            privDebugPanel.Location = new Point(120, privBtnPanel.Bottom + 10);
            panelPrivate.Height = privDebugPanel.Bottom + 10;

            contentPanel.Controls.Add(panelPrivate);

            // === SHARED DEBUG LOG BOX ===
            txtResponse = new TextBox
            {
                Multiline = true,
                ReadOnly = true,
                ScrollBars = ScrollBars.Vertical,
                Width = 850,
                Height = 200,
                Font = new Font("Consolas", 9),
                BackColor = Color.WhiteSmoke,
                Visible = false
            };
            contentPanel.Controls.Add(txtResponse);

            // === Toggle Debug Logs ===
            void ToggleDebugLogs()
            {
                txtResponse.Visible = !txtResponse.Visible;
                btnDebugPublic.Text = txtResponse.Visible ? "Hide Logs" : "Debug Logs";
                btnDebugPrivate.Text = txtResponse.Visible ? "Hide Logs" : "Debug Logs";

                if (radioPublic.Checked)
                    txtResponse.Location = new Point(120, panelPublic.Bottom + 10);
                else
                    txtResponse.Location = new Point(120, panelPrivate.Bottom + 10);
            }

            // === Final Assembly ===
            centerPanel.Controls.Add(contentPanel);

            void UpdateContentPosition()
            {
                if (contentPanel.Parent != null)
                {
                    int centeredX = (centerPanel.ClientSize.Width - contentPanel.Width) / 2;
                    int biasedX = Math.Max(0, centeredX + 50);
                    contentPanel.Location = new Point(biasedX, 20);
                }
            }

            UpdateContentPosition();
            this.Resize += (s, e) => UpdateContentPosition();
            this.Controls.Add(centerPanel);

            // === STATUS BAR (Bottom) ===
            var statusPanel = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 30,
                BackColor = Color.FromArgb(220, 220, 220)
            };

            var linkWebsite = new LinkLabel
            {
                Text = "controlytics.ai",
                AutoSize = true,
                Location = new Point(10, 5),
                Font = new Font("Segoe UI", 9),
                LinkColor = Color.Blue,
                LinkBehavior = LinkBehavior.HoverUnderline,
            };
            linkWebsite.LinkClicked += (s, e) =>
            {
                try { System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo("https://controlytics.ai/") { UseShellExecute = true }); }
                catch { MessageBox.Show("Could not open website", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning); }
            };
            var linkEmail = new LinkLabel
            {
                Text = "support@controlytics.ai",
                Font = new Font("Segoe UI", 9, FontStyle.Regular),
                ForeColor = Color.Blue,
                VisitedLinkColor = Color.Purple,
                LinkBehavior = LinkBehavior.HoverUnderline,
                AutoSize = true,
                Location = new Point(linkWebsite.Right + 20, 4)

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
            btnClear.Click += (s, e) =>
            {
                txtResponse.Clear();

                txtDevTypePub.Text = "";
                txtVersionPub.Text = "";
                txtDeviceId.Text = "";
                txtSleepTime.Text = "";
                cmbTxPower.SelectedIndex = 0;
                cmbDataRate.SelectedIndex = 0;

                // Clear PRIVATE fields
                txtDevTypePriv.Text = "";
                txtVersionPriv.Text = "";
                cmbSensorType.SelectedIndex = 0;
                cmbPtType.SelectedIndex = 0;
                cmbNoOfWires.SelectedIndex = 0;
                txtTemp1Offset.Text = "";
                txtTemp2Offset.Text = "";

            };
            btnGetPublic.Click += (s, e) => FetchPublicConfig();
            btnSetPublic.Click += (s, e) => SavePublicConfig();
            btnGetPrivate.Click += (s, e) => FetchPrivateConfig();
            btnSetPrivate.Click += (s, e) => SavePrivateConfig();

            this.Resize += (s, e) =>
            {
                if (btnHelp != null)
                    btnHelp.Location = new Point(this.ClientSize.Width - 50, 10);
            };


        }



        private void SetupTableColumns(TableLayoutPanel table, int[] widths)
        {
            foreach (int width in widths)
                table.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, width));
        }


        private void SwitchMode()
        {
            bool isPublic = radioPublic.Checked;
            panelPublic.Visible = isPublic;
            panelPrivate.Visible = !isPublic;

            bool connected = _serialPort?.IsOpen == true;
            btnGetPublic.Enabled = isPublic && connected;
            btnSetPublic.Enabled = isPublic && connected;
            btnGetPrivate.Enabled = !isPublic && connected;
            btnSetPrivate.Enabled = !isPublic && connected;

            // Reposition log box if visible
            if (txtResponse.Visible)
            {
                txtResponse.Location = new Point(0, (isPublic ? panelPublic : panelPrivate).Bottom + 10);
            }
        }

        // === UI Helpers ===
        private Button CreateGreenButton(string text, int width, bool enabled = true)
        {
            var button = new RoundedButton
            {
                Text = text,
                Width = width,
                Enabled = enabled,
                BorderRadius = 10,
                Height = 40

            };
            if (!enabled)
            {
                button.BackColor = Color.FromArgb(180, 180, 180);
                button.ForeColor = Color.White;
            }

            return button;


        }

        private Label CreateLabel(string text)
        {
            return new Label
            {
                Text = text,
                TextAlign = ContentAlignment.MiddleRight,
                Font = new Font("Segoe UI", 10),
                AutoSize = true,
                Margin = new Padding(20, 10, 0, 0)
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

        private ComboBox CreateComboBox(string[] items)
        {
            var combo = new ComboBox
            {
                Width = 110,
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI", 10)
            };
            combo.Items.AddRange(items);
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

        private ComboBox CreateComboBoxRange(int start, int end)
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

        // === Device ID Conversion ===
        private void UpdateDeviceIdDisplay()
        {
            // Only update if we have valid bytes from fetch
            if (txtDevTypePub.Text.Length > 0)
            {
                try
                {
                    ushort devId = (ushort)((_devIdByte0 << 8) | _devIdByte1);
                    if (cmbDeviceIdFormat.SelectedItem.ToString() == "Hex")
                        txtDeviceId.Text = $"0x{devId:X4}";
                    else
                        txtDeviceId.Text = devId.ToString();
                }
                catch { /* Ignore if not ready */ }
            }
        }

        // === Serial Management ===
        private void RefreshPorts()
        {
            cmbPort.Items.Clear();
            string[] ports = SerialPort.GetPortNames();
            cmbPort.Items.AddRange(ports.Length == 0 ? new string[] { "No COM ports" } : ports);
            cmbPort.SelectedIndex = 0;
        }

        private void AppendLog(string message)
        {
            if (txtResponse.InvokeRequired)
            {
                txtResponse.Invoke(new Action(() => AppendLog(message)));
                return;
            }
            txtResponse.AppendText($"[{DateTime.Now:HH:mm:ss}] {message}{Environment.NewLine}");
            txtResponse.ScrollToCaret();
        }

        private void BtnConnect_Click(object sender, EventArgs e)
        {
            if (cmbPort.Text.Contains("No COM"))
            {
                AppendLog("No valid COM port selected.");
                return;
            }

            try
            {
                _serialPort = new SerialPort(cmbPort.Text, 9600, Parity.None, 8, StopBits.One)
                {
                    ReadTimeout = 2000,
                    WriteTimeout = 1000
                };
                _serialPort.Open();

                btnConnect.Enabled = false;
                btnDisconnect.Enabled = true;
                SwitchMode(); // Update button states
                AppendLog($"Connected to {cmbPort.Text}");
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
            SwitchMode(); // Disable all action buttons
            AppendLog("Disconnected.");
        }


        // === PUBLIC CONFIG LOGIC ===
        private void FetchPublicConfig()
        {
            if (_serialPort?.IsOpen != true) { AppendLog("Not connected."); return; }

            try
            {
                _serialPort.DiscardInBuffer();
                _serialPort.Write(new byte[] { 0xA1, 0xA1, 0xA1 }, 0, 3);
                System.Threading.Thread.Sleep(200);

                byte[] buffer = new byte[25];
                int read = _serialPort.Read(buffer, 0, 25);
                if (read != 25)
                {
                    AppendLog($"Public: only {read} bytes received");
                    return;
                }

                byte receivedCrc = buffer[24];
                byte calculatedCrc = Crc8.Calculate(buffer, 0, 24);
                if (receivedCrc != calculatedCrc)
                {
                    AppendLog($"❌ Public CRC: got {receivedCrc:X2}, expected {calculatedCrc:X2}");
                }

                txtDevTypePub.Text = $"0x{buffer[0]:X2} 0x{buffer[1]:X2}";
                txtVersionPub.Text = $"{buffer[2]}.{buffer[3]}";
                _devIdByte0 = buffer[8];
                _devIdByte1 = buffer[9];
                ushort devId = (ushort)((_devIdByte0 << 8) | _devIdByte1);
                txtDeviceId.Text = cmbDeviceIdFormat.SelectedItem.ToString() == "Hex" ? $"0x{devId:X4}" : devId.ToString();
                uint sleepTime = (uint)((buffer[14] << 24) | (buffer[15] << 16) | (buffer[16] << 8) | buffer[17]);
                txtSleepTime.Text = sleepTime.ToString();
                cmbTxPower.SelectedItem = buffer[18].ToString();
                cmbDataRate.SelectedItem = buffer[19].ToString();

                AppendLog("✅ Public config loaded.");
            }
            catch (Exception ex)
            {
                AppendLog($"Public fetch error: {ex.Message}");
            }
        }

        private void SavePublicConfig()
        {
            if (_serialPort == null || !_serialPort.IsOpen) { AppendLog("Not connected."); return; }

            try
            {
                ushort devId;
                if (cmbDeviceIdFormat.SelectedItem.ToString() == "Hex")
                    devId = ushort.Parse(txtDeviceId.Text.Replace("0x", ""), System.Globalization.NumberStyles.HexNumber);
                else
                    devId = ushort.Parse(txtDeviceId.Text);

                uint sleepTime = uint.Parse(txtSleepTime.Text);
                byte txPower = byte.Parse(cmbTxPower.SelectedItem.ToString());
                byte dataRate = byte.Parse(cmbDataRate.SelectedItem.ToString());

                byte[] payload = new byte[27];
                payload[0] = 0xCA; payload[1] = 0xA0; payload[2] = 0x01;
                payload[8] = (byte)'p'; payload[9] = (byte)'u'; payload[10] = (byte)'b';
                payload[11] = (byte)(devId >> 8);
                payload[12] = (byte)(devId & 0xFF);
                payload[17] = (byte)(sleepTime >> 24);
                payload[18] = (byte)(sleepTime >> 16);
                payload[19] = (byte)(sleepTime >> 8);
                payload[20] = (byte)(sleepTime & 0xFF);
                payload[21] = txPower;
                payload[22] = dataRate;

                byte crc = Crc8.Calculate(payload, 0, 27);
                byte[] packet = new byte[28];
                Buffer.BlockCopy(payload, 0, packet, 0, 27);
                packet[27] = crc;

                _serialPort.Write(packet, 0, 28);
                System.Threading.Thread.Sleep(800);
                AppendLog("✅ Public config saved.");
            }
            catch (Exception ex)
            {
                AppendLog($"Public save error: {ex.Message}");
            }
        }

        // === PRIVATE CONFIG LOGIC ===
        private void FetchPrivateConfig()
        {
            if (_serialPort?.IsOpen != true) { AppendLog("Not connected."); return; }

            try
            {
                _serialPort.DiscardInBuffer();
                _serialPort.Write(new byte[] { 0xB1, 0xB1, 0xB1 }, 0, 3);
                System.Threading.Thread.Sleep(200);

                byte[] buffer = new byte[24];
                int totalRead = 0;
                int timeout = 2000;
                DateTime start = DateTime.Now;

                while (totalRead < 24 && (DateTime.Now - start).TotalMilliseconds < timeout)
                {
                    if (_serialPort.BytesToRead > 0)
                    {
                        int read = _serialPort.Read(buffer, totalRead, 24 - totalRead);
                        totalRead += read;
                    }
                    else
                    {
                        System.Threading.Thread.Sleep(10);
                    }
                }

                if (totalRead != 24)
                {
                    AppendLog($"Private: only {totalRead} bytes received (expected 24)");
                    return;
                }
                AppendLog($"Raw response ({totalRead} bytes): {BitConverter.ToString(buffer, 0, totalRead).Replace("-", " ")}");

                byte receivedCrc = buffer[23];
                byte calculatedCrc = Crc8.Calculate(buffer, 0, 23);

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

                string devType = $"0x{buffer[0]:X2} 0x{buffer[1]:X2}";
                string version = $"{buffer[2]}.{buffer[3]}";
                byte sensorType = buffer[8];
                bool isPT1000 = buffer[9] != 0;
                byte noOfWires = buffer[10];

                // ✅ PARSE AS BIG-ENDIAN (REVERSE TO LITTLE-ENDIAN FOR BITCONVERTER)
                byte[] temp1Bytes = { buffer[14], buffer[13], buffer[12], buffer[11] }; // Reverse order
                float temp1 = BitConverter.ToSingle(temp1Bytes, 0);

                byte[] temp2Bytes = { buffer[18], buffer[17], buffer[16], buffer[15] }; // Reverse order
                float temp2 = BitConverter.ToSingle(temp2Bytes, 0);

                txtDevTypePriv.Text = devType;
                txtVersionPriv.Text = version;
                cmbSensorType.SelectedIndex = Math.Min(sensorType, (byte)(cmbSensorType.Items.Count - 1));
                cmbPtType.SelectedIndex = isPT1000 ? 1 : 0;
                cmbNoOfWires.SelectedIndex = Math.Min(noOfWires - 1, cmbNoOfWires.Items.Count - 1);
                txtTemp1Offset.Text = temp1.ToString("F2");
                txtTemp2Offset.Text = temp2.ToString("F2");

                AppendLog($"DEBUG: Temp1 bytes: {buffer[11]:X2} {buffer[12]:X2} {buffer[13]:X2} {buffer[14]:X2}");
                AppendLog($"DEBUG: Temp2 bytes: {buffer[15]:X2} {buffer[16]:X2} {buffer[17]:X2} {buffer[18]:X2}");
                AppendLog($"DEBUG: Parsed Temp1 = {temp1:F3}, Temp2 = {temp2:F3}");
                AppendLog("✅ Private config loaded.");
            }
            catch (Exception ex)
            {
                AppendLog($"Private fetch error: {ex.Message}");
            }
        }

        private void SavePrivateConfig()
        {
            if (_serialPort == null || !_serialPort.IsOpen) { AppendLog("Not connected."); return; }

            try
            {
                byte sensorType = (byte)cmbSensorType.SelectedIndex;
                bool isPT1000 = cmbPtType.SelectedIndex == 1;
                byte noOfWires = (byte)(cmbNoOfWires.SelectedIndex + 1);
                float temp1 = float.Parse(txtTemp1Offset.Text);
                float temp2 = float.Parse(txtTemp2Offset.Text);

                AppendLog($"DEBUG: Saving Temp1={temp1:F3}, Temp2={temp2:F3}");

                byte[] payload = new byte[26];
                payload[0] = 0xCA; payload[1] = 0xA0; payload[2] = 0x01;
                payload[8] = (byte)'p'; payload[9] = (byte)'r'; payload[10] = (byte)'i';
                payload[11] = sensorType;
                payload[12] = isPT1000 ? (byte)1 : (byte)0;
                payload[13] = noOfWires;

                // ✅ CONVERT TO BIG-ENDIAN FOR SAVE
                byte[] temp1Le = BitConverter.GetBytes(temp1);
                byte[] temp1Be = { temp1Le[3], temp1Le[2], temp1Le[1], temp1Le[0] };

                byte[] temp2Le = BitConverter.GetBytes(temp2);
                byte[] temp2Be = { temp2Le[3], temp2Le[2], temp2Le[1], temp2Le[0] };

                AppendLog($"DEBUG: Temp1 BE bytes: {temp1Be[0]:X2} {temp1Be[1]:X2} {temp1Be[2]:X2} {temp1Be[3]:X2}");
                AppendLog($"DEBUG: Temp2 BE bytes: {temp2Be[0]:X2} {temp2Be[1]:X2} {temp2Be[2]:X2} {temp2Be[3]:X2}");

                Buffer.BlockCopy(temp1Be, 0, payload, 14, 4);
                Buffer.BlockCopy(temp2Be, 0, payload, 18, 4);

                byte crc = Crc8.Calculate(payload, 0, 26);
                byte[] packet = new byte[27];
                Buffer.BlockCopy(payload, 0, packet, 0, 26);
                packet[26] = crc;

                AppendLog($"DEBUG: Sending private packet: {BitConverter.ToString(packet).Replace("-", " ")}");

                _serialPort.Write(packet, 0, 27);
                System.Threading.Thread.Sleep(1000);
                AppendLog("✅ Private config saved.");
            }
            catch (Exception ex)
            {
                AppendLog($"Private save error: {ex.Message}");
            }
        }

    }
}