using System;

public class TransacaoTed : Transacao
{
		public override bool Validar()
    {
        return _valor > 50000;
    }
}
}
