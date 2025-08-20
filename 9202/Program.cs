using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _9202
{
    internal class Program
    {
        static void Main(string[] args)
        {
        }

        //1.
        // Is Stack Sorted
        // param : Stack<int>
        // return : bool
        // example: param: TOP <== 1,4,8], return True
        // example: param: TOP <== 1,4,3], return False
        // example: param: TOP <== 1,4,4], return False


        static bool IsStackSorted(Stack<int> s)
        {
            return false;
        }

        //2a.
        //Rotate Stack
        // param : Stack<int>
        // return : void
        // example: param: TOP <== 2,6,3,8], param: TOP <== 6,3,8,2]
        // tip: remove Top and save it

        static void RotateStack(Stack<int> s)
        {

        }

        //2b.
        //Rotate Stack n times
        // param1 : Stack<int>, param2 : int
        // return : void
        // example: param1: TOP <== 2,6,3,8], param2 = 2, param1: TOP <== 3,8,2,6]

        static void RotateStackN(Stack<int> s, int rounds)
        {

        }

        //3a
        //Does the stack have a number which ends with the given digit?
        // param1 : Stack<int>, param2 : int
        // return : bool
        // example: param1: TOP <== 162, 251, 568, 77], param2 = 8, return: True
        // example: param1: TOP <== 162, 251, 568, 77], param2 = 9, return: False

        public static bool IsExist(Stack<int> s, int num)
        {
            return false;

        }

        //3a
        //Do all stack numbers end with the given digit?
        // param1 : Stack<int>, param2 : int
        // return : bool
        // example: param1: TOP <== 162, 252, 562, 72], param2 = 2, return: True
        // example: param1: TOP <== 162, 251, 562, 72], param2 = 2, return: False

        public static bool AllExist(Stack<int> s, int num)
        {
            return false;
        }

        //4
        //Is Palindrom
        //param : Stack<int>
        //return: bool
        //example: param: TOP <== 1, 3, 3, 1], return: true
        //example: param: TOP <== 1, 3, 4, 1], return: false
        //tip: use helper functions we wrote

        static bool IsPalindrom(Stack<int> s)
        {
            return false;

        }




    }
}
