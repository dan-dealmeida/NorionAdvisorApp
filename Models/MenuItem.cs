namespace NorionAdvisor.Models
{
    public class MenuItem
    {
        public int IdMenus { get; set; }  // Matching the column name in your table
        public string Nome { get; set; }
        public int ProximoNivel { get; set; }
        public int Nivel { get; set; }
        public string Texto { get; set; }
        public int Ordem { get; set; }
    }
}