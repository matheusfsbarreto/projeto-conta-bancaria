namespace ContaBancaria.Model
{
    public abstract class Conta
    {
        public int Numero { get; private set; }
        public int Agencia { get; private set; }
        public int Tipo { get; private set; }  // 1 = Corrente, 2 = Poupança
        public string Titular { get; private set; }
        public decimal Saldo { get; protected set; }
        public string Senha { get; private set; }
        
        protected List<Transacao> _historico = new List<Transacao>();
        public IReadOnlyList<Transacao> Historico => _historico;

        // Construtor
        public Conta(int numero, int agencia, int tipo, string titular, decimal saldo)
        {
            Numero = numero;
            Agencia = agencia;
            Tipo = tipo;
            Titular = titular;
            Saldo = saldo;
            Senha = "1234";
        }

        // Construtor JSON
        [Newtonsoft.Json.JsonConstructor]
        public Conta(int numero, int agencia, int tipo, string titular, decimal saldo,
                     string senha, List<Transacao> historico)
        {
            Numero = numero;
            Agencia = agencia;
            Tipo = tipo;
            Titular = titular;
            Saldo = saldo;
            Senha = senha;
            _historico = historico ?? new List<Transacao>();
        }

        public bool Sacar(decimal valor, bool registrar = true)
        {
            if (valor <= 0)
            {
                Console.WriteLine("Valor inválido para saque!");
                return false;
            }

            if (Saldo < valor)
            {
                Console.WriteLine("Saldo insuficiente!");
                return false;
            }

            Saldo -= valor; // Saldo = Saldo - valor
            if (registrar)
                _historico.Add(new Transacao("Saque", valor, Saldo));
            return true;
        }

        public void Depositar(decimal valor, bool registrar = true)
        {
            if (valor <= 0)
            {
                Console.WriteLine("Valor inválido para depósito!");
                return;
            }
            Saldo += valor; // Saldo = Saldo + valor
            if (registrar)
                _historico.Add(new Transacao("Depósito", valor, Saldo));
        }

        public void RegistrarTransferencia(string tipo, decimal valor, int numeroConta)
        {
            string descricao = tipo == "Transferência Enviada"
                ? $"Transferência enviada para conta {numeroConta}"
                : $"Transferência recebida da conta {numeroConta}";

            _historico.Add(new Transacao(tipo, valor, Saldo, descricao));
        }

        public bool AlterarSenha(string senhaAtual, string novaSenha)
        {
            if (senhaAtual != Senha)
            {
                Console.WriteLine("Senha atual incorreta!");
                return false;
            }

            if (novaSenha.Length != 4 || !novaSenha.All(char.IsDigit))
            {
                Console.WriteLine("A nova senha deve ter exatamente 4 dígitos numéricos!");
                return false;
            }

            Senha = novaSenha;
            return true;
        }

        public abstract void Visualizar();
    }
}