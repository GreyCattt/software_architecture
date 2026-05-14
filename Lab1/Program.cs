using System;
using DeviceSimulator.Enums;
using DeviceSimulator.Models.Factories;
using DeviceSimulator.Models.Devices;
using DeviceSimulator.Models.Power;
using DeviceSimulator.Models.Software;
using DeviceSimulator.Models.Operations;

namespace DeviceSimulator
{
    internal class Program
    {
        private static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.WriteLine("=== Симуляція роботи комп'ютерної техніки ===\n");

            while (true)
            {
                Console.WriteLine("Оберіть режим запуску:");
                Console.WriteLine("1 - Ввести дані вручну");
                Console.WriteLine("0 - Вихід");

                int mode = ReadInt("Ваш вибір: ", 0, 1);
                Console.WriteLine();

                if (mode == 0)
                {
                    Console.WriteLine("Завершення роботи.");
                    return;
                }

                RunManualMode();

                Console.WriteLine("\nНатисніть Enter, щоб повернутись до головного меню...");
                Console.ReadLine();
                Console.Clear();
                Console.WriteLine("=== Симуляція роботи комп'ютерної техніки ===\n");
            }
        }

        private static void RunManualMode()
        {
            Console.WriteLine("--- Ручне налаштування ---");

            bool mainsActive = ReadYesNo("Електромережа активна? (y/n): ");
            int batteryChoice = ReadInt("Тип батареї смартфона (1 - Phone, 2 - HighCapacity): ", 1, 2);
            var batteryType = batteryChoice == 1 ? BatteryType.Phone : BatteryType.HighCapacity;
            int ramGb = ReadInt("Вкажіть обсяг ОЗП для ПК (GB): ", int.MinValue, int.MaxValue);

            if (ramGb <= 0)
            {
                Console.WriteLine("ПК не буде створено: обсяг ОЗП має бути більшим за 0.");
                return;
            }

            var cityPower = new MainsPower(mainsActive);
            var phoneBattery = new Battery(batteryType);
            bool addGraphicsCard = ReadYesNo("Додати відеокарту RTX 4090 до ПК? (y/n): ");
            bool pcNetwork = ReadYesNo("Підключити ПК до мережі? (y/n): ");
            bool pcAudio = ReadYesNo("Підключити гарнітуру до ПК? (y/n): ");
            bool phoneNetwork = ReadYesNo("Підключити смартфон до мережі? (y/n): ");
            bool phoneAudio = ReadYesNo("Підключити гарнітуру до смартфона? (y/n): ");

            var pc = DeviceFactory.CreateDesktopComputer(
                cityPower,
                addGraphicsCard: addGraphicsCard,
                memoryLabel: $"{ramGb}GB DDR5",
                connectNetwork: pcNetwork,
                connectAudio: pcAudio);

            var phone = DeviceFactory.CreateSmartphone(
                phoneBattery,
                connectNetwork: phoneNetwork,
                connectHeadphones: phoneAudio);

            SubscribeToDeviceEvents(pc);
            SubscribeToDeviceEvents(phone);

            bool downloadWord = ReadYesNo("Завантажити MS Word на ПК? (y/n): ");
            if (downloadWord)
            {
                pc.InstallSoftware(new Software("MS Word", isIntensive: false, requiresNetwork: false, requiresAudio: false));
            }

            bool downloadVideo = ReadYesNo("Завантажити YouTube на ПК і смартфон? (y/n): ");
            if (downloadVideo)
            {
                var videoSoftware = new Software("YouTube", isIntensive: true, requiresNetwork: true, requiresAudio: true);
                pc.InstallSoftware(videoSoftware);
                phone.InstallSoftware(videoSoftware);
            }

            bool downloadGame = ReadYesNo("Завантажити Cyberpunk на ПК? (y/n): ");
            if (downloadGame)
            {
                if (!addGraphicsCard)
                {
                    Console.WriteLine("Попередження: відеокарту не додано. Гру можна завантажити, але запустити її не вийде.");
                }

                pc.InstallSoftware(new Software("Cyberpunk", isIntensive: true, requiresNetwork: false, requiresAudio: true));
            }

            var workOp = new WorkOperation();
            var gameOp = new GameOperation("Cyberpunk", "RTX 4090");
            var videoOp = new VideoOperation();

            while (true)
            {
                Console.WriteLine("\n--- Меню дій ---");
                Console.WriteLine("1 - Робота на ПК");
                Console.WriteLine("2 - Відео на ПК");
                Console.WriteLine("3 - Гра на ПК");
                Console.WriteLine("4 - Робота на смартфоні");
                Console.WriteLine("5 - Відео на смартфоні");
                Console.WriteLine("6 - Вимкнути електромережу");
                Console.WriteLine("7 - Увімкнути електромережу");
                Console.WriteLine("8 - Показати стан ПК (залізо/ПЗ)");
                Console.WriteLine("9 - Показати стан смартфона");
                Console.WriteLine("0 - Завершити ручний режим");

                int action = ReadInt("Оберіть дію: ", 0, 9);
                if (action == 0)
                {
                    Console.WriteLine("Ручний режим завершено.");
                    return;
                }

                if (action == 6)
                {
                    cityPower.SetPowerState(false);
                    Console.WriteLine("Електромережу вимкнено.");
                    continue;
                }

                if (action == 7)
                {
                    cityPower.SetPowerState(true);
                    Console.WriteLine("Електромережу увімкнено.");
                    continue;
                }

                if (action == 8)
                {
                    Console.WriteLine($"\n[{pc.DeviceName}] Обладнання:");
                    foreach (var hw in pc.GetAttachedHardware())
                    {
                        Console.WriteLine($"  - {hw}");
                    }

                    Console.WriteLine($"[{pc.DeviceName}] ПЗ:");
                    foreach (var sw in pc.GetInstalledSoftware())
                    {
                        Console.WriteLine($"  - {sw}");
                    }
                    continue;
                }

                if (action == 9)
                {
                    Console.WriteLine($"\n[{phone.DeviceName}] Стан:");
                    Console.WriteLine($"  - Увімкнений: {(phone.IsOn ? "так" : "ні")}");
                    Console.WriteLine($"  - Є живлення: {(phone.HasPower() ? "так" : "ні")}");

                    double battery = phone.GetBatteryPercentage();
                    if (battery >= 0)
                    {
                        Console.WriteLine($"  - Заряд батареї: {battery:F1}%");
                    }

                    Console.WriteLine($"  - Підключено до мережі: {(phone.IsNetworkConnected() ? "так" : "ні")}");
                    Console.WriteLine($"  - Є аудіо: {(phone.HasAudioDevice() ? "так" : "ні")}");
                    continue;
                }

                double hours = ReadDouble("Тривалість (годин): ", 0.1, 48);
                bool success = action switch
                {
                    1 => workOp.Execute(pc, hours),
                    2 => videoOp.Execute(pc, hours),
                    3 => gameOp.Execute(pc, hours),
                    4 => workOp.Execute(phone, hours),
                    5 => videoOp.Execute(phone, hours),
                    _ => false
                };

                if (!success)
                {
                    Console.WriteLine("Операцію не виконано. Перевірте умови (живлення/мережа/аудіо/обладнання). ");
                }
            }
        }

        private static void SubscribeToDeviceEvents(Device device)
        {
            device.OnStateChanged += (sender, e) =>
            {
                if (sender is Device source)
                {
                    Console.WriteLine($"[{source.DeviceName}] {e.Message}");
                }
            };

            device.OnTurnedOff += (sender, e) =>
            {
                if (sender is Device source)
                {
                    Console.WriteLine($"!!! [{source.DeviceName}] Пристрій вимкнено.");
                }
            };
        }

        private static bool ReadYesNo(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = (Console.ReadLine() ?? string.Empty).Trim().ToLowerInvariant();

                if (input == "y" || input == "yes" || input == "т" || input == "так") return true;
                if (input == "n" || input == "no" || input == "н" || input == "ні") return false;

                Console.WriteLine("Введіть y/n (або так/ні).");
            }
        }

        private static int ReadInt(string prompt, int min, int max)
        {
            while (true)
            {
                Console.Write(prompt);
                string? input = Console.ReadLine();

                if (int.TryParse(input, out int value) && value >= min && value <= max)
                {
                    return value;
                }

                Console.WriteLine($"Введіть ціле число в межах {min}..{max}.");
            }
        }

        private static double ReadDouble(string prompt, double min, double max)
        {
            while (true)
            {
                Console.Write(prompt);
                string? input = Console.ReadLine();

                if (double.TryParse(input, out double value) && value >= min && value <= max)
                {
                    return value;
                }

                Console.WriteLine($"Введіть число в межах {min}..{max}.");
            }
        }

        private static string ReadText(string prompt)
        {
            Console.Write(prompt);
            return (Console.ReadLine() ?? string.Empty).Trim();
        }
    }
}