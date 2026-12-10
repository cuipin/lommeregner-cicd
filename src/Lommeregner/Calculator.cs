using System;
using System.Collections.Generic;
using System.Text;

namespace Lommeregner
{
    public class Calculator
    {
        public int Add(int a, int b)
        {
            return a + b;
        }

        /// <summary>Trækker det andet tal fra det første.</summary>
        /// <param name="a">Tallet der trækkes fra.</param>
        /// <param name="b">Tallet der trækkes fra <paramref name="a"/>.</param>
        /// <returns>Differensen <paramref name="a"/> - <paramref name="b"/>.</returns>
        public int Subtract(int a, int b)
        {
            return a - b;
        }
    }
}