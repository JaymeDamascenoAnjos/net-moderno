
const int LimiteEstoque = 10;

List<Produto> produtos =
[
    new Produto("Caneta", 2.50m, 3),
    new Produto("Caderno", 18.90m, 40),
    new Produto("Borracha", 1.20m, 2),
    new Produto("Mochila", 129.90m, 12),
];

produtos.Add(new Produto("Lapiseira", 7.62m, 22));

foreach (var produto in produtos)
{
    if (produto.Estoque < LimiteEstoque)
    {
        Console.WriteLine($"O estoque do produto {produto.Nome} de preço {produto.Preco:C} está abaixo do limite mínimo de {LimiteEstoque} itens.");
    }
    
}

internal record Produto(string Nome, decimal Preco, int Estoque);



