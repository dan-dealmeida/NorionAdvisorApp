namespace NorionAdvisor.Models{
    public class ProdutoModel
    {
        public int IdProdutos { get; set; }
        public string PartNumber { get; set; }
        public string Descricao { get; set; }
        public decimal ValorSC { get; set; }
        public decimal ValorOutrosRevenda { get; set; }
        public decimal ValorOutrosUsoConsumo { get; set; }
        public decimal Difal { get; set; }
        public string SugestaoET { get; set; }
        public int IdFamilia { get; set; }
    }

}
