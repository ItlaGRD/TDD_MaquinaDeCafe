using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MaquinaDeCafe
{
    public class Azucarero
    {
        private int _cantidadDeAzucar;

        public Azucarero(int azucarInicial) 
        {
            this._cantidadDeAzucar = azucarInicial;
        }

        public int CantidadDeAzucar 
        {
            get { return _cantidadDeAzucar; }
            set { _cantidadDeAzucar = value; }
        }

        public bool hasAzucar(int cantidadDeAzucar) 
        {
            return this._cantidadDeAzucar >= cantidadDeAzucar;
        }

        public bool giveAzucar(int cantidadEntrega) 
        {
            if (hasAzucar(cantidadEntrega)) 
            {
                this._cantidadDeAzucar -= cantidadEntrega;
                return true;
            }
            return false;

        }
    }
}
