using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using BankAccountNS; // Si sale en rojo, recuerda el paso de "Agregar Referencia"

namespace BankTests
{
    [TestClass]
    public class BankAccountTests
    {
        [TestMethod]
        public void Debit_WithValidAmount_UpdatesBalance()
        {
            // 1. Preparación (Arrange)
            double beginningBalance = 11.99;
            double debitAmount = 4.55;
            double expected = 7.44;
            BankAccount account = new BankAccount("Mr. Bryan Walton", beginningBalance);

            // 2. Acción (Act)
            account.Debit(debitAmount);

            // 3. Afirmación (Assert)
            double actual = account.Balance;
            Assert.AreEqual(expected, actual, 0.001, "El saldo no se restó correctamente");
        }
    }
}