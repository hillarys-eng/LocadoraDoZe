namespace LocadoraZe.API.Controllers.Models
{
    public class Locacoes
    {
        public int Id { get; set; }
        public DateTime Data_Retirada { get; set; }
        public DateTime Data_Devolucao { get; set; }
        public string Forma_de_Pagamento { get; set; }
        public int id_Cliente { get; set; }
        public int id_Patinete { get; set; }


    }
}