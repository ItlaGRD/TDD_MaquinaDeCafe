using NUnit.Framework;
using MaquinaDeCafe;


namespace MaquinaDeCafeTestProject
{
    [TestFixture]
    public class Test
    {
        [SetUp]
        public void Setup()
        {
        }

        [Test]
        public void deberiaDevolverVerdaderoSiExistenVasos()
        {
            Vaso vasosPeque = new Vaso(2, 10);

            bool resultado = vasosPeque.hasVasos(1);

            Assert.AreEqual(true, resultado);
        }

        [Test]
        public void deberiaDevolverFalsoSiNoExistenVasos()
        {

            Vaso vasosPequenos = new Vaso(1, 10);


            bool resultado = vasosPequenos.hasVasos(2);


            Assert.AreEqual(false, resultado);
        }

        [Test]
        public void deberiaRestarCantidadDeVasoExitosamente()
        {

            Vaso vasosPequenos = new Vaso(5, 10);


            vasosPequenos.giveVasos(3);


            Assert.AreEqual(2, vasosPequenos.CantidadVasos);
        }

        [Test]
        public void deberiaRestarCantidadDeVaso() 
        {
            Vaso vasosPeque = new Vaso(5, 10);

            vasosPeque.giveVasos(1);

            Assert.AreEqual(4, vasosPeque.CantidadVasos);
        } 

    }
}