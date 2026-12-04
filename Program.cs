
namespace AoC26
{
    internal class Program
    {
        static string GetInput(string day, bool getReal = false, string subpart = "") {
            if (getReal) subpart = "";

            string dir = Path.GetFullPath(@"..\..\..\inputs\");

            string filePath = $"{dir}{day}{(getReal ? "real" : "test")}{subpart}";
            filePath = File.Exists(filePath + "2.txt") ? $"{filePath}2.txt" : $"{filePath}.txt";

            if (!File.Exists(filePath)) {
                throw new FileNotFoundException();
            }

            string input = File.ReadAllText(filePath);
            if (input.Length < 3) {
                throw new Exception("File Found with NO Data");
            }
            return File.ReadAllText(filePath);
        }

        static void Main(string[] args) {
            //config for each day
            string day = "03";
            int part = 2;
            bool useRealData = true;
            //string[] testSubPart = ["A","B","C","D","E"]; // [""] for nothing
            string[] testSubPart = ["1","2","3","4","5","6","7","8"]; // [""] for nothing
            

            
            //

            //Console.WriteLine(Path.GetFullPath(@"..\..\..\inputs\"));
            //Console.WriteLine(Path.GetFullPath(Assembly.GetExecutingAssembly().GetName().Name));
            //Console.WriteLine(Assembly.GetExecutingAssembly().Location);

            string seperator = "======================================\n";
            Console.Title = $"Day {day} Part {part} using {(useRealData ? "Real" : "Test")}";
            string header = $"{seperator} {Console.Title} Data\n{seperator}";


            AocLib.Print(header);

            var startTime = System.DateTime.Now;
            foreach (string subPart in testSubPart) {
                //Change each day
                Day3.Run(part, GetInput(day, useRealData, subPart));
                //
                if (useRealData) break;
            }

            AocLib.Print($"\n{seperator}Took {System.DateTime.Now - startTime} to complete.\n{seperator}");

            //Console.WriteLine($"{seperator}");

            Console.ReadKey();
        }
    }
}
