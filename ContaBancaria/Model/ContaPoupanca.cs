using ContaBancaria.Util;

namespace ContaBancaria.Model
{
    public class ContaPoupanca : Conta
    {
        public int AniversarioSaque { get; private set; }

        public ContaPoupanca(int numero, int agencia, string titular, decimal saldo, int aniversarioSaque)
            : base(numero, agencia, 2, titular, saldo)
        {
            AniversarioSaque = aniversarioSaque;
        }

        [Newtonsoft.Json.JsonConstructor]
        public ContaPoupanca(int numero, int agencia, string titular, decimal saldo,
                             int aniversarioSaque, string senha, List<Transacao> historico)
            : base(numero, agencia, 2, titular, saldo, senha, historico)
        {
            AniversarioSaque = aniversarioSaque;
        }

        public override void Visualizar()
        {
            Console.WriteLine(Cores.TextoVerde + Cores.Negrito);
            Console.WriteLine("=============================================");
            Console.WriteLine("         DADOS DA CONTA POUPANÇA            ");
            Console.WriteLine("=============================================");
            Console.WriteLine(Cores.Reset);
            Console.WriteLine($"Número da Conta: {Numero}");
            Console.WriteLine($"Agência: {Agencia}");
            Console.WriteLine($"Tipo: Conta Poupança");
            Console.WriteLine($"Titular: {Titular}");
            Console.WriteLine($"Saldo: R$ {Saldo:F2}");
            Console.WriteLine($"Aniversário: Dia {AniversarioSaque}");
            Console.WriteLine("=============================================");
        }
    }
}