using NUnit.Framework;
using MaquinaDeCafe;

namespace MaquinaCafeTestProject
{
    public class AzucareroTest
    {
        private Azucarero azucarero;

        [SetUp]
        public void Setup() 
        {
            azucarero = new Azucarero(10); 
        }

        [Test]
        public void deberiaDevolverVerdaderoSiHaySuficienteAzucar() 
        {
            bool resultado5 = azucarero.hasAzucar(5);

            Assert.AreEqual(true, resultado5);

            bool resultado10 = azucarero.hasAzucar(10);

            Assert.AreEqual(true, resultado10);
        }

        [Test]
        public void deberiaDevolverFalsoSiNoHaySuficienteAzucar() 
        {
            bool resultado = azucarero.hasAzucar(15);

            Assert.AreEqual(false, resultado);
        }

        [Test]
        public void deberiaRestarAzucarAlAzucarero() 
        {
            azucarero.giveAzucar(5);

            Assert.AreEqual(5, azucarero.CantidadDeAzucar);

            azucarero.giveAzucar(2);

            Assert.AreEqual(3, azucarero.CantidadDeAzucar);
        }

    }
}
