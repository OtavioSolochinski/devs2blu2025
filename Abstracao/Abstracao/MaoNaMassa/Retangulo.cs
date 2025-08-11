using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Abstracao.MaoNaMassa
{
    internal class Retangulo : Forma
    {
        private const double _NumeroMultiplicador = 2;
        private double Altura { get; set; }
        private double Base { get; set; }
        public Retangulo(double Altura, double Base)
        {
            this.Altura = Altura;

            this.Base = Base;
        }
        
        public override double CalcularPerimetro()
        {
            return (Altura + Base) * _NumeroMultiplicador;
        }
    }
}