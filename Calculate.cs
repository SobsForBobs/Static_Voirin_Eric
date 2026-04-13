using System;
using System.Collections.Generic;
using System.Text;

namespace Static_Voirin_Eric
{
    static class Calculate
    {

        public static float result = 0.0f;

        static Calculate()
        {
            result = 0.0f;
        }


        public static int Add(int x, int y)
        {
            return x + y;
        }


        public static int Subtract(int x, int y)
        {
            return x - y;
        }


        public static int Multiply(int x, int y)
        {
            return x * y;
        }


        public static int Div(int x, int y)
        {
            return x / y;
        }

        // FLOAT

        public static float Add(float x, float y)
        {
            return x + y;
        }


        public static float Subtract(float x, float y)
        {
            return x - y;
        }


        public static float Multiply(float x, float y)
        {
            return x * y;
        }


        public static float Div(float x, float y)
        {
            return x / y;
        }
    }
}
