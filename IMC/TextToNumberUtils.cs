/**
 * RIVERA ANDRADE JORGE
 */
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IMC
{
    internal class TextToNumberUtils
    {
        public static int ParseInt(string text)
        {
            int value;
            if (!int.TryParse(text, out value))
            {
                throw new FormatException("El valor insertado no es un entero");
            }
            return value;
        }

        public static double ParseDouble(string text)
        {
            double value;
            if (!double.TryParse(text, out value))
            {
                throw new FormatException("El valor insertado no es un número decimal");
            }
            return value;
        }

        public static float ParseFloat(string text)
        {
            float value;
            if (!float.TryParse(text, out value))
            {
                throw new FormatException("El valor insertado no es un número decimal");
            }
            return value;
        }
    }
}
