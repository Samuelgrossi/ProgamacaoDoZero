using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ProgamacaoDoZero.Models
{
    public class Carro : Veiculo
    {
        public Carro()
        {
            QuantidadeRodas = 4;
        }
        public int QuantidadeRodas { get; set; }

        public override void Acelerar()
        {
            InjetarCommbustivel(5);
        }

        private void InjetarCommbustivel(int quantidadeCombustivel)
        {
            base.TanqueCombustivel = base.TanqueCombustivel - quantidadeCombustivel;
        }

    }
}
