
using SistemaDeEmprestimo.Modelos;
using SistemaDeEmprestimo.Service;

namespace SistemaDeEmprestimo.Interfaces;

public class MenuConsole
{
    private UsuarioServico usuarios = new UsuarioServico();
    private EquipamentoServico equipamentos = new EquipamentoServico();
    private EmprestimoServico emprestimos;

    public MenuConsole()
    {
        emprestimos = new EmprestimoServico(usuarios, equipamentos);
    }

    public void Executar()
    {
        int opcao = -1;

        while (opcao != 0)
        {
            Console.WriteLine("\n===== SISTEMA DE EMPRESTIMOS =====");
            Console.WriteLine("1 - Cadastrar usuario");
            Console.WriteLine("2 - Cadastrar equipamento");
            Console.WriteLine("3 - Realizar emprestimo");
            Console.WriteLine("4 - Registrar devolucao");
            Console.WriteLine("5 - Consultar registros");
            Console.WriteLine("0 - Sair");

            Console.Write("Opcao: ");
            int.TryParse(Console.ReadLine(), out opcao);

            if (opcao == 1)
            {
                Console.Write("Nome: ");
                string nome = Console.ReadLine()!;

                Console.Write("Email: ");
                string email = Console.ReadLine()!;

                if (usuarios.Cadastrar(nome, email))
                    Console.WriteLine("Usuario cadastrado!");
                else
                    Console.WriteLine("Erro ao cadastrar usuario.");
            }
            else if (opcao == 2)
            {
                Console.Write("Nome do equipamento: ");
                string nome = Console.ReadLine()!;

                if (equipamentos.Cadastrar(nome))
                    Console.WriteLine("Equipamento cadastrado!");
                else
                    Console.WriteLine("Erro ao cadastrar equipamento.");
            }
            else if (opcao == 3)
            {
                foreach (Usuario usuario in usuarios.Listar())
                    Console.WriteLine(usuario.Id + " - " + usuario.Nome);

                Console.Write("ID do usuario: ");
                int usuarioId;
                int.TryParse(Console.ReadLine(), out usuarioId);

                foreach (Equipamento equipamento in equipamentos.Listar())
                {
                    if (equipamento.Disponivel)
                        Console.WriteLine(equipamento.Id + " - " + equipamento.Nome);
                }

                Console.Write("ID do equipamento: ");
                int equipamentoId;
                int.TryParse(Console.ReadLine(), out equipamentoId);

                List<int> ids = new List<int>();
                ids.Add(equipamentoId);

                if (emprestimos.RealizarEmprestimo(usuarioId, ids))
                    Console.WriteLine("Emprestimo realizado!");
                else
                    Console.WriteLine("Nao foi possivel realizar o emprestimo.");
            }
            else if (opcao == 4)
            {
                Console.Write("ID do emprestimo: ");
                int emprestimoId;
                int.TryParse(Console.ReadLine(), out emprestimoId);

                Console.Write("ID do equipamento: ");
                int equipamentoId;
                int.TryParse(Console.ReadLine(), out equipamentoId);

                if (emprestimos.RegistrarDevolucao(emprestimoId, equipamentoId))
                    Console.WriteLine("Devolucao registrada!");
                else
                    Console.WriteLine("Erro ao registrar devolucao.");
            }
            else if (opcao == 5)
            {
                Console.WriteLine("\n--- USUARIOS ---");

                foreach (Usuario usuario in usuarios.Listar())
                    Console.WriteLine(usuario.Id + " - " + usuario.Nome + " - " + usuario.Email);

                Console.WriteLine("\n--- EQUIPAMENTOS ---");

                foreach (Equipamento equipamento in equipamentos.Listar())
                    Console.WriteLine(equipamento.Id + " - " + equipamento.Nome);

                Console.WriteLine("\n--- EMPRESTIMOS ---");

                foreach (Emprestimo emprestimo in emprestimos.ListarTodos())
                {
                    Console.WriteLine("\nEmprestimo: " + emprestimo.Id);
                    Console.WriteLine("Usuario: " + emprestimo.Usuario.Nome);

                    foreach (ItemEmprestimo item in emprestimo.Itens)
                    {
                        Console.WriteLine("Equipamento: " + item.Equipamento.Nome);

                        if (item.EstaDevolvido)
                            Console.WriteLine("Situacao: Devolvido");
                        else
                            Console.WriteLine("Situacao: Emprestado");
                    }
                }
            }
            else if (opcao != 0)
            {
                Console.WriteLine("Opcao invalida.");
            }
        }

        Console.WriteLine("Sistema encerrado.");
    }
}
