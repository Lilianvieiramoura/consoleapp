using Estoque.Service;

class Program
{
    static void Main()
    {
        ProdutoService service = new ProdutoService();
        while (true)
        {
            Console.WriteLine("\n ESTOQUE DE COSMÉTICOS");
            Console.WriteLine("1 - Cadastrar");
            Console.WriteLine("2 - Listar");
            Console.WriteLine("3 - Atualizar");
            Console.WriteLine("4 - Deletar");
            Console.WriteLine("0 - Sair");


            Console.Write("Escolha: ");
            var opcao = Console.ReadLine();

            switch(opcao)
            {
                case "1":
                service.Adicionar();
                break;

                case "2":
                service.Listar();
                break;

                case "3":
                service.Atualizar();
                break;

                case "4":
                service.Remover();
                break;

                case "0":
                return;
            }
        }
    }
}