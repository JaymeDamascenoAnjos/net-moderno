
Produto produto = new Produto("Caneta", 2.50m, 3);
Console.WriteLine(produto);

internal record Produto(string Nome, decimal Preco, int Estoque);



