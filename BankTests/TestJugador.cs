using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using BankAccountNS;

namespace BankTests
{
    [TestClass]
    public class TestJugador
    {
        // 1. Verificar nombre "Ash"
        [TestMethod]
        public void Test_NombreAsignadoCorrectamente()
        {
            Jugador j = new Jugador("Ash");
            Assert.AreEqual("Ash", j.GetNombre());
        }

        // 2. Añadir oro
        [TestMethod]
        public void Test_AnyadirOroCorrectamente()
        {
            Jugador j = new Jugador("Ash");
            j.AnyadirOro(50);
            Assert.AreEqual(50, j.GetOro());
        }

        // 3. Quitar vida
        [TestMethod]
        public void Test_QuitarVidaCorrectamente()
        {
            Jugador j = new Jugador("Ash"); // Empieza con 100
            j.QuitarVida(20);
            Assert.AreEqual(80, j.GetVida());
        }

        // 4. Verificar NPC inicial es false
        [TestMethod]
        public void Test_NpcInicialEsFalse()
        {
            Jugador j = new Jugador("Ash");
            Assert.IsFalse(j.IsNpc());
        }

        // 5. Asignar NPC pasa a true
        [TestMethod]
        public void Test_AsignarNpcPasaATrue()
        {
            Jugador j = new Jugador("Ash");
            j.AsignarNPC();
            Assert.IsTrue(j.IsNpc());
        }

        // 6. Asignar y desasignar NPC
        [TestMethod]
        public void Test_DesasignarNpcVuelveAFalse()
        {
            Jugador j = new Jugador("Ash");
            j.AsignarNPC();
            j.DesasignarNPC();
            Assert.IsFalse(j.IsNpc());
        }

        // 7. Quitar más oro del disponible (Excepción)
        [TestMethod]
        [ExpectedException(typeof(ArgumentOutOfRangeException))]
        public void Test_QuitarMasOro_LanzaExcepcion()
        {
            Jugador j = new Jugador("Ash"); // Oro = 0
            j.QuitarOro(10);
        }

        // 8. Quitar resistencia cuando no es posible (Excepción)
        [TestMethod]
        [ExpectedException(typeof(ArgumentOutOfRangeException))]
        public void Test_QuitarResistenciaImposible_LanzaExcepcion()
        {
            Jugador j = new Jugador("Ash"); // Resistencia inicial = 50
            j.QuitarResistencia(); // 40
            j.QuitarResistencia(); // 30
            j.QuitarResistencia(); // 20
            j.QuitarResistencia(); // 10
            j.QuitarResistencia(); // Aquí saltará el error porque será <= 10
        }

        // 9. Cambiar nombre a null (Excepción)
        [TestMethod]
        [ExpectedException(typeof(ArgumentNullException))]
        public void Test_CambiarNombreNull_LanzaExcepcion()
        {
            Jugador j = new Jugador("Ash");
            j.CambiarNombre(null);
        }

        // 10. Crear jugador con nombre null (Excepción)
        [TestMethod]
        [ExpectedException(typeof(ArgumentNullException))]
        public void Test_CrearJugadorNull_LanzaExcepcion()
        {
            Jugador j = new Jugador(null);
        }

        // 11. NPC true e intentar añadir resistencia (Excepción)
        [TestMethod]
        [ExpectedException(typeof(Exception))]
        public void Test_AnyadirResistenciaANpc_LanzaExcepcion()
        {
            Jugador j = new Jugador("Ash");
            j.AsignarNPC();
            j.AnyadirResistencia();
        }
    }
}