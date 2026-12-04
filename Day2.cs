using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.Intrinsics.Arm;
using System.Text;
using System.Threading.Tasks;

namespace AoC26
{
    internal static class Day2
    {


        const string PATTERN = "roygbv";
        

        static Dictionary<string,int> possiblePaths = new Dictionary<string,int>();

        static int getTravelDist(char startWP, char endWP) {
            string doubledpattern = PATTERN + PATTERN;
            int distance = 0;

            for (int i = doubledpattern.IndexOf(startWP) + 1; i < doubledpattern.Length; i++) {
                distance++;
                if (doubledpattern[i] == endWP) {
                    return distance;
                }
            }

            return -1;
        }

        static void getAllPaths() {          

            foreach (char waypointStart in PATTERN) {
                foreach (char waypointEnd in PATTERN) {
                    string curPath = $"{waypointStart}{waypointEnd}";                    
                    if (!possiblePaths.ContainsKey(curPath)) {
                        possiblePaths.Add(curPath, getTravelDist(waypointStart, waypointEnd));
                    }
                }
            }

        }



        public static void Run(int part, string input) {
            switch (part) {
                case 1:
                    Part1(input);
                    break;
                case 2:
                    Part2(input);
                    break;
            }
        }

        public static void Part1(string input) {
            getAllPaths();

            char curWP = 'r';
            int totalDist = 0;

            foreach (char nextWP in input) {
                totalDist += possiblePaths[$"{curWP}{nextWP}"];
                curWP = nextWP;
            }

            AocLib.Print($"Total distance of Travel would be: {totalDist}");

        }

        public static void Part2(string input) {


        }

    }
}
