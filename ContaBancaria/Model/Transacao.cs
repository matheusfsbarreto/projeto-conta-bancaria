namespace ContaBancaria.Model
{
    public class Transacao
    {
        
        public string Tipo { get; private set; }        // Tipo da movimentação

        public decimal Valor { get; private set; }        // Valor movimentado

        public decimal SaldoAposTransacao { get; private set; }

        public DateTime DataHora { get; private set; }

        public string Descricao { get; private set; }

        public Transacao(string tipo, decimal valor, decimal saldoApos, string descricao = "")
        {
            Tipo = tipo;
            Valor = valor;
            SaldoAposTransacao = saldoApos;
            DataHora = DateTime.Now;
            Descricao = descricao;
        }
    }
}