using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace projeto2fase2
{
    public class Transacao
    {
        private decimal _valor { get; set; }
        public decimal valor {
            get { return _valor; } set
            {
                if (value > 0)
                    _valor = value;
                else
                    Console.WriteLine("Erro: Valor Invalido");
            }
        }
        public DateTime data { get; set; }
        public string tipo { get; set; }
        public string contaOrigem{ get; set; }
        public string contaDestino{ get; set; }

        public virtual bool Validar()
        {
            return _valor > 0;
        }
    }
}
