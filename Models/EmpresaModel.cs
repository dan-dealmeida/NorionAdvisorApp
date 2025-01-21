namespace NorionAdvisor.Models
{
    public class EmpresaModel
    {
        public int IdEmpresas { get; set; }   
        public string NomeEmpresa { get; set; }
        public string CNPJ { get; set; }
        public int SemIE { get; set; }         
        public string Sigla { get; set; }

        public string ?Tipo { get; set; }

        public int ID_CNPJ { get; set; }
    }
}
