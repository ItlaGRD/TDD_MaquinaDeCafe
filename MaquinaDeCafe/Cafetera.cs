using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MaquinaDeCafe
{
    public class Cafetera
    {
        private int _cantidadCafe;


        public Cafetera(int contenido) { 
            this._cantidadCafe = contenido;
        }

        public int CantidadCafe 
        {
            get { return _cantidadCafe; }
            set { _cantidadCafe = value; }
        }

        public bool hasCafe(int cantidad)
        {
            return this._cantidadCafe >= cantidad; 
        }

        public bool giveCafe(int cantidadEntregada) 
        {
            if (hasCafe(cantidadEntregada)) 
            {
                this._cantidadCafe -= cantidadEntregada;
                return true;
            }
            return false;
        }
    }
}
