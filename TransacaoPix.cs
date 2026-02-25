using System;

public class TransacaoPix : Transacao
{
		public string chavePix { get; set; }

	public override bool Validar()
    {
		return base.Validar() && _valor > 0 && _valor < 10000;
    }
}

