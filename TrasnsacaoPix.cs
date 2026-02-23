using System;

public class TrasnsacaoPix : Transacao
{
		public string chavePix { get; set; }

	public override bool Validar()
    {
		return _valor > 0 && _valor < 10000;
    }
}

