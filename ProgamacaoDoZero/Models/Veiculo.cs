
namespace ProgamacaoDoZero.Models
{
    public class Veiculo
    {
        //Construtor
        public Veiculo()
        {
            TanqueCombustivel = 40;
        }
        //Atributos ou propriedades
        public string Cor { get; set; }

        public string Marca { get; set; }

        public string Modelo { get; set; }

        public string Placa { get; set; }

        public int TanqueCombustivel { get; set; }

        //Metodo
        public virtual void Acelerar()
        {
            InjetarCombustivel(4); //Esse valor vai diminuindo a qtd de combustivel
        }
        public void Frear()
        {

        }

        private void InjetarCombustivel(int quantidadeCombustivel)
        {
            TanqueCombustivel = TanqueCombustivel - quantidadeCombustivel;
        }
    }
}
