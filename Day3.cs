using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace AoC26
{
    internal static class Day3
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
            var treeMap = AocLib.ParseSimpleCharMap(input);            

            //int maxCol = treeMap.GetLength(0);
            //int maxRow = treeMap.GetLength(1);

            int searchCol = (int)Math.Ceiling((float)treeMap.GetLength(0) / 2);
            int searchRow = (int)Math.Ceiling((float)treeMap.GetLength(1) / 2);            


            var searchTrees = AocLib.Map.FindAll(treeMap, '#');
            searchTrees.RemoveAll(tree => (tree.x > searchCol || tree.y > searchRow));



            
                        

        }

        public static void Part2(string input) {


        }

    }
}
