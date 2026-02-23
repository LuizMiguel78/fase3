using projeto2fase2;

internal class Program
{
    private static void Main(string[] args)
    {
        TransacaoPix meuPix = new TransacaoPix();

        meuPix.valor = 15000;
        meuPix.chavePix = "contanto@gemini.com";

        TransacaoTed meuTed = new TransacaoTed();
            meuTed.valor = 6000;

        Console.WriteLine($"PIX de R$ {meuPix.valor} é válido? {meuPix.Validar()}");
        Console.WriteLine($"TED de R$ {meuTed.valor}  é válido {meuTed.Validar()} ");
    }
}