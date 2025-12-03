namespace VinheriaEstoqueCS
{
    public class Produto
    {
        public int Id { get; set; }              // chave primária
        public string Nome { get; set; } = "";   // nome do vinho/produto
        public string Tipo { get; set; } = "";   // Tinto, Branco, Rosé...
        public double Preco { get; set; }        // preço unitário
        public int Quantidade { get; set; }      // quantidade em estoque
    }
}
