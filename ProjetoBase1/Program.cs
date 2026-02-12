using System;

namespace ProjetoBase1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            ContaBancaria conta = new ContaBancaria();

            int opcao = -1;

            while (opcao != 0)
            {
                Console.WriteLine("Escolha Uma das Opções do Menu: ");
                Console.WriteLine("1 - Depositar");
                Console.WriteLine("2 - Sacar");
                Console.WriteLine("3- Ver Saldo");
                Console.WriteLine("0 - Sair");

                opcao = Convert.ToInt32(Console.ReadLine());

                if (opcao == 1)
                {
                    Console.WriteLine("Digite o Valor Que Deseja Depositar: ");
                    decimal valor = Convert.ToDecimal(Console.ReadLine());
                    conta.Depositar(valor);
                }
                else if (opcao == 2)
                {
                    Console.WriteLine("Digite o Valor que Deseja Sacar: ");
                    decimal valor = Convert.ToDecimal(Console.ReadLine());
                    conta.Sacar(valor);
                }
                else if (opcao == 3)
                {
                    conta.MostrarSaldo();
                }
            }

        }
    }
}
