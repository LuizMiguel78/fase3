using System;

public class TransacaoTed : Transacao
{
		public override bool Validar()
    {
        return base.Validar() && _valor > 50000;
    }
}
}
