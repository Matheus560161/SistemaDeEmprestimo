using SistemaDeEmprestimo.Modelos;
using SistemaDeEmprestimo.Service;

namespace SistemaDeEmprestimo.Interfaces;

public class MenuConsole
{
    private UsuarioServico usuarios;
    private EquipamentoServico equipamentos;
    private EmprestimoServico emprestimos;

    public MenuConsole()
    {
        usuarios = new UsuarioServico();
        equipamentos = new EquipamentoServico();
        emprestimos = new EmprestimoServico(usuarios, equipamentos);
    }

    public void Executar()
    {
        bool executando = true;

        while (executando == true)
        {
            Console.WriteLine("\n===== SISTEMA DE EMPRESTIMOS =====");
            Console.WriteLine("1 - Usuarios");
            Console.WriteLine("2 - Equipamentos");
            Console.WriteLine("3 - Emprestimos");
            Console.WriteLine("0 - Sair");

            int opcao = LerInteiro("Opcao: ");

            if (opcao == 1)
            {
                MenuUsuarios();
            }
            else if (opcao == 2)
            {
                MenuEquipamentos();
            }
            else if (opcao == 3)
            {
                MenuEmprestimos();
            }
            else if (opcao == 0)
            {
                executando = false;
            }
            else
            {
                Console.WriteLine("Opcao invalida.");
            }
        }

        Console.WriteLine("Sistema encerrado.");
    }

    private void MenuUsuarios()
    {
        bool voltar = false;

        while (voltar == false)
        {
            Console.WriteLine("\n--- USUARIOS ---");
            Console.WriteLine("1 - Cadastrar");
            Console.WriteLine("2 - Listar");
            Console.WriteLine("3 - Consultar por ID");
            Console.WriteLine("4 - Alterar");
            Console.WriteLine("5 - Excluir");
            Console.WriteLine("0 - Voltar");

            int opcao = LerInteiro("Opcao: ");

            if (opcao == 1)
            {
                bool resultado = usuarios.Cadastrar(LerTexto("Nome: "), LerTexto("Email: "));
                MostrarResultado(resultado, "Usuario cadastrado.", "Dados invalidos ou email ja cadastrado.");
            }
            else if (opcao == 2)
            {
                foreach (Usuario usuario in usuarios.Listar())
                {
                    MostrarUsuario(usuario);
                }
            }
            else if (opcao == 3)
            {
                int id = LerInteiro("ID: ");
                Usuario usuario = usuarios.ConsultarPorId(id);
                if (usuario == null) Console.WriteLine("Usuario nao encontrado.");
                else MostrarUsuario(usuario);
            }
            else if (opcao == 4)
            {
                int id = LerInteiro("ID: ");
                string nome = LerTexto("Novo nome: ");
                string email = LerTexto("Novo email: ");
                bool resultado = usuarios.Alterar(id, nome, email);
                MostrarResultado(resultado, "Usuario alterado.", "Nao foi possivel alterar. Confira os dados e o email.");
            }
            else if (opcao == 5)
            {
                int id = LerInteiro("ID: ");
                bool historico = emprestimos.UsuarioPossuiHistorico(id);
                bool resultado = usuarios.Excluir(id, historico);
                MostrarResultado(resultado, "Usuario excluido.", "Usuario nao encontrado ou possui historico.");
            }
            else if (opcao == 0)
            {
                voltar = true;
            }
            else
            {
                Console.WriteLine("Opcao invalida.");
            }
        }
    }

    private void MenuEquipamentos()
    {
        bool voltar = false;

        while (voltar == false)
        {
            Console.WriteLine("\n--- EQUIPAMENTOS ---");
            Console.WriteLine("1 - Cadastrar");
            Console.WriteLine("2 - Listar");
            Console.WriteLine("3 - Consultar por ID");
            Console.WriteLine("4 - Alterar");
            Console.WriteLine("5 - Excluir");
            Console.WriteLine("0 - Voltar");

            int opcao = LerInteiro("Opcao: ");

            if (opcao == 1)
            {
                bool resultado = equipamentos.Cadastrar(LerTexto("Nome: "));
                MostrarResultado(resultado, "Equipamento cadastrado.", "Informe um nome valido.");
            }
            else if (opcao == 2)
            {
                foreach (Equipamento equipamento in equipamentos.Listar())
                {
                    MostrarEquipamento(equipamento);
                }
            }
            else if (opcao == 3)
            {
                int id = LerInteiro("ID: ");
                Equipamento equipamento = equipamentos.ConsultarPorId(id);
                if (equipamento == null) Console.WriteLine("Equipamento nao encontrado.");
                else MostrarEquipamento(equipamento);
            }
            else if (opcao == 4)
            {
                int id = LerInteiro("ID: ");
                string nome = LerTexto("Novo nome: ");
                bool resultado = equipamentos.Alterar(id, nome);
                MostrarResultado(resultado, "Equipamento alterado.", "Nao foi possivel alterar o equipamento.");
            }
            else if (opcao == 5)
            {
                int id = LerInteiro("ID: ");
                bool historico = emprestimos.EquipamentoPossuiHistorico(id);
                bool resultado = equipamentos.Excluir(id, historico);
                MostrarResultado(resultado, "Equipamento excluido.", "Nao e possivel excluir esse equipamento.");
            }
            else if (opcao == 0)
            {
                voltar = true;
            }
            else
            {
                Console.WriteLine("Opcao invalida.");
            }
        }
    }

    private void MenuEmprestimos()
    {
        bool voltar = false;

        while (voltar == false)
        {
            Console.WriteLine("\n--- EMPRESTIMOS ---");
            Console.WriteLine("1 - Registrar emprestimo");
            Console.WriteLine("2 - Registrar devolucao");
            Console.WriteLine("3 - Listar ativos");
            Console.WriteLine("4 - Listar finalizados");
            Console.WriteLine("5 - Consultar por ID");
            Console.WriteLine("0 - Voltar");

            int opcao = LerInteiro("Opcao: ");

            if (opcao == 1)
            {
                RegistrarEmprestimo();
            }
            else if (opcao == 2)
            {
                int emprestimoId = LerInteiro("ID do emprestimo: ");
                int equipamentoId = LerInteiro("ID do equipamento: ");
                bool resultado = emprestimos.RegistrarDevolucao(emprestimoId, equipamentoId);
                MostrarResultado(resultado, "Devolucao registrada.", "Nao foi possivel registrar a devolucao.");
            }
            else if (opcao == 3)
            {
                foreach (Emprestimo emprestimo in emprestimos.ListarAtivos())
                {
                    MostrarEmprestimo(emprestimo);
                }
            }
            else if (opcao == 4)
            {
                foreach (Emprestimo emprestimo in emprestimos.ListarFinalizados())
                {
                    MostrarEmprestimo(emprestimo);
                }
            }
            else if (opcao == 5)
            {
                int id = LerInteiro("ID: ");
                Emprestimo emprestimo = emprestimos.ConsultarPorId(id);
                if (emprestimo == null) Console.WriteLine("Emprestimo nao encontrado.");
                else MostrarEmprestimo(emprestimo);
            }
            else if (opcao == 0)
            {
                voltar = true;
            }
            else
            {
                Console.WriteLine("Opcao invalida.");
            }
        }
    }

    private void RegistrarEmprestimo()
    {
        Console.WriteLine("Usuarios cadastrados:");
        foreach (Usuario usuario in usuarios.Listar())
        {
            MostrarUsuario(usuario);
        }

        int usuarioId = LerInteiro("ID do usuario: ");

        Console.WriteLine("Equipamentos cadastrados:");
        foreach (Equipamento equipamento in equipamentos.Listar())
        {
            if (equipamento.Disponivel == true)
            {
                MostrarEquipamento(equipamento);
            }
        }

        Console.WriteLine("Digite os IDs dos equipamentos separados por virgula.");
        string entrada = LerTexto("IDs: ");
        string[] partes = entrada.Split(',');
        List<int> ids = new List<int>();

        foreach (string parte in partes)
        {
            int id;
            bool numeroValido = int.TryParse(parte.Trim(), out id);

            if (numeroValido == false)
            {
                Console.WriteLine("Existe um ID invalido.");
                return;
            }

            ids.Add(id);
        }

        bool resultado = emprestimos.RealizarEmprestimo(usuarioId, ids);
        MostrarResultado(resultado, "Emprestimo registrado.", "Nao foi possivel registrar. Confira usuario, equipamentos e disponibilidade.");
    }

    private static string LerTexto(string mensagem)
    {
        Console.Write(mensagem);
        return Console.ReadLine();
    }

    private static int LerInteiro(string mensagem)
    {
        int numero = 0;
        bool valido = false;

        while (valido == false)
        {
            string entrada = LerTexto(mensagem);
            valido = int.TryParse(entrada, out numero);

            if (valido == false)
            {
                Console.WriteLine("Digite um numero inteiro valido.");
            }
        }

        return numero;
    }

    private static void MostrarResultado(bool resultado, string mensagemSucesso, string mensagemErro)
    {
        if (resultado == true)
        {
            Console.WriteLine(mensagemSucesso);
        }
        else
        {
            Console.WriteLine(mensagemErro);
        }
    }

    private static void MostrarUsuario(Usuario usuario)
    {
        Console.WriteLine("ID: " + usuario.Id + " | Nome: " + usuario.Nome + " | Email: " + usuario.Email);
    }

    private static void MostrarEquipamento(Equipamento equipamento)
    {
        string disponibilidade = "Nao";
        if (equipamento.Disponivel == true)
        {
            disponibilidade = "Sim";
        }

        Console.WriteLine("ID: " + equipamento.Id + " | Nome: " + equipamento.Nome + " | Disponivel: " + disponibilidade);
    }

    private static void MostrarEmprestimo(Emprestimo emprestimo)
    {
        string situacao = "Ativo";
        if (emprestimo.EstaFinalizado() == true)
        {
            situacao = "Finalizado";
        }

        Console.WriteLine("\nEmprestimo: " + emprestimo.Id);
        Console.WriteLine("Usuario: " + emprestimo.Usuario.Nome);
        Console.WriteLine("Data da retirada: " + emprestimo.DataRetirada.ToString("dd/MM/yyyy HH:mm"));
        Console.WriteLine("Situacao: " + situacao);

        foreach (ItemEmprestimo item in emprestimo.Itens)
        {
            string devolucao = "Pendente";
            if (item.EstaDevolvido == true)
            {
                devolucao = "Devolvido em " + item.DataDevolucao.ToString("dd/MM/yyyy HH:mm");
            }

            Console.WriteLine("Equipamento: " + item.Equipamento.Nome + " | " + devolucao);
        }
    }
}
