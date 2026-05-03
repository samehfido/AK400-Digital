using HidSharp;
 
namespace AK400_Digital
{
    internal class HIDConnect
    {
        private HidDevice? device;
        private HidStream? stream;
        private byte[] BYTES = new byte[64];

        public HidDevice? Device => device;

        public bool Connect(int VendorID, int ProductID)
        {
            device = DeviceList.Local.GetHidDeviceOrNull(VendorID, ProductID);
            //var device1 = HidLibrary.HidDevices.Enumerate(0x00003633, 0x00000008).FirstOrDefault();
            //var device2 = HidLibrary.HidDevices.Enumerate(0x3633, 0x000A,0x00001);

            if (device != null && device.TryOpen(out stream))
            {
                return true;
            }
            return false;
        }

        public void CloseDevice() {
            if (device == null)
                return; //"No device connected";
            if (stream == null) return;
            stream.Close();

            Connect(0, 0); // Close HID connection
        }

        public string GetDeviceInfo()
        {
            if (device == null)
                return "No device connected";

            return
                $"Manufacturer: {device.GetManufacturer()}\n" +
                $"Product: {device.GetProductName()}\n" +
                $"VID: {device.VendorID}\n" +
                $"PID: {device.ProductID}";
        }

        /// <summary>
        /// Send Data to the HID device // status = byte value. 19 for °C // 35 for °F // 76 for Usage
        /// </summary>
        /// <param name="data">floating value of usage/temp</param>
        /// <param name="status">byte value. 19 for °C // 35 for °F // 76 for Usage</param>
        public void SendData(float data, byte status, bool warning_alarm = false)
        {
            if (stream == null) return;

            int value = (int)data;
            byte alarm = 0;
            //string valueStr = value.ToString("D3");

            if (warning_alarm)
            {
                alarm = 1;
            }

            // Bytes for device
            BYTES[0] = 0x10; // The "Magic" Report ID
            BYTES[1] = status; // 19 for °C // 35 for °F // 76 for Usage

            //BYTES[2] = (byte)Math.Clamp(value / 10, 1, 10); // Status bar
            BYTES[2] = (byte)((value / 100) % 10); // Hundreds
            BYTES[3] = (byte)((value / 10) % 10); // Tens
            BYTES[4] = (byte)(value % 10); // Ones
            BYTES[5] = alarm; // Alarm off (0 / 1)

            stream.Write(BYTES);
        }

        public void UpdateCoolerDisplay(float value, byte status, bool mixed)
        {
            // 1. Locate the device
            //var loader = DeviceList.Local;
            //var device = loader.GetHidDevices(vendorId: 0x3434, productId: 0x0001).FirstOrDefault();
            if (stream == null) return;
            if (device != null )
            {
                //value = value == 0 ? 0.1f : 0;
                // 1. Convert value to a 3-digit padded string (e.g., 45 becomes "045")
                //string valueStr =  value.ToString("D3");
                // using (stream)
                {
                    // Extract digits mathematically
                    byte hundreds = (byte)((value / 100) % 10);
                    byte tens = (byte)((value / 10) % 10);
                    byte ones = (byte)(value % 10);

                    // 2. Prepare the 64-byte data packet
                    byte[] buffer = new byte[64];

                    // DeepCool Protocol typically uses the first few bytes for commands
                    buffer[0] = 0x00; // Report ID
                    //buffer[1] = mixed ? (byte)0x12 : (byte)0x10; // Start/Command Byte (Example) 0x10 (Temp Only) or 0x12 (Mixed)
                    buffer[1] = 0x12; // Start/Command Byte (Example)
                    //buffer[2] =  mixed ? (byte)0x01 : (byte)0x02; // Status bar

                    buffer[2] = (byte)50;  // Actual temperature
                    buffer[3] = (byte)20; // Actual usage

                    // 2. Assign digits to the specific byte offsets you identified
                    // We subtract '0' (ASCII 48) to get the actual integer value (0-9)
                    //buffer[3] = hundreds; // Hundreds digit
                    //buffer[4] = tens; // Tens digit
                    //buffer[5] = ones; // Ones digit
                    //buffer[6] = 0x01; // Unit (0x01 for Celsius, 0x02 for Fahrenheit)

                    // 3. Send to device
                    stream.Write(buffer);
                }
            }
            
        }
    }
}
