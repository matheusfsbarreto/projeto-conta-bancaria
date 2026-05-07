using ContaBancaria.Model;
using ContaBancaria.Repository;
using ContaBancaria.Util;

namespace ContaBancaria.Controller
{
    public class ContaController : ContaRepository
    {
        // armazena todas as contas em memória
        private List<Conta> _listaContas = new List<Conta>();
        private int _numeroContaAtual = 1;

        // propriedades para o JsonHelper acessar
        public List<Conta> ListaContas => _listaContas;
        public int NumeroContaAtual => _numeroContaAtual;

        public void ProcurarTodasAsContas()
        {
            if (_listaContas.Count == 0)
            {
                Console.WriteLine(Cores.TextoAmarelo + "\nNenhuma conta cadastrada!\n" + Cores.Reset);
                return;
            }

            foreach (Conta conta in _listaContas)
            {
                conta.Visualizar();
            }
        }

        public void ProcurarContaPorNumero(int numero)
        {
            Conta? conta = BuscarContaNaLista(numero);

            if (conta == null)
            {
                Console.WriteLine(Cores.TextoVermelho + $"\nConta {numero} não encontrada!\n" + Cores.Reset);
                return;
            }

            conta.Visualizar();
        }

        public void CriarConta(Conta conta)
        {
            _listaContas.Add(conta);
            Console.WriteLine(Cores.TextoVerde + $"\nConta número {conta.Numero} criada com sucesso!\n" + Cores.Reset);
        }

        public void AtualizarConta(Conta conta)
        {
            int indice = _listaContas.FindIndex(c => c.Numero == conta.Numero);

            if (indice < 0)
            {
                Console.WriteLine(Cores.TextoVermelho + "\nConta não encontrada!\n" + Cores.Reset);
                return;
            }

            _listaContas[indice] = conta; 
            Console.WriteLine(Cores.TextoVerde + "\nConta atualizada com sucesso!\n" + Cores.Reset);
        }

        public void DeletarConta(int numero)
        {
            Conta? conta = BuscarContaNaLista(numero);

            if (conta == null)
            {
                Console.WriteLine(Cores.TextoVermelho + $"\nConta {numero} não encontrada!\n" + Cores.Reset);
                return;
            }

            _listaContas.Remove(conta);
            Console.WriteLine(Cores.TextoVerde + $"\nConta {numero} deletada com sucesso!\n" + Cores.Reset);
        }

        public void Sacar(int numero, decimal valor)
        {
            Conta? conta = BuscarContaNaLista(numero);

            if (conta == null)
            {
                Console.WriteLine(Cores.TextoVermelho + $"\nConta {numero} não encontrada!\n" + Cores.Reset);
                return;
            }

            bool sucesso;
            if (conta is ContaCorrente cc)
                sucesso = cc.Sacar(valor);
            else
                sucesso = conta.Sacar(valor);

            if (sucesso)
                Console.WriteLine(Cores.TextoVerde + $"\nSaque de R$ {valor:F2} realizado com sucesso!\n" + Cores.Reset);
        }

        public void Depositar(int numero, decimal valor)
        {
            Conta? conta = BuscarContaNaLista(numero);

            if (conta == null)
            {
                Console.WriteLine(Cores.TextoVermelho + $"\nConta {numero} não encontrada!\n" + Cores.Reset);
                return;
            }

            conta.Depositar(valor);
            Console.WriteLine(Cores.TextoVerde + $"\nDepósito de R$ {valor:F2} realizado com sucesso!\n" + Cores.Reset);
        }

        public void Transferir(int numeroOrigem, int numeroDestino, decimal valor)
        {
            Conta? contaOrigem = BuscarContaNaLista(numeroOrigem);
            Conta? contaDestino = BuscarContaNaLista(numeroDestino);

            if (contaOrigem == null)
            {
                Console.WriteLine(Cores.TextoVermelho + $"\nConta de origem {numeroOrigem} não encontrada!\n" + Cores.Reset);
                return;
            }

            if (contaDestino == null)
            {
                Console.WriteLine(Cores.TextoVermelho + $"\nConta de destino {numeroDestino} não encontrada!\n" + Cores.Reset);
                return;
            }

            bool sacou;
            if (contaOrigem is ContaCorrente cc)
                sacou = cc.Sacar(valor, registrar: false);
            else
                sacou = contaOrigem.Sacar(valor, registrar: false);

            if (!sacou) return;

            contaDestino.Depositar(valor, registrar: false);

            contaOrigem.RegistrarTransferencia("Transferência Enviada", valor, numeroDestino);
            contaDestino.RegistrarTransferencia("Transferência Recebida", valor, numeroOrigem);

            Console.WriteLine(Cores.TextoVerde + $"\nTransferência de R$ {valor:F2} realizada com sucesso!\n" + Cores.Reset);
        }

        private Conta? BuscarContaNaLista(int numero)
        {
            return _listaContas.FirstOrDefault(c => c.Numero == numero);
        }

        public int GerarNumero()
        {
            return _numeroContaAtual++;
        }

        public bool ValidarSenha(int numero, string senha)
        {
            Conta? conta = BuscarContaNaLista(numero);

            if (conta == null)
            {
                Console.WriteLine(Cores.TextoVermelho + $"\nConta {numero} não encontrada!\n" + Cores.Reset);
                return false;
            }

            if (conta.Senha != senha)
            {
                Console.WriteLine(Cores.TextoVermelho + "\nSenha incorreta!\n" + Cores.Reset);
                return false;
            }

            return true;
        }

        public void AlterarSenha(int numero)
        {
            Conta? conta = BuscarContaNaLista(numero);

            if (conta == null)
            {
                Console.WriteLine(Cores.TextoVermelho + $"\nConta {numero} não encontrada!\n" + Cores.Reset);
                return;
            }

            Console.Write("Digite a senha atual: ");
            string senhaAtual = Console.ReadLine() ?? "";

            Console.Write("Digite a nova senha (4 dígitos): ");
            string novaSenha = Console.ReadLine() ?? "";

            Console.Write("Confirme a nova senha: ");
            string confirmacao = Console.ReadLine() ?? "";

            // Verifica se as duas digitações batem
            if (novaSenha != confirmacao)
            {
                Console.WriteLine(Cores.TextoVermelho + "\nAs senhas não coincidem!\n" + Cores.Reset);
                return;
            }

            if (conta.AlterarSenha(senhaAtual, novaSenha))
                Console.WriteLine(Cores.TextoVerde + "\nSenha alterada com sucesso!\n" + Cores.Reset);
        }

        public void ExibirExtrato(int numero)
        {
            Conta? conta = BuscarContaNaLista(numero);

            if (conta == null)
            {
                Console.WriteLine(Cores.TextoVermelho + $"\nConta {numero} não encontrada!\n" + Cores.Reset);
                return;
            }

            Console.WriteLine(Cores.TextoCiano + Cores.Negrito);
            Console.WriteLine("=============================================");
            Console.WriteLine($"       EXTRATO - CONTA Nº {conta.Numero}");
            Console.WriteLine($"       Titular: {conta.Titular}");
            Console.WriteLine("=============================================");
            Console.WriteLine(Cores.Reset);

            if (conta.Historico.Count == 0)
            {
                Console.WriteLine(Cores.TextoAmarelo + "Nenhuma movimentação registrada.\n" + Cores.Reset);
                return;
            }

            foreach (Transacao t in conta.Historico)
            {
                // Define cor de acordo com o tipo da transação
                string cor = t.Tipo.Contains("Recebida") || t.Tipo == "Depósito"
                    ? Cores.TextoVerde
                    : Cores.TextoVermelho;

                Console.WriteLine($"Data/Hora : {t.DataHora:dd/MM/yyyy HH:mm:ss}");
                Console.WriteLine($"Tipo      : {cor}{t.Tipo}{Cores.Reset}");

                // Só mostra a descrição se ela existir
                if (!string.IsNullOrEmpty(t.Descricao))
                    Console.WriteLine($"Detalhe   : {t.Descricao}");

                Console.WriteLine($"Valor     : {cor}R$ {t.Valor:F2}{Cores.Reset}");
                Console.WriteLine($"Saldo pós : R$ {t.SaldoAposTransacao:F2}");
                Console.WriteLine("---------------------------------------------");
            }

            Console.WriteLine(Cores.Negrito + $"Saldo atual: R$ {conta.Saldo:F2}" + Cores.Reset);
            Console.WriteLine("=============================================\n");
        }

        public void CarregarDados(List<Conta> contas, int numeroAtual)
        {
            _listaContas = contas;
            _numeroContaAtual = numeroAtual;
        }
    }

}