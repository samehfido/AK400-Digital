using HidSharp;
using Microsoft.Win32;
using System;
using System.Threading;
using System.Windows.Forms;

namespace AK400_Digital
{
    public partial class Form1 : Form, IDisposable
    {
        // Device IDs (found using Zadig USB driver installer)
        private const int AK400_VENDOR_ID = 0x3633;
        private const int AK400_PRODUCT_ID = 0x8;

        // Display mode constants
        private const string MODE_AUTO = "Auto";
        private const string MODE_CPU_USAGE = "cpuUsage";
        private const string MODE_CPU_TEMP = "cpuTemp";
        private const string MODE_CPU_POWER = "cpuPower";

        // Mixed counter intervals (in seconds)
        private const int MIXED_INTERVAL_USAGE = 2;   // cycles 0-1
        private const int MIXED_INTERVAL_TEMP = 4;    // cycles 2-3
        private const int MIXED_INTERVAL_POWER = 6;   // cycles 4-5

        // Variable for what to show on display
        private string _displayMode = MODE_AUTO;

        const int INTERVAL = 2; // in seconds (unused, kept for compatibility)
        private System.Windows.Forms.Timer? timer;

        bool allowExit = false;

        // Auto-start registry settings
        private bool autoStartEnabled = false;

        private HIDConnect? hid;
        private HardwareMonitor? hw;

        // Thread-safe mixed counter for auto mode cycling
        private volatile int _mixedCounter = 0;

        // Cancellation token for clean thread shutdown
        private CancellationTokenSource? _cancellationTokenSource;

        // Worker thread and running state
        private Thread? workerThread;
        private readonly object _lockObject = new object();

        // main func
        public Form1()
        {
            InitializeComponent();
            this.Load += Form1_Load;
            this.FormClosing += Form1_Close;
            Control.CheckForIllegalCrossThreadCalls = false;
            displayCpuPower.Click += DisplayCpuPower_CheckedChanged;
        }

        private void Form1_Load(object? sender, EventArgs e)
        {
            try
            {
                hid = new HIDConnect();
                hw = new HardwareMonitor();

                if (hid == null || hw == null)
                {
                    statusBar.Text = "Status: Failed to initialize components!";
                    MessageBox.Show("Failed to initialize hardware components. Please check your system.", "Initialization Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                StartApp();
            }
            catch (Exception ex)
            {
                statusBar.Text = "Status: Initialization failed!";
                MessageBox.Show($"An error occurred during initialization:\n\n{ex.Message}", "Initialization Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void StartApp()
        {
            try
            {
                bool ok = hid.Connect(AK400_VENDOR_ID, AK400_PRODUCT_ID);
                if (!ok)
                {
                    statusBar.Text = "Status: Failed to connect!";
                    MessageBox.Show("Failed to connect to the AK400 device. Please ensure it is connected and properly installed.", "Connection Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                statusBar.Text = "Status: Connected";
                label_deviceInfo.Text = hid.GetDeviceInfo();

                StartLoop();
            }
            catch (Exception ex)
            {
                statusBar.Text = "Status: Connection error!";
                MessageBox.Show($"An unexpected error occurred during connection:\n\n{ex.Message}", "Connection Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public void Stop()
        {
            allowExit = true;

            // Stop the worker thread gracefully
            running = false;
            stopEvent?.Set();
            workerThread?.Join(2000);

            // Close HID and hardware connections
            hid?.CloseDevice();
            hw?.Computer?.Close();

            // Dispose managed resources
            stopEvent?.Dispose();
            timer?.Stop();
            timer?.Dispose();
        }

        private bool running;
        private readonly ManualResetEvent stopEvent = new ManualResetEvent(false);

        private void StartLoop()
        {
            try
            {
                running = true;
                stopEvent.Reset();

                workerThread = new Thread(StartWork)
                {
                    IsBackground = true,
                    Name = "AK400-Monitoring-Thread"
                };
                workerThread.Start();
            }
            catch (Exception ex)
            {
                statusBar.Text = "Status: Timer initialization failed!";
                MessageBox.Show($"Failed to initialize monitoring timer:\n\n{ex.Message}", "Timer Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        /// <summary>
        /// Sends data to the HID device based on current display mode.
        /// </summary>
        /// <param name="cpuUsageValue">CPU usage percentage</param>
        /// <param name="cpuTempValue">CPU temperature in Celsius</param>
        /// <param name="cpuPowerValue">CPU power in Watts</param>
        private void SendDataToHID(float cpuUsageValue, float cpuTempValue, float cpuPowerValue)
        {
            if (_displayMode == "cpuUsage")
            {
                label_deviceStatus.Text = "Showing on Display: CPU Usage";
                hid.SendData(cpuUsageValue, 0x4C);
            }
            else if (_displayMode == "cpuTemp")
            {
                label_deviceStatus.Text = "Showing on Display: CPU Temperature";
                hid.SendData(cpuTempValue, 0x13);
            }
            else if (_displayMode == "cpuPower")
            {
                label_deviceStatus.Text = "Showing on Display: CPU Power";
                hid.SendData(cpuPowerValue, 0x4C);
            }
            else if (chkAuto.Checked)
            {
                label_deviceStatus.Text = "Showing on Display: Auto";

                // Cycle through modes every 2 seconds: Usage -> Temp -> Power -> Usage...
                _mixedCounter++;
                int cycleIndex = (_mixedCounter - 1) % 3;

                switch (cycleIndex)
                {
                    case 0: // CPU Usage
                        hid.SendData(cpuUsageValue, 0x4C);
                        break;
                    case 1: // CPU Temperature
                        hid.SendData(cpuTempValue, 0x13);
                        break;
                    case 2: // CPU Power
                        hid.SendData(cpuPowerValue, 0x4C);
                        break;
                }
            }
        }

        private void StartWork()
        {
            try
            {
                while (running)
                {
                    // Check if hardware components are still available
                    if (hw == null || hid == null)
                    {
                        statusBar.Text = "Status: Hardware unavailable!";
                        MessageBox.Show("Hardware components have become unavailable. Please restart the application.", "Hardware Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    hw.Refresh();

                    // Get hardware metrics
                    float cpuUsageValue = hw.CpuUsage;
                    float cpuTempValue = hw.CpuTemp;
                    float cpuPowerValue = hw.CpuPower;

                    // Update UI labels (thread-safe for background thread)
                    label_cpuUsage.Text = $"CPU Usage: {Math.Round(cpuUsageValue)}%";
                    label_cpuTemp.Text = $"CPU Temp: {Math.Round(cpuTempValue)}°C";
                    label_cpuPower.Text = $"CPU Power: {Math.Round(cpuPowerValue)}W";

                    // Send data to HID device based on current mode
                    SendDataToHID(cpuUsageValue, cpuTempValue, cpuPowerValue);

                    // Wait for 1 second before next iteration (controlled by INTERVAL constant)
                    stopEvent.WaitOne(INTERVAL * 1000);
                }
            }
            catch (Exception ex)
            {
                statusBar.Text = "Status: Monitoring error!";
                MessageBox.Show($"An error occurred during monitoring:\n\n{ex.Message}", "Monitoring Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

                // Attempt to reconnect if HID device is disconnected
                try
                {
                    bool ok = hid.Connect(AK400_VENDOR_ID, AK400_PRODUCT_ID);
                    if (ok)
                    {
                        statusBar.Text = "Status: Reconnected";
                        MessageBox.Show("Device reconnected successfully.", "Reconnection", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
                catch
                {
                    // If reconnection fails, show final error message
                    MessageBox.Show("Failed to reconnect. Please restart the application.", "Connection Lost", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        /// <summary>
        /// Handles checkbox changes for CPU monitoring modes.
        /// </summary>
        private void SetDisplayMode(CpuMode newMode)
        {
            try
            {
                // Uncheck all radio buttons and auto mode
                //displayCpuPower.Checked = false;
                //displayCpuTemp.Checked = false;
                //displayCpuUsage.Checked = false;
                chkAuto.Checked = false;

                if (newMode == CpuMode.Usage && !displayCpuUsage.Checked) return;
                if (newMode == CpuMode.Temperature && !displayCpuTemp.Checked) return;
                if (newMode == CpuMode.Power && !displayCpuPower.Checked) return;

                // Update display mode
                _displayMode = newMode.ToString();
                label_deviceStatus.Text = $"Showing on Display: {_displayMode}";

                // Reconnect to HID device with new settings
                if (hid != null && hid.Connect(AK400_VENDOR_ID, AK400_PRODUCT_ID))
                {
                    // Data will be sent in next monitoring cycle
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred while changing display mode:\n\n{ex.Message}", "Display Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void displayCpuUsage_CheckedChanged(object sender, EventArgs e) => SetDisplayMode(CpuMode.Usage);
        private void displayCpuTemp_CheckedChanged(object sender, EventArgs e) => SetDisplayMode(CpuMode.Temperature);
        private void DisplayCpuPower_CheckedChanged(object sender, EventArgs e) => SetDisplayMode(CpuMode.Power);

        private void Form1_Close(object? sender, FormClosingEventArgs e)
        {
            try
            {
                if (!allowExit)
                {
                    e.Cancel = true;
                    this.Hide();
                    notifyIcon1.Visible = true;
                }
            }
            catch (Exception ex)
            {
                // Log error but don't prevent form closing
                statusBar.Text = "Status: Error during close";
            }
        }

        private void notifyIcon1_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            this.Show();
            this.WindowState = FormWindowState.Normal;
            this.ShowInTaskbar = true;
        }

        private void toolStripMenuShow_Click(object sender, EventArgs e)
        {
            this.Show();
            this.WindowState = FormWindowState.Normal;
            this.ShowInTaskbar = true;
        }

        private void toolStripMenuExit_Click(object sender, EventArgs e)
        {
            try
            {
                allowExit = true;

                // Clean up resources before exiting
                if (timer != null)
                {
                    timer.Stop();
                    timer.Dispose();
                }
                Stop();

                Application.Exit();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error during application exit:\n\n{ex.Message}", "Exit Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void toolStripMenuAutoStart_Click(object sender, EventArgs e)
        {
            try
            {
                if (autoStartEnabled)
                {
                    DisableAutoStart();
                    toolStripMenuAutoStart.Text = "Enable Auto-Start";
                }
                else
                {
                    EnableAutoStart();
                    toolStripMenuAutoStart.Text = "Disable Auto-Start";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error toggling auto-start:\n\n{ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CheckAutoStartStatus()
        {
            try
            {
                if (IsAutoStartEnabled())
                {
                    autoStartEnabled = true;
                    toolStripMenuAutoStart.Text = "Disable Auto-Start";
                }
                else
                {
                    autoStartEnabled = false;
                    toolStripMenuAutoStart.Text = "Enable Auto-Start";
                }
            }
            catch (Exception ex)
            {
                // If we can't check, assume it's disabled
                autoStartEnabled = false;
                toolStripMenuAutoStart.Text = "Enable Auto-Start";
            }
        }

        private bool IsAutoStartEnabled()
        {
            try
            {
                Microsoft.Win32.RegistryKey? key = null;

                // Try both possible registry paths for auto-start
                string[] registryPaths = new string[]
                {
                    @"SOFTWARE\Microsoft\Windows\CurrentVersion\Run",
                    @"Software\Microsoft\Windows\CurrentVersion\RunOnce"
                };

                foreach (string path in registryPaths)
                {
                    try
                    {
                        key = Microsoft.Win32.Registry.CurrentUser.OpenSubKey(path);
                        if (key != null && key.GetValue("AK400 Digital") != null)
                        {
                            return true;
                        }
                        key.Dispose();
                    }
                    catch
                    {
                        // Try next path
                        continue;
                    }
                }

                return false;
            }
            catch
            {
                return false;
            }
        }

        private void EnableAutoStart()
        {
            try
            {
                Microsoft.Win32.RegistryKey key = Microsoft.Win32.Registry.CurrentUser.CreateSubKey(
                    @"SOFTWARE\Microsoft\Windows\CurrentVersion\Run");

                // Set the application path as the value
                string appPath = Application.ExecutablePath;
                key.SetValue("AK400 Digital", appPath);

                autoStartEnabled = true;
            }
            catch (Exception ex)
            {
                throw new Exception($"Failed to enable auto-start: {ex.Message}");
            }
        }

        private void DisableAutoStart()
        {
            try
            {
                Microsoft.Win32.RegistryKey? key = Microsoft.Win32.Registry.CurrentUser.OpenSubKey(
                    @"SOFTWARE\Microsoft\Windows\CurrentVersion\Run", writable: true);

                if (key != null)
                {
                    // Remove the auto-start entry
                    key.DeleteValue("AK400 Digital", false);
                    key.Dispose();

                    autoStartEnabled = false;
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Failed to disable auto-start: {ex.Message}");
            }
        }

        private void chkAuto_Click(object sender, EventArgs e)
        {
            if (chkAuto.Checked)
            {
                displayCpuTemp.Checked = false;
                displayCpuUsage.Checked = false;
                displayCpuPower.Checked = false;
                _displayMode = "Auto";
            }
        }

        /// <summary>
        /// Enumeration for CPU monitoring display modes.
        /// </summary>
        private enum CpuMode { Usage, Temperature, Power }

        /// <summary>
        /// Disposes of unmanaged resources and cleans up the application state.
        /// </summary>
        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        /// <summary>
        /// Finalizer to ensure cleanup if Dispose() is not called.
        /// </summary>
        ~Form1()
        {
            Dispose(false);
        }
    }
}