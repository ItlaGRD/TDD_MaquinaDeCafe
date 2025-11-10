using MaquinaDeCafe;

namespace MaquinaCafeTestProject
{
    public class MaquinaCafeTest
    {
        private Cafetera cafetera;
        private Vaso vasosPeque;
        private Vaso vasosMedianos;
        private Vaso vasosGrande;
        private Azucarero azucarero;
        private MaquinaCafe maquinaDeCafe;

        [SetUp]
        public void Setup()
        {
            cafetera = new Cafetera(50);
            vasosPeque = new Vaso(5, 10);
            vasosMedianos = new Vaso(5, 20);
            vasosGrande = new Vaso(5, 30);
            azucarero = new Azucarero(20);

            maquinaDeCafe = new MaquinaCafe();

            maquinaDeCafe.SetCafetera(cafetera);
            maquinaDeCafe.SetVasosPequeno(vasosPeque);
            maquinaDeCafe.SetVasosMediano(vasosMedianos);
            maquinaDeCafe.SetVasosGrande(vasosGrande);
            maquinaDeCafe.SetAzucarero(azucarero);

        }

        [Test]
        public void deberiaDevolverUnVasoPequeno()
        {
            Vaso vaso = maquinaDeCafe.getTipoVaso("pequeno");
            Assert.AreEqual(maquinaDeCafe.vasosPeque, vaso);
        }

        [Test]
        public void deberiaDevolverUnVasoMediano()
        {
            MaquinaCafe maquinaDeCafe = new MaquinaCafe();

            Vaso vaso = maquinaDeCafe.getTipoVaso("mediano");

            Assert.AreEqual(maquinaDeCafe.vasosPeque, vaso);
        }

        [Test]
        public void deberiaDevolverUnVasoGrande()
        {

            Vaso vaso = maquinaDeCafe.getTipoVaso("grande");

            Assert.AreEqual(maquinaDeCafe.vasosGrandes, vaso);
        }

        [Test]
        public void deberiaDevolverNoHayVasos()
        {
            Vaso vaso = maquinaDeCafe.getTipoVaso("pequeno");
            string resultado = maquinaDeCafe.getVasoDeCafe(vaso, 10, 2);

            Assert.AreEqual("No hay Vasos", resultado);
        }

        [Test]
        public void deberiaDevolverNoHayCafe()
        {
            Cafetera cafetera = new Cafetera(5);
            maquinaDeCafe.SetCafetera(cafetera);

            Vaso vaso = maquinaDeCafe.getTipoVaso("pequeno");
            string resultado = maquinaDeCafe.getVasoDeCafe(vaso, 1, 2);

            Assert.AreEqual("No hay Cafe", resultado);
        }

        [Test]
        public void deberiaDevolverNoHayAzucar() 
        {
            azucarero = new Azucarero(2);
            maquinaDeCafe.SetAzucarero(azucarero);

            Vaso vaso = maquinaDeCafe.getTipoVaso("pequeno");

            string resultado = maquinaDeCafe.getVasoDeCafe(vaso, 1,3);

            Assert.AreEqual("No hay Azucar", resultado);
        }

        [Test]
        public void deberiaRestarCafe() 
        {
            Vaso vaso = maquinaDeCafe.getTipoVaso("pequeno");

            maquinaDeCafe.getVasoDeCafe(vaso, 1, 3);

            int resultado = maquinaDeCafe.getCafetera().CantidadCafe;

            Assert.AreEqual(40, resultado);
        }

        [Test]
        public void deberiaRestarVaso() 
        {
            Vaso vaso = maquinaDeCafe.getTipoVaso("pequeno");

            maquinaDeCafe.getVasoDeCafe(vaso, 1, 3);

            int resultado = maquinaDeCafe.getVasosPequeno().CantidadVasos;

            Assert.AreEqual(4, resultado);
        }

        [Test]
        public void deberiaRestarAzucar() 
        {
            Vaso vaso = maquinaDeCafe.getTipoVaso("pequeno");

            maquinaDeCafe.getVasoDeCafe(vaso, 1, 3);

            int resultado = maquinaDeCafe.getAzucarero().CantidadDeAzucar;

            Assert.AreEqual(17, resultado);

        }

        [Test]
        public void deberiaDevolverFelicitaciones() 
        {
            Vaso vaso = maquinaDeCafe.getTipoVaso("pequeno");

            string resultado = maquinaDeCafe.getVasoDeCafe(vaso, 1, 3);

            Assert.AreEqual("Felicitaciones", resultado);
        }
    }
}
