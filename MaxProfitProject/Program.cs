using System;
using System.Collections.Generic;

namespace MaxProfitProject
{
    class Building
    {
        public string Name { get; set; }   // "T", "P", "C"
        public int BuildTime { get; set; }
        public int EarningRate { get; set; }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Enter time units (comma separated, e.g. 7,8,13): ");
            string[] inputs = Console.ReadLine().Split(',');
            List<int> testCases = new List<int>();
            foreach (var s in inputs)
            {
                if (int.TryParse(s.Trim(), out int n))
                    testCases.Add(n);
            }

            // Define buildings
            List<Building> buildings = new List<Building>
            {
                new Building { Name = "T", BuildTime = 5, EarningRate = 1500 }, // Theatre
                new Building { Name = "P", BuildTime = 4, EarningRate = 1000 }, // Pub
                new Building { Name = "C", BuildTime = 10, EarningRate = 3000 } // Commercial Park
            };

            // Solve each test case
            foreach (int n in testCases)
            {
                Solve(buildings, n);
                Console.WriteLine(); // blank line between test cases
            }
        }

        static void Solve(List<Building> buildings, int totalTime)
        {
            int[] dp = new int[totalTime + 1];
            List<List<int[]>> choices = new List<List<int[]>>(totalTime + 1);

            for (int i = 0; i <= totalTime; i++)
                choices.Add(new List<int[]>());

            // Base case: at time=0, no building
            choices[0].Add(new int[3]);  // [T,P,C]

            // Fill DP
            for (int t = 1; t <= totalTime; t++)
            {
                dp[t] = dp[t - 1];
                foreach (var b in buildings)
                {
                    if (t >= b.BuildTime)
                    {
                        int profit = (totalTime - t) * b.EarningRate;
                        int possible = dp[t - b.BuildTime] + profit;

                        if (possible > dp[t])
                        {
                            dp[t] = possible;
                            choices[t].Clear();
                            foreach (var arr in choices[t - b.BuildTime])
                            {
                                var copy = (int[])arr.Clone();
                                if (b.Name == "T") copy[0]++;
                                else if (b.Name == "P") copy[1]++;
                                else copy[2]++;
                                choices[t].Add(copy);
                            }
                        }
                        else if (possible == dp[t])
                        {
                            foreach (var arr in choices[t - b.BuildTime])
                            {
                                var copy = (int[])arr.Clone();
                                if (b.Name == "T") copy[0]++;
                                else if (b.Name == "P") copy[1]++;
                                else copy[2]++;
                                choices[t].Add(copy);
                            }
                        }
                    }
                }
            }

            // ==== Output exactly like PDF ====
            Console.WriteLine($"Time Unit: {totalTime}");
            Console.WriteLine($"Earnings: ${dp[totalTime]}");
            Console.WriteLine("Solutions");

            var uniqueSolutions = new HashSet<string>();
            int solNum = 1;
            foreach (var sol in choices[totalTime])
            {
                string key = $"T: {sol[0]} P: {sol[1]} C: {sol[2]}";
                if (!uniqueSolutions.Contains(key))
                {
                    Console.WriteLine($"{solNum}. {key}");
                    solNum++;
                    uniqueSolutions.Add(key);
                }
            }
        }
    }
}
