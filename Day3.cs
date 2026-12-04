using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace AoC26
{
    internal static class Day3
    {

        static int maxX;
        static int maxY;

        static int countSquaredTree((int x, int y) tgtPos, char[,] treeMap) {
            int count = 0;

            for (int i = Math.Min(maxX - tgtPos.x - 1, maxY - tgtPos.y - 1); i > 0; i--) {
                if (treeMap[tgtPos.x + i, tgtPos.y] != '#' ||
                    treeMap[tgtPos.x, tgtPos.y + i] != '#' ||
                    treeMap[tgtPos.x + i, tgtPos.y + i] != '#' 
                    ) {

                    continue;
                }

                count++;
            }

            return count;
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
            var treeMap = AocLib.ParseSimpleCharMap(input);            

            maxX = treeMap.GetLength(0);
            maxY = treeMap.GetLength(1);

            int searchCol = (int)Math.Ceiling((float)maxX / 2);
            int searchRow = (int)Math.Ceiling((float)maxY / 2);            


            var searchTrees = AocLib.Map.FindAll(treeMap, '#');
            //searchTrees.RemoveAll(tree => (tree.x > searchCol || tree.y > searchRow));

            int totalSquares = 0;
            foreach (var tree in searchTrees) {
                totalSquares += countSquaredTree(tree, treeMap);
            }

            AocLib.Print($"The number of Squared Trees: {totalSquares}");

        }

        public static void Part2(string input) {


        }

    }
}
