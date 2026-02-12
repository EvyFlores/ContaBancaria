namespace ProjetoBase1
{
    internal class ContaBancaria
    {
     
        public decimal Saldo { get; private set; }

        public void Depositar(decimal valor)
        {
            if (valor > 0)
            {
                Saldo += valor;
                Console.WriteLine("Deposito Realizado com Sucesso!");
            }

        }

        public void Sacar(decimal valor)
        {
            if (valor > 0 && valor <= Saldo)
            {
                Saldo -= valor;
                Console.WriteLine("Saque Realizado Com Sucesso!");
            }
            else
            {
                Console.WriteLine("Saldo Insuficiente ou Valor Inválido!");
            }
        }

        public void MostrarSaldo()
        {
            Console.WriteLine($"Saldo Atual: R${Saldo:F2}");
        }
    }
}
