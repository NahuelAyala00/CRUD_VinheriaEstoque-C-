using System;
using System.Linq;

namespace VinheriaEstoqueCS
{
    internal class Program
    {
        static void Main(string[] args)
        {
            using var db = new VinheriaContext();
            db.Database.EnsureCreated(); // garante que o banco e a tabela existem

            while (true)
            {
                Console.Clear();
                Console.WriteLine("=== VINHERIA AGNELLO - ESTOQUE (C#) ===");
                Console.WriteLine("1 - Listar produtos");
                Console.WriteLine("2 - Cadastrar produto");
                Console.WriteLine("3 - Atualizar produto");
                Console.WriteLine("4 - Excluir produto");
                Console.WriteLine("0 - Sair");
                Console.Write("Escolha uma opção: ");

                var opcao = Console.ReadLine();

                switch (opcao)
                {
                    case "1":
                        ListarProdutos(db);
                        break;
                    case "2":
                        CadastrarProduto(db);
                        break;
                    case "3":
                        AtualizarProduto(db);
                        break;
                    case "4":
                        ExcluirProduto(db);
                        break;
                    case "0":
                        return;
                    default:
                        Console.WriteLine("Opção inválida!");
                        Pause();
                        break;
                }
            }
        }

        static void ListarProdutos(VinheriaContext db)
        {
            Console.Clear();
            Console.WriteLine("=== LISTA DE PRODUTOS ===");

            var produtos = db.Produtos.ToList();

            if (!produtos.Any())
            {
                Console.WriteLine("Nenhum produto cadastrado.");
            }
            else
            {
                foreach (var p in produtos)
                {
                    Console.WriteLine(
                        $"ID: {p.Id} | Nome: {p.Nome} | Tipo: {p.Tipo} | Qtd: {p.Quantidade} | Preço: {p.Preco:C}"
                    );
                }
            }

            Pause();
        }

        static void CadastrarProduto(VinheriaContext db)
        {
            Console.Clear();
            Console.WriteLine("=== CADASTRAR PRODUTO ===");

            Console.Write("Nome: ");
            var nome = Console.ReadLine() ?? "";

            Console.Write("Tipo (Tinto, Branco, Rosé...): ");
            var tipo = Console.ReadLine() ?? "";

            Console.Write("Preço: ");
            double.TryParse(Console.ReadLine(), out var preco);

            Console.Write("Quantidade: ");
            int.TryParse(Console.ReadLine(), out var quantidade);

            var produto = new Produto
            {
                Nome = nome,
                Tipo = tipo,
                Preco = preco,
                Quantidade = quantidade
            };

            db.Produtos.Add(produto);
            db.SaveChanges();

            Console.WriteLine("Produto cadastrado com sucesso!");
            Pause();
        }

        static void AtualizarProduto(VinheriaContext db)
        {
            Console.Clear();
            Console.WriteLine("=== ATUALIZAR PRODUTO ===");

            Console.Write("Informe o ID do produto: ");
            int.TryParse(Console.ReadLine(), out var id);

            var produto = db.Produtos.FirstOrDefault(p => p.Id == id);

            if (produto == null)
            {
                Console.WriteLine("Produto não encontrado.");
                Pause();
                return;
            }

            Console.WriteLine($"Editando produto: {produto.Nome}");

            Console.Write($"Nome ({produto.Nome}): ");
            var nome = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(nome))
                produto.Nome = nome;

            Console.Write($"Tipo ({produto.Tipo}): ");
            var tipo = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(tipo))
                produto.Tipo = tipo;

            Console.Write($"Preço ({produto.Preco}): ");
            var precoStr = Console.ReadLine();
            if (double.TryParse(precoStr, out var novoPreco))
                produto.Preco = novoPreco;

            Console.Write($"Quantidade ({produto.Quantidade}): ");
            var qtdStr = Console.ReadLine();
            if (int.TryParse(qtdStr, out var novaQtd))
                produto.Quantidade = novaQtd;

            db.SaveChanges();

            Console.WriteLine("Produto atualizado com sucesso!");
            Pause();
        }

        static void ExcluirProduto(VinheriaContext db)
        {
            Console.Clear();
            Console.WriteLine("=== EXCLUIR PRODUTO ===");

            Console.Write("Informe o ID do produto: ");
            int.TryParse(Console.ReadLine(), out var id);

            var produto = db.Produtos.FirstOrDefault(p => p.Id == id);

            if (produto == null)
            {
                Console.WriteLine("Produto não encontrado.");
                Pause();
                return;
            }

            Console.WriteLine($"Tem certeza que deseja excluir o produto '{produto.Nome}'? (s/n)");
            var confirm = Console.ReadLine();

            if (confirm?.ToLower() == "s")
            {
                db.Produtos.Remove(produto);
                db.SaveChanges();
                Console.WriteLine("Produto excluído com sucesso!");
            }
            else
            {
                Console.WriteLine("Operação cancelada.");
            }

            Pause();
        }

        static void Pause()
        {
            Console.WriteLine();
            Console.Write("Pressione ENTER para continuar...");
            Console.ReadLine();
        }
    }
}
