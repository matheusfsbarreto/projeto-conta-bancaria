using ContaBancaria.Model;

namespace ContaBancaria.Repository
{
    public interface ContaRepository
    {
        void ProcurarTodasAsContas();
        void ProcurarContaPorNumero(int numero);
        void CriarConta(Conta conta);
        void AtualizarConta(Conta conta);
        void DeletarConta(int numero);
        void Sacar(int numero, decimal valor);
        void Depositar(int numero, decimal valor);
        void Transferir(int numeroOrigem, int numeroDestino, decimal valor);
        bool ValidarSenha(int numero, string senha);
        void AlterarSenha(int numero);
        void ExibirExtrato(int numero);
    }
}