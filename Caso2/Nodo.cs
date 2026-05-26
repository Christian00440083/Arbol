using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Caso2
{
    internal class Nodo
    {
        private double dato;
        private Nodo sgte;

        public double Dato { get => dato; set => dato = value; }
        internal Nodo Sgte { get => sgte; set => sgte = value; }
    }
}
