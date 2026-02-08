namespace EserciziFunzioni7
{
    internal class Program
    {
        static string ContaCaratteri(string frase, char carattere)
        {
            int contatore = 0;
            string fraseMinuscola = frase.ToLower();
            string risultato;
            char[] frasespezzettata = frase.ToCharArray();
            for (int i = 0; i <= frasespezzettata.Length; i++)
            {
                if (carattere == frasespezzettata[i])
                {
                    contatore++;
                }
            }
            risultato = "il carattere " + carattere + " compare " + contatore + " volte nella frase";
            return risultato;



        }
        static void Main(string[] args)
        {
            Console.WriteLine("Progetto 7 Funzioni 08/02/2026");
            Console.WriteLine("Inserisci una frase:");
            string frase = Console.ReadLine();
            Console.WriteLine("Inserisci un carattere da contare:");
            char carattere = Console.ReadLine();
            string risultato = ContaCaratteri(frase, carattere);
            Console.WriteLine(risultato);


        }
    }
}
