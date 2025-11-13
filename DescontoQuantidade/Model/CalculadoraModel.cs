using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DescontoQuantidade.Model
{
    public class CalculadoraModel
    {
        public List<FaixaPreco> Faixas { get; private set; }

        public CalculadoraModel()
        {
            Faixas = new List<FaixaPreco>();
        }

        public void AdicionarFaixa(decimal precoTotal)
        {
            decimal precoTotalAnterior = Faixas.LastOrDefault()?.PrecoTotal ?? 0;

            var novaFaixa = new FaixaPreco
            {
                Quantidade = Faixas.Count + 1,
                PrecoTotal = precoTotal,
                ValorSistema = precoTotal - precoTotalAnterior
            };
            Faixas.Add(novaFaixa);
        }

        public void RemoverUltimaFaixa()
        {
            if (Faixas.Any())
            {
                Faixas.RemoveAt(Faixas.Count - 1);
            }
        }

        public void Limpar()
        {
            Faixas.Clear();
        }
    }
}
