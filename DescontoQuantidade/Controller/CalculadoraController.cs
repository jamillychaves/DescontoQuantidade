using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DescontoQuantidade.Model;

namespace DescontoQuantidade.Controller
{
    public class CalculadoraController
    {
        private readonly CalculadoraModel _model;

        public CalculadoraController(CalculadoraModel model)
        {
            _model = model;
        }

        public void AdicionarNovaFaixa(string precoTotalInput)
        {
            if (decimal.TryParse(precoTotalInput, out decimal precoTotal))
            {
                _model.AdicionarFaixa(precoTotal);
            }
            else
            {
                throw new System.ArgumentException("O valor do preço é inválido. Use vírgula como separador decimal.");
            }
        }

        public void LimparDados()
        {
            _model.Limpar();
        }

        public void RemoverUltimaFaixa()
        {
            _model.RemoverUltimaFaixa();
        }

        public System.Collections.Generic.List<FaixaPreco> GetFaixas()
        {
            return _model.Faixas;
        }
    }
}
