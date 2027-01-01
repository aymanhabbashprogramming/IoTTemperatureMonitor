using System;
using System.Configuration;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Azure.Devices.Client;
using Newtonsoft.Json;

namespace TemperatureSensor
{
    class Program
    {
        // Connection to IoT Hub
        static DeviceClient deviceClient;

        // Sensor state: kept between calls
        static Random rnd = new Random();
        static double temperature = 22.0;
        static int phase = 0;        // 0 = normal, 1 = rising, 2 = falling
        static int normalCount = 0;  // how many normal messages were sent

        // Control state: changed by commands from the dashboard
        static bool isPaused = false;
        static int intervalMs = 5000;   // default: 5 seconds

        static async Task Main(string[] args)
        {
            // 1) Read the connection string from App.config
            string connectionString = ConfigurationManager.AppSettings["SenderConnectionString"];

            // 2) Connect to IoT Hub as this device
            deviceClient = DeviceClient.CreateFromConnectionString(connectionString, TransportType.Mqtt);

            // 3) Register the commands this device understands
            await deviceClient.SetMethodHandlerAsync("Pause", OnPause, null);
            await deviceClient.SetMethodHandlerAsync("Resume", OnResume, null);
            await deviceClient.SetMethodHandlerAsync("SetInterval", OnSetInterval, null);
            await deviceClient.SetMethodHandlerAsync("Shutdown", OnShutdown, null);

            Console.WriteLine("Sensor started. Sending data to IoT Hub...");

            while (true)
            {
                if (!isPaused)
                {
                    double currentTemperature = GenerateTemperature();   // Generate
                    string json = CreateMessage(currentTemperature);     // Create message
                    await SendMessageAsync(json);                        // Send
                }
                await Task.Delay(intervalMs);                            // Wait
            }
        }

        // Generates the next simulated temperature:
        // normal (around 22) -> rising (to 34) -> falling (back to 22) -> repeat
        static double GenerateTemperature()
        {
            double noise = (rnd.NextDouble() - 0.5) * 0.6;   // between -0.3 and +0.3

            if (phase == 0)          // normal: stay around 22
            {
                temperature = 22 + noise;
                normalCount++;
                if (normalCount >= 5) { phase = 1; normalCount = 0; }
            }
            else if (phase == 1)     // rising: about +1 per message
            {
                temperature += 1.0 + noise;
                if (temperature >= 34) phase = 2;
            }
            else                     // falling: about -1 per message
            {
                temperature -= 1.0 + noise;
                if (temperature <= 22) phase = 0;
            }

            return Math.Round(temperature, 1);
        }

        // Builds the JSON message: device name + temperature + time
        static string CreateMessage(double value)
        {
            var data = new
            {
                deviceId = "TemperatureSensor01",
                temperature = value,
                time = DateTime.UtcNow
            };
            return JsonConvert.SerializeObject(data);
        }

        // Sends the JSON message to IoT Hub
        static async Task SendMessageAsync(string json)
        {
            Message message = new Message(Encoding.UTF8.GetBytes(json));
            message.ContentType = "application/json";
            message.ContentEncoding = "utf-8";

            await deviceClient.SendEventAsync(message);
            Console.WriteLine($"{DateTime.Now:HH:mm:ss}  Sent: {json}");
        }

        // ===== Commands from the dashboard =====

        // Builds the reply sent back to the dashboard
        static MethodResponse Reply(string text, int status = 200)
        {
            string json = JsonConvert.SerializeObject(new { message = text });
            return new MethodResponse(Encoding.UTF8.GetBytes(json), status);
        }

        static Task<MethodResponse> OnPause(MethodRequest request, object context)
        {
            isPaused = true;
            Console.WriteLine("Command: Pause");
            return Task.FromResult(Reply("Paused"));
        }

        static Task<MethodResponse> OnResume(MethodRequest request, object context)
        {
            isPaused = false;
            Console.WriteLine("Command: Resume");
            return Task.FromResult(Reply("Running – every " + (intervalMs / 1000) + " sec"));
        }

        static Task<MethodResponse> OnSetInterval(MethodRequest request, object context)
        {
            int seconds;
            if (!int.TryParse(request.DataAsJson, out seconds) || seconds < 1 || seconds > 60)
                return Task.FromResult(Reply("Invalid interval (1-60 sec)", 400));

            intervalMs = seconds * 1000;
            Console.WriteLine("Command: SetInterval " + seconds + " s");
            return Task.FromResult(Reply("Interval: " + seconds + " sec"));
        }

        static Task<MethodResponse> OnShutdown(MethodRequest request, object context)
        {
            Console.WriteLine("Command: Shutdown");
            // reply first, then close the console after a short delay
            Task.Run(async () => { await Task.Delay(500); Environment.Exit(0); });
            return Task.FromResult(Reply("Shutting down"));
        }
    }
}