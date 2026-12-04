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
        static Dictionary<char, int> wpCounts = new Dictionary<char, int>();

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

        static int getPathDistance(string path) {
            char curWP = 'r';
            int totalDist = 0;

            foreach (char nextWP in path) {
                totalDist += possiblePaths[$"{curWP}{nextWP}"];
                curWP = nextWP;
            }

            return totalDist;
        }

        static string nextPathPart(char curWP) {
            string doubledpattern = PATTERN + PATTERN;
            for (int i = doubledpattern.LastIndexOf(curWP); i >= 0; i--) {
                char testWP = doubledpattern[i];
                if (wpCounts[testWP] > 0) {
                    
                    string nextPath = new string(testWP, wpCounts[testWP]);
                    wpCounts[testWP] = 0;
                    curWP = testWP;

                    return nextPath;
                }
            }
            return "";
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

            AocLib.Print($"Total distance of Travel would be: {getPathDistance(input)}");
        }

        public static void Part2(string input) {
            getAllPaths();            

            //get counts of all wp in the path
            foreach (char waypoint in PATTERN) {
                wpCounts.Add(waypoint, input.Count(wp => wp == waypoint));
            }

            string newPath = "";
            char curWP = 'r';

            //see if same wp left and add all remaining
            //if not same remaining then find the next furthest with reamining on the path count
            while (true) {
                string nextPath = nextPathPart(curWP);

                if (nextPath == "") break;

                newPath += nextPath;
                curWP = nextPath[^1];
            }

            //run new path 
            //AocLib.Print($"New path is: {newPath}");
            AocLib.Print($"Total distance of Travel on new path would be: {getPathDistance(newPath)}");


        }

    }
}
