using ContaBancaria.Controller;
using ContaBancaria.Model;
using ContaBancaria.Util;

namespace ContaBancaria
{
    public class Menu
    {
        private ContaController _controller = new ContaController();

        public void Iniciar()
        {
            CarregarDados();

            int opcao = -1;

            while (opcao != 0)
            {
                ExibirMenu();

                if (!int.TryParse(Console.ReadLine(), out opcao))
                    opcao = -1;

                Console.WriteLine();
                ProcessarOpcao(opcao);
            }
        }

        private void ExibirMenu()
        {
            Console.Clear();
            Console.WriteLine(Cores.TextoCiano + Cores.Negrito);
            Console.WriteLine("=============================================");
            Console.WriteLine("                BANCO - MENU                 ");
            Console.WriteLine("=============================================");
            Console.WriteLine(Cores.Reset);
            Console.WriteLine("--- Consultas ---");
            Console.WriteLine("1 - Listar todas as Contas");
            Console.WriteLine("2 - Buscar Conta por Número");
            Console.WriteLine("3 - Extrato");
            Console.WriteLine();
            Console.WriteLine("--- Cadastro ---");
            Console.WriteLine("4 - Criar Conta Corrente");
            Console.WriteLine("5 - Criar Conta Poupança");
            Console.WriteLine("6 - Atualizar Conta");
            Console.WriteLine("7 - Deletar Conta");
            Console.WriteLine();
            Console.WriteLine("--- Operações ---");
            Console.WriteLine("8 - Sacar");
            Console.WriteLine("9 - Depositar");
            Console.WriteLine("10 - Transferir");
            Console.WriteLine();
            Console.WriteLine("--- Configurações ---");
            Console.WriteLine("11 - Alterar Senha");
            Console.WriteLine();
            Console.WriteLine("0 - Sair");
            Console.WriteLine("=============================================");
            Console.Write("\nDigite a opção: ");
        }

        private void ProcessarOpcao(int opcao)
        {
            switch (opcao)
            {
                case 1: ListarContas(); break;
                case 2: BuscarConta(); break;
                case 3: ExibirExtrato(); break;
                case 4: CriarContaCorrente(); break;
                case 5: CriarContaPoupanca(); break;
                case 6: AtualizarConta(); break;
                case 7: DeletarConta(); break;
                case 8: Sacar(); break;
                case 9: Depositar(); break;
                case 10: Transferir(); break;
                case 11: AlterarSenha(); break;
                case 0:
                    Console.WriteLine(Cores.TextoAmarelo + "\nAté logo!\n" + Cores.Reset);
                    break;
                default:
                    Console.WriteLine(Cores.TextoVermelho + "Opção inválida!\n" + Cores.Reset);
                    Pausar();
                    break;
            }
        }


        private void ListarContas()
        {
            _controller.ProcurarTodasAsContas();
            Pausar();
        }
        private void BuscarConta()
        {
            Console.Write("Digite o número da conta: ");
            if (int.TryParse(Console.ReadLine(), out int numero))
                _controller.ProcurarContaPorNumero(numero);
            else
                Console.WriteLine(Cores.TextoVermelho + "Número inválido!" + Cores.Reset);
            Pausar();
        }
        private void ExibirExtrato()
        {
            Console.Write("Digite o número da conta: ");
            int numero = LerInteiro();

            if (ValidarSenha(numero))
                _controller.ExibirExtrato(numero);

            Pausar();
        }

        //
        private void CriarContaCorrente()
        {
            Console.Write("Digite o número da Agência: ");
            int agencia = LerAgencia();
            Console.Write("Digite o nome do Titular: ");
            string titular = LerTexto();
            Console.Write("Digite o Saldo inicial: R$ ");
            decimal saldo = LerDecimal();
            Console.Write("Digite o Limite: R$ ");
            decimal limite = LerDecimal();

            _controller.CriarConta(
                new ContaCorrente(_controller.GerarNumero(), agencia, titular, saldo, limite)
            );
            Salvar();
            Pausar();
        }
        private void CriarContaPoupanca()
        {
            Console.Write("Digite o número da Agência: ");
            int agencia = LerAgencia();
            Console.Write("Digite o nome do Titular: ");
            string titular = LerTexto();
            Console.Write("Digite o Saldo inicial: R$ ");
            decimal saldo = LerDecimal();
            Console.Write("Digite o Aniversário (dia do mês 1-31): ");
            int aniversario = LerDia();

            _controller.CriarConta(
                new ContaPoupanca(_controller.GerarNumero(), agencia, titular, saldo, aniversario)
            );
            Salvar();
            Pausar();
        }
        private void AtualizarConta()
        {
            Console.Write("Digite o número da conta a atualizar: ");
            int numero = LerInteiro();
            Console.Write("Digite o tipo (1-Corrente / 2-Poupança): ");
            int tipo = LerInteiro();
            Console.Write("Digite o número da Agência: ");
            int agencia = LerAgencia();
            Console.Write("Digite o novo nome do Titular: ");
            string titular = LerTexto();
            Console.Write("Digite o novo Saldo: R$ ");
            decimal saldo = LerDecimal();

            if (tipo == 1)
            {
                Console.Write("Digite o novo Limite: R$ ");
                decimal limite = LerDecimal();
                _controller.AtualizarConta(
                    new ContaCorrente(numero, agencia, titular, saldo, limite)
                );
            }
            else
            {
                Console.Write("Digite o Aniversário (dia 1-31): ");
                int ani = LerDia();
                _controller.AtualizarConta(
                    new ContaPoupanca(numero, agencia, titular, saldo, ani)
                );
            }
            Salvar();
            Pausar();
        }
        private void DeletarConta()
        {
            Console.Write("Digite o número da conta a deletar: ");
            int numero = LerInteiro();

            Console.Write("Tem certeza que deseja deletar? (S/N): ");
            string confirmacao = Console.ReadLine() ?? "";

            if (confirmacao.ToUpper() == "S")
            {
                _controller.DeletarConta(numero);
                Salvar();
            }
            else
            {
                Console.WriteLine(Cores.TextoAmarelo + "\nOperação cancelada.\n" + Cores.Reset);
            }
            Pausar();
        }

        //
        private void Sacar()
        {
            Console.Write("Digite o número da conta: ");
            int numero = LerInteiro();

            if (ValidarSenha(numero))
            {
                Console.Write("Digite o valor do saque: R$ ");
                decimal valor = LerDecimal();
                _controller.Sacar(numero, valor);
                Salvar();
            }
            Pausar();
        }
        private void Depositar()
        {
            Console.Write("Digite o número da conta: ");
            int numero = LerInteiro();

            if (ValidarSenha(numero))
            {
                Console.Write("Digite o valor do depósito: R$ ");
                decimal valor = LerDecimal();
                _controller.Depositar(numero, valor);
                Salvar();
            }
            Pausar();
        }
        private void Transferir()
        {
            Console.Write("Conta de ORIGEM: ");
            int origem = LerInteiro();

            if (ValidarSenha(origem))
            {
                Console.Write("Conta de DESTINO: ");
                int destino = LerInteiro();
                Console.Write("Valor a transferir: R$ ");
                decimal valor = LerDecimal();
                _controller.Transferir(origem, destino, valor);
                Salvar();
            }
            Pausar();
        }

        // 
        private void AlterarSenha()
        {
            Console.Write("Digite o número da sua conta: ");
            int numero = LerInteiro();
            _controller.AlterarSenha(numero);
            Salvar();
            Pausar();
        }

        // Json
        private void CarregarDados()
        {
            var (contasSalvas, numeroAtual) = JsonHelper.Carregar();
            if (contasSalvas != null)
            {
                _controller.CarregarDados(contasSalvas, numeroAtual);
                Console.WriteLine(Cores.TextoVerde +
                    $"\n{contasSalvas.Count} conta(s) carregada(s) com sucesso!\n"
                    + Cores.Reset);
                Thread.Sleep(1200);
            }
        }
        private void Salvar()
        {
            JsonHelper.Salvar(_controller.ListaContas, _controller.NumeroContaAtual);
        }

        // 
        private bool ValidarSenha(int numeroConta)
        {
            Console.Write("Digite sua senha: ");
            string senha = Console.ReadLine() ?? "";
            return _controller.ValidarSenha(numeroConta, senha);
        }
        private void Pausar()
        {
            Console.WriteLine("\nPressione Enter para continuar...");
            Console.ReadLine();
        }

        private int LerInteiro()
        {
            while (true)
            {
                if (int.TryParse(Console.ReadLine(), out int valor))
                    return valor;
                Console.Write(Cores.TextoVermelho + "Valor inválido! Digite novamente: " + Cores.Reset);
            }
        }
        private decimal LerDecimal()
        {
            while (true)
            {
                if (decimal.TryParse(Console.ReadLine(), out decimal valor) && valor >= 0)
                    return valor;
                Console.Write(Cores.TextoVermelho + "Valor inválido! Digite novamente: " + Cores.Reset);
            }
        }
        private int LerAgencia()
        {
            while (true)
            {
                int agencia = LerInteiro();
                if (agencia > 0) return agencia;
                Console.Write(Cores.TextoVermelho + "Agência inválida! Digite novamente: " + Cores.Reset);
            }
        }
        private int LerDia()
        {
            while (true)
            {
                int dia = LerInteiro();
                if (dia >= 1 && dia <= 31) return dia;
                Console.Write(Cores.TextoVermelho + "Dia inválido! Digite entre 1 e 31: " + Cores.Reset);
            }
        }
        private string LerTexto()
        {
            while (true)
            {
                string texto = Console.ReadLine() ?? "";
                if (!string.IsNullOrWhiteSpace(texto)) return texto;
                Console.Write(Cores.TextoVermelho + "Campo obrigatório! Digite novamente: " + Cores.Reset);
            }
        }
    }
}