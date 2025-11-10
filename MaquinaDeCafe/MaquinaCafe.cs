using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace MaquinaDeCafe
{
    public class MaquinaCafe
    {
        private Cafetera cafe;
        public Vaso vasosPeque { get; private set; }
        public Vaso vasosMedianos { get; private set; }
        public Vaso vasosGrandes { get; private set; }
        private Azucarero azucar;


        public MaquinaCafe() { 
        }

        public Vaso getTipoVaso(string tipoDeVaso) 
        {
            switch (tipoDeVaso.ToLower()) 
            {
                case "pequeno":
                    return this.vasosPeque;
                case "mediano":
                    return this.vasosMedianos;
                case "grande":
                    return this.vasosGrandes;
                default:
                    return null;
            }

        }

        public int getOzRequerida(string tipoDeVaso)
        {
            switch (tipoDeVaso.ToLower())
            {
                case "pequeno":
                    return 3;
                case "mediano":
                    return 5;
                case "grande":
                    return 7;
                default:
                    return 0;
            }

        }

        public Cafetera getCafetera() 
        {
            return this.cafe;
        }

        public Vaso getVasosPequeno() 
        {
            return this.vasosPeque;
        }

        public Azucarero getAzucarero() 
        {
            return this.azucar;
        }

        public void SetCafetera(Cafetera cafe)
        {
           this.cafe = cafe;
        }

        public void SetVasosPequeno(Vaso vasos)
        {
            this.vasosPeque = vasos;
        }

        public void SetVasosMediano(Vaso vasos)
        {
            this.vasosMedianos = vasos;
        }

        public void SetVasosGrande(Vaso vasos)
        {
            this.vasosGrandes = vasos;
        }

        public void SetAzucarero(Azucarero azucarero)
        {
            this.azucar = azucarero;
        }

        public string getVasoDeCafe(Vaso tipoDeVaso, int cantidadDeVaso, int cantidadDeAzucar) 
        {

            Vaso inventarioVaso = tipoDeVaso;
            int cafeRequeridoOz = inventarioVaso.Contenido * cantidadDeVaso;

            if (inventarioVaso == null ) 
            {
                return $"Error: Tipo de vaso '{tipoDeVaso}' no reconocido.";
            }


            if (!inventarioVaso.hasVasos(cantidadDeVaso)) 
            {
                return "No hay Vasos";
            }

            if (!this.cafe.hasCafe(cafeRequeridoOz)) 
            {
                return "No hay Cafe";
            }

            int azucarRequerida = cantidadDeAzucar * cantidadDeVaso;
            if (!this.azucar.hasAzucar(azucarRequerida)) 
            {
                return "No hay Azucar";
            }

            inventarioVaso.giveVasos(cantidadDeVaso);
            this.cafe.giveCafe(cafeRequeridoOz);
            this.azucar.giveAzucar(azucarRequerida);

            string mensajeAzucar = cantidadDeAzucar > 0 ? $" con {cantidadDeAzucar} cda(s) de azucar." : " sin azucar.";

            return "Felicitaciones";
        }
    }
}
