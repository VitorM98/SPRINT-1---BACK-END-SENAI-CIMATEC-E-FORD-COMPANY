using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Desafio_Sprint_1_VitorMeirelesLima
{

    // CLASSE DE ITEM DO CARDÁPIO
    public abstract class ItemCardapio
    {
        public int Codigo { get; set; }
        public string Descricao { get; set; }
        public decimal PrecoBase { get; set; }
        public ItemCardapio(int codigo, string descricao, decimal precoBase)
        {
            Codigo = codigo; Descricao = descricao; PrecoBase = precoBase;
        }
        public virtual decimal CalcularPrecoFinal() => PrecoBase;
    }

    // CLASSE DE BEBIDA DO CARDÁPIO
    public class Bebida : ItemCardapio
    {
        public string Tamanho { get; set; }
        public Bebida(int codigo, string descricao, decimal precoBase, string tamanho)
            : base(codigo, descricao, precoBase) { Tamanho = tamanho; }
    }

    // CLASSE DE LANCHE DO CARDÁPIO

    public class Lanche : ItemCardapio
    {
        public List<string> IngredientesExtras { get; set; } = new List<string>();
        private decimal _valorTotalExtras = 0;
        public Lanche(int codigo, string descricao, decimal precoBase) : base(codigo, descricao, precoBase) { }
        public void AdicionarExtra(string nome, decimal valor)
        {
            IngredientesExtras.Add(nome);
            _valorTotalExtras += valor;
        }
        public override decimal CalcularPrecoFinal() => PrecoBase + _valorTotalExtras;
    }

    // CLASSE DE PEDIDO

    public class Pedido
    {
        public List<ItemCardapio> Itens { get; private set; } = new List<ItemCardapio>();
        public void AdicionarItem(ItemCardapio item) => Itens.Add(item);
        public decimal CalcularTotalPedido()
        {
            decimal total = 0;
            foreach (var item in Itens) total += item.CalcularPrecoFinal();
            return total;
        }
    }

    // CLASSE INTERNA

    internal class Program
    {
        static void Main(string[] args)
        {
            List<Lanche> menuLanches = new List<Lanche> {
                new Lanche(101, "X-Bacon da Casa", 20.00m),
                new Lanche(102, "X-Salada da Casa", 15.00m),
                new Lanche(103, "X-Burger da Casa", 18.00m)
            };

            List<Bebida> menuBebidas = new List<Bebida> {
                new Bebida(202, "Coca-Cola", 6.00m, "350ml"),
                new Bebida(203, "Coca-Cola Zero", 7.00m, "350ml"),
                new Bebida(204, "Guaraná Antarctica", 6.00m, "350ml"),
                new Bebida(205, "Guaraná Antarctica Zero", 7.00m, "350ml"),
                new Bebida(206, "Pepsi", 6.00m, "350ml"),
                new Bebida(207, "Pepsi Zero", 7.00m, "350ml"),
                new Bebida(208, "Suco de Fruta", 8.00m, "500ml")
            };

            Pedido pedidoDoCliente = new Pedido();
            string opcao = "";

            while (opcao != "0")
            {
                Console.Clear();
                Console.WriteLine(" LANCHONETE - AUTOATENDIMENTO ");
                Console.WriteLine("1 - Escolher Lanche");
                Console.WriteLine("2 - Escolher Bebida");
                Console.WriteLine("3 - Finalizar Pedido e Ver Total");
                Console.WriteLine("0 - Sair");
                Console.Write("\nEscolha uma opção: ");
                opcao = Console.ReadLine();

                switch (opcao)
                {
                    case "1":
                        FazerPedidoLanche(menuLanches, pedidoDoCliente);
                        break;
                    case "2":
                        FazerPedidoBebida(menuBebidas, pedidoDoCliente);
                        break;
                    case "3":
                        ExibirResumo(pedidoDoCliente);
                        opcao = "0"; 
                        break;
                }
            }
        }

        static void FazerPedidoLanche(List<Lanche> cardapio, Pedido pedido)
        {
            Console.Clear();
            Console.WriteLine(" SELECIONE SEU LANCHE ");
            for (int i = 0; i < cardapio.Count; i++)
                Console.WriteLine($"{i + 1} - {cardapio[i].Descricao} ({cardapio[i].PrecoBase:C2})");

            Console.Write("Digite o número para escolher o seu lanche (ou 0 para voltar): ");
            if (int.TryParse(Console.ReadLine(), out int escolha) && escolha > 0 && escolha <= cardapio.Count)
            {
                var baseLanche = cardapio[escolha - 1];
                Lanche novoLanche = new Lanche(baseLanche.Codigo, baseLanche.Descricao, baseLanche.PrecoBase);

                string addExtra = "";
                while (addExtra != "0")
                {
                    Console.WriteLine($"\nLanche: {novoLanche.Descricao} - Preço Atual: {novoLanche.CalcularPrecoFinal():C2}");
                    Console.WriteLine("Deseja adicionar extras?");
                    Console.WriteLine("1 - Bacon Extra (R$ 3,50)");
                    Console.WriteLine("2 - Adicional de Carne (R$ 4,50)");
                    Console.WriteLine("3 - Picles (R$ 3,00)");
                    Console.WriteLine("4 - Queijo Cheddar (R$ 2,50)");
                    Console.WriteLine("0 - Sem mais adicionais / Continuar");
                    Console.Write("Escolha: ");
                    addExtra = Console.ReadLine();

                    if (addExtra == "1") novoLanche.AdicionarExtra("Bacon Extra", 3.50m);
                    else if (addExtra == "2") novoLanche.AdicionarExtra("Adicional de Carne", 4.50m);
                    else if (addExtra == "3") novoLanche.AdicionarExtra("Picles", 3.00m);
                    else if (addExtra == "4") novoLanche.AdicionarExtra("Queijo Cheddar", 2.50m);
                }

                pedido.AdicionarItem(novoLanche);
                Console.WriteLine("\nLanche adicionado com sucesso! Pressione qualquer tecla.");
                Console.ReadKey();
            }
        }

        static void FazerPedidoBebida(List<Bebida> cardapio, Pedido pedido)
        {
            Console.Clear();
            Console.WriteLine(" SELECIONE SUA BEBIDA ");
            for (int i = 0; i < cardapio.Count; i++)
                Console.WriteLine($"{i + 1} - {cardapio[i].Descricao} {cardapio[i].Tamanho} ({cardapio[i].PrecoBase:C2})");

            Console.Write("Digite o número para escolher a sua bebida (ou 0 para voltar/não querer bebida): ");
            if (int.TryParse(Console.ReadLine(), out int escolha) && escolha > 0 && escolha <= cardapio.Count)
            {
                pedido.AdicionarItem(cardapio[escolha - 1]);
                Console.WriteLine("Bebida adicionada!");
                Console.ReadKey();
            }
        }

        static void ExibirResumo(Pedido pedido)
        {
            Console.Clear();
            Console.WriteLine(" RESUMO DO SEU PEDIDO ");
            foreach (var item in pedido.Itens)
            {
                Console.WriteLine($"- {item.Descricao}: {item.CalcularPrecoFinal():C2}");
                if (item is Lanche l)
                    foreach (var ex in l.IngredientesExtras) Console.WriteLine($"  + Extra: {ex}");
            }
            Console.WriteLine("----------------------------");
            Console.WriteLine($"TOTAL A PAGAR: {pedido.CalcularTotalPedido():C2}");
            Console.WriteLine("\nObrigado pela preferência! Pressione qualquer tecla para sair.");
            Console.ReadKey();
        }
    }
}

// FINALIZAÇÃO DO PROJETO