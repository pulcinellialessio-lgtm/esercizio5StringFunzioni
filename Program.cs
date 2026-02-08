namespace esercizio5StringFunzioni
{
    internal class Program
    {
        static void es5(string frase)
        {
            frase = frase.ToLower();
            frase = frase.Trim();
            frase = frase.Replace(" ", "");

            char[] array = frase.ToCharArray();

            for(int i = 0; i < array.Length; i++)
            {
                if (array[i] == array[i + array.Length - 1])
                {
                    Console.WriteLine("La frase è palindroma");
                }
                else
                {
                    Console.WriteLine("La frase non è palindroma");
                }
            }


        }
        static void Main(string[] args)
        {
            Console.WriteLine("Dimmi una frase");
            string frase = Convert.ToString(Console.ReadLine());

            es5(frase);
        }
    }
}
