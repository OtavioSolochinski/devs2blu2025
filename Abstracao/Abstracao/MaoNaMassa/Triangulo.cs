using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Abstracao.MaoNaMassa
{
    internal class Triangulo : Forma
    {
        private double Lado1 { get; set; }
        private double Lado2 { get; set; }
        private double Lado3 { get; set; }
        public Triangulo(double lado1, double lado2, double lado3)
        {
            Lado1 = lado1;
            Lado2 = lado2;
            Lado3 = lado3;
        }

        public override double CalcularPerimetro()
        {
            return Lado1 + Lado2 + Lado3;
        }
    }
}
