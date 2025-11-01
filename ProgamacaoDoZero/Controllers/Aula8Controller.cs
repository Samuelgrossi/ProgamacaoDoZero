using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ProgamacaoDoZero.Controllers
{
    [Route("api/aula8")]
    [ApiController]
    public class Aula8Controller : ControllerBase
    {
        [Route("olaMundo")]
        [HttpGet]
        public string OlaMundo()
        {
            var mensagem = "Ola mundo Via API";

            return mensagem;
        }

        [Route("olaMundoPersonalizado")]
        [HttpGet]
        public string OlaMundoPersonalizado(string nome)
        {
            var mensagem = "Ola mundo via API " + nome;

            return mensagem;
        }

        [Route("somar")]
        [HttpGet]
        public string Somar(int valor1, int valor2)
        {
            var soma = valor1 + valor2;

            var mensagem = "A soma sera " + soma;

            return mensagem;
        }

        [Route("media")]
        [HttpGet]

        public string Media(int valor1, int valor2)
        {
            var soma = (valor1 + valor2) / 2;

            var resultado = " A media eh: " + soma;

            return resultado;
        }

        [Route("terreno")]
        [HttpGet]

        public string Terreno(int largura, int comprimento, int valor)
        {
            var terrenoArea = largura * comprimento;

            var valorTotal = largura * comprimento * valor;

            var areaTotal = "O tamanho do terreno: " + terrenoArea + "m2";

            var valorTotalTerreno = "O valor total do terreno eh de: " + valorTotal;

            var resultado = areaTotal + valorTotalTerreno;
            return resultado;

        }

        [Route("troco")]
        [HttpGet]

        public string Troco(int precoUnitario, int qtdUnidade, int valorPago)
        {
            var totalCompra = precoUnitario * qtdUnidade;

            var troco = valorPago - totalCompra;

            var resultado = "O valor pago pelo cliente foi de R$" + valorPago + " e o troco dele R$" + troco;
            return resultado;
        }

        [Route("pagamento")]
        [HttpGet]

        public string Pagamento(string nome, int horaPaga, int horaTrabalhada)
        {
            var soma = horaPaga * horaTrabalhada;
            var resultado = "O funcionario " + nome + " recebeu " + soma;
            return resultado;
        }

        [Route("consumo")]
        [HttpGet]

        public string Consumo(float distancia, float precoCombustivel)
        {
            var consumoCarro = distancia / precoCombustivel;
            var resultado = "O consumo medio do veiculo e de " + consumoCarro + " Km por litro.";
            return resultado;
        }
        
        
    }
}
