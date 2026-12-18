namespace ConsoleApp1
{
    internal class Program
    {
        static void Main()
        {
            Console.WriteLine("LOGIN");


            Console.WriteLine("Digite seu nome: ");
            string nome = Console.ReadLine();

            Console.WriteLine("Digite sua senha: ");
            int senha = int.Parse(Console.ReadLine());

            if (senha == 1234)
            {           
                Console.WriteLine("CONECTADO");
            
            }
            else
            {
                Console.WriteLine("SENHA INCORRETA");   
            }
        }
    }
}