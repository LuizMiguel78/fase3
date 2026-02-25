using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Json;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace projeto2fase2
{
    public class ContaBancaria
    {
        public string agencia { get; set; }
        public Cliente Titular { get; set; }
        public string numeroConta { get; set; }
        public decimal saldo { get;private set; }

        public abastract CalcularTarifa();
    }
    public class ContaCorrente : ContaBancaria
    {
        public override void CalcularTarifa()
        {
            public override void CalcularTarifa() => saldo -= 15.00;
    }
    }
}
