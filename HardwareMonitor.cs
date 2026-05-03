using OpenHardwareMonitor.Hardware;

namespace AK400_Digital
{
    internal class HardwareMonitor : IVisitor, IDisposable
    {
        private Computer computer;
        public Computer Computer => computer;
        public HardwareMonitor()
        {
            computer = new Computer
            {
                IsCpuEnabled = true,
                IsMemoryEnabled = true,
            };
            computer.Open(false);
        }
        public float CpuTemp { get; set; }
        public float CpuUsage { get; set; }
        public float CpuPower { get; set; }

        internal void Refresh()
        {
            //float cpuTemp = 0;
            //float cpuUsage = 0;
            //float cpuPower = 0;
            computer.Accept(this);

            foreach (IHardware hardware in computer.Hardware)
            {
                if (hardware.HardwareType == HardwareType.Cpu)
                {
                    hardware.Update();

                    foreach (ISensor sensor in hardware.Sensors)
                    {
                        if (sensor.Value == null) continue;

                        //if (sensor.SensorType == SensorType.Temperature)
                        //    CpuTemp = sensor.Value ?? 0;

                        if (sensor.SensorType == SensorType.Load && sensor.Name.Contains("Total"))
                            CpuUsage = sensor.Value ?? 0;

                        if (sensor.SensorType == SensorType.Power && sensor.Name.Contains("Package"))
                            CpuPower = sensor.Value ?? 0;
                    }
                    foreach (ISensor sensor in hardware.Sensors)
                    {
                        if (sensor.Value == null) continue;

                        if (sensor.SensorType == SensorType.Temperature)
                        {
                            CpuTemp = sensor.Value ?? 0;
                            break;
                        }
                    }
                }
            }
        }

        public float getCpuTemp()
        {
            float cpuTemp = 0;

            computer.Accept(this);
            // In your main loop:
            var sensor = computer.Hardware.FirstOrDefault(h => h.HardwareType == HardwareType.Cpu)?.Sensors.FirstOrDefault(s => s.SensorType == SensorType.Temperature);
           if(sensor != null) 
            return sensor.Value ?? 0;
            return cpuTemp;
        }

        public float getCpuUsage()
        {
            float cpuUsage = 0;
            computer.Accept(this);
            var sensor = computer.Hardware.FirstOrDefault(h => h.HardwareType == HardwareType.Cpu)?.Sensors.FirstOrDefault(s => s.SensorType == SensorType.Load && s.Name.Contains("Total"));//&& s.Name.Contains("CPU Total")
            if (sensor != null)
                return sensor.Value ?? 0;

            return cpuUsage;
        }

        public float getCpuPower()
        {
            float cpuPower = 0;
            computer.Accept(this);

            foreach (IHardware hardware in computer.Hardware)
            {
                if (hardware.HardwareType == HardwareType.Cpu)
                {
                    hardware.Update();

                    foreach (ISensor sensor in hardware.Sensors)
                    {
                        if (sensor.Value == null) continue;

                        //if (sensor.SensorType == SensorType.Power && sensor.Name.Contains("Package"))
                        //    power = sensor.Value.GetValueOrDefault();

                        if (sensor.SensorType == SensorType.Power && sensor.Name.Contains("Package"))
                            cpuPower = sensor.Value.GetValueOrDefault();
                    }
                }
            }

            return cpuPower;
        }

        public void VisitComputer(IComputer computer) => computer.Traverse(this);
        public void VisitHardware(IHardware hardware) => hardware.Update();
        public void VisitSensor(ISensor sensor) { }
        public void VisitParameter(IParameter parameter) { }
        public void Dispose() => computer.Close();

    }
    public class UpdateVisitor : IVisitor
    {
        public void VisitComputer(IComputer computer)
        {
            computer.Traverse(this);
        }
        public void VisitHardware(IHardware hardware)
        {
            hardware.Update();
            foreach (IHardware subHardware in hardware.SubHardware) subHardware.Accept(this);
        }
        public void VisitSensor(ISensor sensor) { }
        public void VisitParameter(IParameter parameter) { }
    }
}
