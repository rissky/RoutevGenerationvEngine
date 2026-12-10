namespace RouteGenerationEngine
{
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Text.Json;

    namespace NorthRidingLogistics
    {

        // --- Main Application ---

        public class Program
        {
            public static void Main(string[] args)
            {
                RouteSolver solver = new RouteSolver();
                Dataset? currentDataset = null;
                List<Route>? currentRoutes = null;

                bool running = true;

                while (running)
                {
                    Console.WriteLine();
                    Console.WriteLine("=== North Riding Logistics — Route Optimizer ===");
                    Console.WriteLine("1. Load dataset JSON");
                    Console.WriteLine("2. Generate routes");
                    Console.WriteLine("3. Save solution.json");
                    Console.WriteLine("4. Exit");
                    Console.Write("Select an option: ");

                    string? choice = Console.ReadLine()?.Trim();

                    switch (choice)
                    {
                        case "1":
                            Console.Write("Enter dataset filename (default: practice_dataset.json): ");
                            string? inputName = Console.ReadLine()?.Trim();
                            string fileName = string.IsNullOrEmpty(inputName) ? "practice_dataset.json" : inputName;

                            currentDataset = LoadDataset(fileName);
                            currentRoutes = null; // Clear old routes when loading a new dataset

                            if (currentDataset != null)
                            {
                                Console.WriteLine($"Loaded {currentDataset.Parcels.Count} parcels and {currentDataset.Vans.Count} vans.");
                            }
                            break;

                        case "2":
                            if (currentDataset == null)
                            {
                                Console.WriteLine("Load a dataset first (Option 1).");
                                break;
                            }

                            currentRoutes = solver.GenerateRoutes(currentDataset);
                            Console.WriteLine($"Generated {currentRoutes.Count} active van route(s).");
                            break;

                        case "3":
                            if (currentRoutes == null)
                            {
                                Console.WriteLine("Generate routes first (Option 2).");
                                break;
                            }

                            SaveSolution("solution.json", "rossky", currentRoutes);
                            break;

                        case "4":
                            running = false;
                            break;

                        default:
                            Console.WriteLine("Invalid option. Enter 1, 2, 3, or 4.");
                            break;
                    }
                }
            }

            private static Dataset? LoadDataset(string fileName)
            {
                string resolvedPath = ResolvePath(fileName);

                if (!File.Exists(resolvedPath))
                {
                    Console.WriteLine($"ERROR: File not found at {resolvedPath}");
                    return null;
                }

                try
                {
                    string jsonText = File.ReadAllText(resolvedPath);
                    return JsonSerializer.Deserialize<Dataset>(jsonText);
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"ERROR: Could not read dataset: {ex.Message}");
                    return null;
                }
            }

            private static void SaveSolution(string fileName, string teamName, List<Route> routes)
            {
                SolutionOutput output = new SolutionOutput
                {
                    TeamName = teamName,
                    Language = "C#",
                    Routes = routes
                };

                JsonSerializerOptions options = new JsonSerializerOptions
                {
                    WriteIndented = true
                };

                string outputPath = Path.Combine(AppContext.BaseDirectory, fileName);
                string jsonText = JsonSerializer.Serialize(output, options);
                File.WriteAllText(outputPath, jsonText);

                Console.WriteLine($"Saved solution to: {outputPath}");
            }

            private static string ResolvePath(string fileName)
            {
                string appDirPath = Path.Combine(AppContext.BaseDirectory, fileName);
                if (File.Exists(appDirPath))
                {
                    return appDirPath;
                }

                return fileName;
            }
        }
    }

}
