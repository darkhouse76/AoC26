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

        static int countSquaredTreeRotate((int x, int y) tgtPos, char[,] treeMap) {
            int count = 0;
            (int x, int y) point1, point2, point3;
            (int x, int y) sizeMax = (maxX, maxY);
            int offsetX, offsetY;
            int maxDist = Math.Max(maxX - tgtPos.x - 1, maxY - tgtPos.y - 1);

            for (int i = maxDist; i > 0; i--) {
                offsetX = i;
                offsetY = 0;                

                for (int j = i - 1; j >= 0; j--) {
                    offsetX--;
                    offsetY++;

                    point1.x = tgtPos.x + offsetX;
                    point1.y = tgtPos.y + offsetY;
                    if (!AocLib.Map.IsInBounds(point1, sizeMax)) { continue; }

                    point2.x = tgtPos.x - offsetY;
                    point2.y = tgtPos.y + offsetX;
                    if (!AocLib.Map.IsInBounds(point2, sizeMax)) { continue; }

                    point3.x = point2.x + offsetX;
                    point3.y = point2.y + offsetY;
                    if (!AocLib.Map.IsInBounds(point3, sizeMax)) { continue; }                    


                    if (treeMap[point1.x, point1.y] != '#' ||
                        treeMap[point2.x, point2.y] != '#' ||
                        treeMap[point3.x, point3.y] != '#' )
                       {
                        continue;
                    }

                    count++;
                }              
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
            var treeMap = AocLib.ParseSimpleCharMap(input);

            maxX = treeMap.GetLength(0);
            maxY = treeMap.GetLength(1);

            int searchCol = (int)Math.Ceiling((float)maxX / 2);
            int searchRow = (int)Math.Ceiling((float)maxY / 2);


            var searchTrees = AocLib.Map.FindAll(treeMap, '#');

            int totalSquares = 0;
            foreach (var tree in searchTrees) {
                totalSquares += countSquaredTreeRotate(tree, treeMap);
            }

            AocLib.Print($"The number of Squared Trees: {totalSquares}");

        }

    }
}
