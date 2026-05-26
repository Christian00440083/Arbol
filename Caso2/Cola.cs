using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Caso2
{
    internal class Cola
    {
        Nodo pri;
        Nodo ulti;
        public Cola()
        {
            pri = null;
            ulti = null;
        }
        public void Encolar(double valor)
        {
                if (BuscarEncolar(valor)) Console.WriteLine("El dato YA EXISTE en la cola");
                else
                {
                    if (valor < 0) Console.WriteLine("El valor debe de ser POSITIVO");
                    else
                    {
                        Nodo nuevo = new Nodo();
                        nuevo.Dato = valor;
                        if (pri == null)
                        {
                            pri = nuevo;
                            ulti = nuevo;
                            ulti.Sgte = null;
                        }
                        else
                        {
                            ulti.Sgte = nuevo;
                            ulti = nuevo;
                            ulti.Sgte = null;
                        }
                    }
                }
   
        }
        public void Desencolar()
        {
            if (pri == null) Console.WriteLine("La Cola esta VACIA");
            else pri = pri.Sgte;
        }
        public void Listar()
        {
            int cant = Cantidad();
            if (cant < 8) Console.WriteLine("Ingrese MINIMO 8 valores");
            else
            {
                if (pri == null) Console.WriteLine("La cola esta VACIA");
                {
                    Nodo actual = pri;
                    while (actual != null)
                    {
                        Console.WriteLine("- " + actual.Dato);
                        actual = actual.Sgte;
                    }
                }
            }
        }
        public int Cantidad()
        {
            int cant = 0;
            Nodo actual = pri;
            while(actual != null)
            {
                cant++;
                actual = actual.Sgte;
            }
            return cant;
        }
        public void Modificar(double v1, double v2)
        {

            Nodo actual = pri;
            while(actual != null)
            {
                if (actual.Dato == v1)
                {
                    if (BuscarEncolar(v2)) Console.WriteLine("El dato YA EXISTE en la cola");
                    else
                    {
                        if (v2 < 0) Console.WriteLine("El valor debe de ser POSITIVO");
                        else actual.Dato = v2;
                    }
                }
                actual = actual.Sgte;
            }
        }
        public bool BuscarEncolar(double valor)
        {
            Nodo actual = pri;
            while(actual != null)
            {
                if (actual.Dato == valor) return true;
                actual = actual.Sgte;
            }
            return false;
        }
    }
}
