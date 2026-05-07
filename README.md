# 🏦 Projeto Conta Bancária C#

Sistema bancário simples desenvolvido em C# com foco na aplicação dos conceitos de **Orientação a Objetos**,
como herança, abstração, encapsulamento e interfaces. 
Projeto desenvolvido durante o programa **Acelera Maker - Montreal**.

---

## 🚀 Funcionalidades

- ✅ Criar Conta Corrente e Conta Poupança
- ✅ Listar todas as contas cadastradas
- ✅ Buscar conta por número
- ✅ Atualizar dados de uma conta
- ✅ Deletar conta com confirmação
- ✅ Realizar saques (com validação de saldo e limite)
- ✅ Realizar depósitos
- ✅ Realizar transferências entre contas
- ✅ Histórico de transações por conta
- ✅ Extrato detalhado com data, hora e saldo pós-operação
- ✅ Sistema de senha numérica por conta
- ✅ Alterar senha com confirmação
- ✅ Persistência de dados em arquivo JSON
- ✅ Menu interativo, colorido e categorizado no terminal

---

## 🗂️ Estrutura do Projeto

```
ContaBancaria/
│
├── 📁 Model/
│   ├── Conta.cs              # Classe base para os tipos de conta;
│   ├── ContaCorrente.cs      # Conta Corrente com limite (Cheque-Especial);
│   ├── ContaPoupanca.cs      # Conta Poupança com dia do aniversário;
│   └── Transacao.cs          # Movimentações financeiras entre contas;
│
├── 📁 Repository/
│   └── ContaRepository.cs    # Interface com os métodos do sistema;
│
├── 📁 Controller/
│   └── ContaController.cs    # Implementação da interface;
│
├── 📁 Util/
│   ├── Cores.cs              # Utilitário com as cores do terminal;
│   └── JsonHelper.cs         # Responsável pela persistência dos dados em JSON;
│
├── Menu.cs                   # Menu principal;
├── Program.cs                # Ponto de partida do programa;
└── contas.json               # Gerado automaticamente ao criar a primeira conta;
```

---

## 🧱 Conceitos de POO Aplicados

| Conceito | Onde foi aplicado |
|---|---|
| **Abstração** | Classe `Conta` é abstrata — não é instanciada diretamente |
| **Herança** | `ContaCorrente` e `ContaPoupanca` herdam de `Conta` |
| **Encapsulamento** | Propriedades com `private set` e `protected set` |
| **Polimorfismo** | O método `Visualizar()` é sobrescrito em cada subclasse |
| **Interface** | `ContaRepository` define o contrato implementado pelo `ContaController` |
| **Composição** | `Conta` contém uma lista de `Transacao` |

---

## ⚙️ Como Executar

### Pré-requisitos
- [.NET 10.0 SDK] ou superior
- [Visual Studio 2022] ou [VS Code]

### Passo a passo

```bash
# Clone o repositório
git clone https://github.com/matheusfsbarreto/projeto-conta-bancaria.git

# Entre na pasta do projeto
cd ContaBancaria

# Execute o projeto
dotnet run
```

---

## 🖥️ Como Usar

Ao iniciar o sistema, os dados salvos anteriormente são carregados automaticamente.
Em seguida, o menu interativo é exibido no terminal:

```
==============================================
                BANCO - MENU      
==============================================

--- Consultas ---
1 - Listar todas as Contas
2 - Buscar Conta por Número
3 - Extrato

--- Cadastro ---
4 - Criar Conta Corrente
5 - Criar Conta Poupança
6 - Atualizar Conta
7 - Deletar Conta

--- Operações ---
8 - Sacar
9 - Depositar
10 - Transferir

--- Configurações ---
11 - Alterar Senha

0 - Sair
==============================================
```

---

## 🔐 Sistema de Senha

Toda conta criada no sistema recebe automaticamente uma **senha padrão numérica de 4 dígitos**:

```
Senha padrão: 1234
```

> ⚠️ Por segurança, recomenda-se alterar a senha padrão logo após criar a conta,
> utilizando a opção **11 - Alterar Senha** no menu.

### Como funciona

- A senha é solicitada nas operações de **saque**, **depósito**, **transferência** e **extrato**
- A senha pode ser alterada pela opção **11** do menu
- Para alterar, é necessário informar a senha atual e confirmar a nova senha
- A nova senha deve ter exatamente **4 dígitos numéricos**
- As senhas são persistidas junto com os dados da conta no arquivo JSON

### Exemplo de fluxo

```
Digite o número da conta: 1
Digite sua senha: 1234

✔ Senha correta — operação liberada.
```

---

## 💾 Persistência de Dados

Os dados são salvos automaticamente no arquivo `contas.json` após cada operação.
Ao iniciar o programa, os dados são carregados e restaurados automaticamente —
nenhuma informação é perdida ao fechar o sistema.

O arquivo é gerado automaticamente em:

```
ContaBancaria/bin/Debug/net10.0/contas.json
```

### O que é salvo

- Número e agência da conta
- Nome do titular
- Tipo da conta (Corrente ou Poupança)
- Saldo atual
- Senha
- Histórico completo de transações
- Dados específicos: limite (Corrente) ou aniversário (Poupança)

---

## 📅 Histórico e Extrato

Cada movimentação é registrada automaticamente com:

- Data e hora da operação
- Tipo: Saque, Depósito, Transferência Enviada ou Transferência Recebida
- Valor movimentado
- Saldo após a operação
- Detalhes da transferência (conta de origem/destino)

O extrato pode ser consultado na opção **3** do menu, mediante a senha.

### Exemplo de extrato

```
=============================================
       EXTRATO - CONTA Nº 1
       Titular: João Silva
=============================================

Data/Hora : 05/05/2026 14:32:10
Tipo      : Depósito
Valor     : R$ 500,00
Saldo pós : R$ 500,00
---------------------------------------------
Data/Hora : 05/05/2026 14:33:45
Tipo      : Saque
Valor     : R$ 100,00
Saldo pós : R$ 400,00
---------------------------------------------
Data/Hora : 05/05/2026 14:35:20
Tipo      : Transferência Enviada
Detalhe   : Transferência enviada para conta 2
Valor     : R$ 50,00
Saldo pós : R$ 350,00
---------------------------------------------
Saldo atual: R$ 350,00
=============================================
```

---

## 🛡️ Validações Implementadas

- Saldo insuficiente para saque
- Limite insuficiente na conta corrente
- Conta inexistente em todas as operações
- Senha incorreta nas operações financeiras
- Nova senha fora do formato (deve ter 4 dígitos numéricos)
- Confirmação de senha na alteração
- Confirmação antes de deletar uma conta
- Agência deve ser maior que zero
- Nome do titular não pode ser vazio
- Extrato protegido por senha
- Histórico de transferências
- Entradas inválidas do usuário
- Consistência na transferência — só debita a origem se o saque for bem-sucedido
- Tratamento de erro no carregamento do arquivo JSON corrompido

---

## 💳 Tipos de Conta

### Conta Corrente
- Possui **limite** além do saldo disponível
- Saques podem utilizar saldo + limite
- Limite é definido na criação da conta

### Conta Poupança
- Possui **dia do aniversário**
- Saques respeitam apenas o saldo disponível

---

## 🛠️ Tecnologias Utilizadas

- **C#** — Linguagem principal
- **.NET 10.0** — Plataforma de execução
- **Newtonsoft.Json** — Serialização e persistência em JSON
- **ANSI Escape Codes** — Cores no terminal

---

## 👤 Autor

Feito por **Matheus F S Barreto**

[![LinkedIn](https://img.shields.io/badge/LinkedIn-0077B5?style=for-the-badge&logo=linkedin&logoColor=white)](https://www.linkedin.com/in/matheusfsbarreto/)
