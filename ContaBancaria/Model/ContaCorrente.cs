using ContaBancaria.Util;

namespace ContaBancaria.Model
{
    public class ContaCorrente : Conta // herda de Conta
    {
        public decimal Limite { get; private set; }

        public ContaCorrente(int numero, int agencia, string titular, decimal saldo, decimal limite)
            : base(numero, agencia, 1, titular, saldo)
        {
            Limite = limite;
        }

        [Newtonsoft.Json.JsonConstructor]
        public ContaCorrente(int numero, int agencia, string titular, decimal saldo,
                             decimal limite, string senha, List<Transacao> historico)
            : base(numero, agencia, 1, titular, saldo, senha, historico)
        {
            Limite = limite;
        }

        public new bool Sacar(decimal valor, bool registrar = true)
        {
            if (valor <= 0)
            {
                Console.WriteLine("Valor inválido!");
                return false;
            }

            // Conta corrente pode sacar até Saldo + Limite
            if ((Saldo + Limite) < valor)
            {
                Console.WriteLine("Saldo e limite insuficientes!");
                return false;
            }

            Saldo -= valor;
            if (registrar)
                _historico.Add(new Transacao("Saque", valor, Saldo));
            return true;
        }

        public override void Visualizar()
        {
            Console.WriteLine(Cores.TextoAzul + Cores.Negrito);
            Console.WriteLine("=============================================");
            Console.WriteLine("         DADOS DA CONTA CORRENTE            ");
            Console.WriteLine("=============================================");
            Console.WriteLine(Cores.Reset);
            Console.WriteLine($"Número da Conta: {Numero}");
            Console.WriteLine($"Agência: {Agencia}");
            Console.WriteLine($"Tipo: Conta Corrente");
            Console.WriteLine($"Titular: {Titular}");
            Console.WriteLine($"Saldo: R$ {Saldo:F2}");
            Console.WriteLine($"Limite: R$ {Limite:F2}");
            Console.WriteLine("=============================================");
        }
    }
}