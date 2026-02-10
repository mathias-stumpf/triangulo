using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ativi
{
    public class Triangulo
    {
        public int x { get; set; }
        public int y { get; set; }
        public int z { get; set; }
        public double Perimetro()
        {
           double p = (x + y + z) / 2.0;

            return p;
        }
        public double area ()
        {
            
            double p = Perimetro();
            double a = Math.Sqrt(p*((p-x)*(p-y)*(p-z)));
            return a;

        }
    }
}