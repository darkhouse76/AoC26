using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace AoC26
{
    internal static class Day1
    {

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

            var IDs = AocLib.parseInputToInt(input, "\r\n");

            Dictionary<int, int> ID_amounts = [] ;

            foreach (var ID in IDs) {
                if (ID_amounts.ContainsKey(ID)) {
                    ID_amounts[ID]++;
                    continue;
                }

                ID_amounts.Add(ID, 1);
            }                                 

            List<int> topIDs = [-1,-1,-1];
            List<int> topAmts = [0,0,0];

            foreach (var (ID, amounts) in ID_amounts) {
                for (int i = 0; i < topIDs.Count; i++) {
                    if (amounts > topAmts[i]) {
                        topAmts.Insert(i, amounts);
                        topAmts.RemoveAt(3);
                        topIDs.Insert(i, ID);
                        topIDs.RemoveAt(3);
                        break;
                    }
                }
            }




                       

            AocLib.Print($"The ID Multiplied for Part 1: {topIDs[0] * topIDs[1] * topIDs[2]}");

        }

        public static void Part2(string input) {

            var IDs = AocLib.parseInputToInt(input, "\r\n");

            Dictionary<int, int> ID_amounts = [];

            foreach (var ID in IDs) {
                if (ID_amounts.ContainsKey(ID)) {
                    ID_amounts[ID]++;
                    continue;
                }

                ID_amounts.Add(ID, 1);
            }

            List<int> smallIDs = [-1, -1, -1];
            List<int> smallAmts = [int.MaxValue, int.MaxValue, int.MaxValue];

            foreach (var (ID, amounts) in ID_amounts) {
                for (int i = 0; i < smallIDs.Count; i++) {
                    if (amounts < smallAmts[i]) {
                        smallAmts.Insert(i, amounts);
                        smallAmts.RemoveAt(3);
                        smallIDs.Insert(i, ID);
                        smallIDs.RemoveAt(3);
                        break;
                    }
                }
            }

            AocLib.Print($"The ID Multiplied for Part 2: {smallIDs[0] * smallIDs[1] * smallIDs[2]}");

        }

    }
}
