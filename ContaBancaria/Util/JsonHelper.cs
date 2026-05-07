using ContaBancaria.Model;
using Newtonsoft.Json;

namespace ContaBancaria.Util
{
    public static class JsonHelper
    {
        private static readonly string Caminho = "contas.json";

        private static readonly JsonSerializerSettings Configuracoes = new JsonSerializerSettings
        {
            // TypeNameHandling.All salva o tipo (ContaCorrente ou ContaPoupanca)
            TypeNameHandling = TypeNameHandling.All,
            Formatting = Formatting.Indented
        };

        public static void Salvar(List<Conta> contas, int numeroAtual)
        {
            var dados = new
            {
                NumeroAtual = numeroAtual,
                Contas = contas
            };

            string json = JsonConvert.SerializeObject(dados, Configuracoes);
            File.WriteAllText(Caminho, json);
        }

        public static (List<Conta>? contas, int numeroAtual) Carregar()
        {
            if (!File.Exists(Caminho))
                return (null, 1); // primeira vez rodando

            string json = File.ReadAllText(Caminho);

            // Desserializa para um objeto dinâmico primeiro
            dynamic? dados = JsonConvert.DeserializeObject(json, Configuracoes);

            if (dados == null)
                return (null, 1);

            int numeroAtual = (int)dados.NumeroAtual;

            string contasJson = JsonConvert.SerializeObject(dados.Contas, Configuracoes);
            List<Conta>? contas = JsonConvert.DeserializeObject<List<Conta>>(contasJson, Configuracoes);

            return (contas, numeroAtual);
        }
    }
}