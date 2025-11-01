using Microsoft.AspNetCore.Mvc;
using ProgamacaoDoZero.Models;

namespace ProgamacaoDoZero.Controllers
{
    [Route("api/aula11")]
    [ApiController]
    public class Aula11Controller : ControllerBase
    {
        [Route("obterVeiculo")]
        [HttpGet]
        public Veiculo obterVeiculo()
        {
            var meuVeiculo = new Veiculo();

            meuVeiculo.Cor = "Amarelo";
            meuVeiculo.Marca = "Ford";
            meuVeiculo.Modelo = "Fiesta";
            meuVeiculo.Placa = "DDS-3322";

            meuVeiculo.Acelerar();
            return meuVeiculo;

        }

        [Route("obterCarro")]
        [HttpGet]

        public Carro obterCarro()
        {
            var meuCarro = new Carro();

            meuCarro.Marca = "Honda";
            meuCarro.Modelo = "Fit";
            meuCarro.Placa = "DII-3333";
            meuCarro.Cor = "Vermelho";

            meuCarro.Acelerar();

            return meuCarro;
        }

        [Route("obterMoto")]
        [HttpGet]
        public Moto obterMoto()
        {
            var minhaMoto = new Moto();

            minhaMoto.Marca = "Yamaha";
            minhaMoto.Modelo = "DT-180";
            minhaMoto.Cor = "Preta";
            minhaMoto.Placa = "LLL-4455";

            minhaMoto.Acelerar();

            return minhaMoto;
        }
    }
}
