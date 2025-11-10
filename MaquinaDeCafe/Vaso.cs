using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MaquinaDeCafe
{
    public class Vaso
    {
        private int _cantidadVasos;
        private int _contenido;

        public Vaso(int cantidadVasosInicial, int contenidoOZ)
        {
            this.CantidadVasos = cantidadVasosInicial;
            this.Contenido = contenidoOZ;
        }

        public int CantidadVasos
        {
            get { return _cantidadVasos; }
            set { _cantidadVasos = value; }
        }

        public int Contenido 
        {
            get { return _contenido; }
            set { _contenido = value; }
        }

        public bool hasVasos(int cantidadSolicitada) 
        {
            return this._cantidadVasos >= cantidadSolicitada;
        }

        public bool giveVasos(int cantidadEntregada) 
        {
            if (hasVasos(cantidadEntregada)) 
            {
                this._cantidadVasos -= cantidadEntregada;
                return true;
            }
            return false;
        }
    }
}