using SistemaDeEmprestimo.Modelos;

namespace SistemaDeEmprestimo.Service;

public class EmprestimoServico
{
    private UsuarioServico usuarioServico;
    private EquipamentoServico equipamentoServico;
    private List<Emprestimo> emprestimos = new List<Emprestimo>();
    private int proximoEmprestimoId = 1;
    private int proximoItemId = 1;

    public EmprestimoServico(UsuarioServico usuarioServico, EquipamentoServico equipamentoServico)
    {
        this.usuarioServico = usuarioServico;
        this.equipamentoServico = equipamentoServico;
    }

    public bool RealizarEmprestimo(int usuarioId, List<int> equipamentoIds)
    {
        Usuario usuario = usuarioServico.ConsultarPorId(usuarioId);

        if (usuario == null || equipamentoIds == null || equipamentoIds.Count == 0)
        {
            return false;
        }

        for (int i = 0; i < equipamentoIds.Count; i++)
        {
            if (equipamentoIds[i] <= 0)
            {
                return false;
            }

            for (int j = i + 1; j < equipamentoIds.Count; j++)
            {
                if (equipamentoIds[i] == equipamentoIds[j])
                {
                    return false;
                }
            }

            Equipamento equipamento = equipamentoServico.ConsultarPorId(equipamentoIds[i]);

            if (equipamento == null || equipamento.Disponivel == false)
            {
                return false;
            }
        }

        Emprestimo emprestimo = new Emprestimo(proximoEmprestimoId, usuario);

        foreach (int equipamentoId in equipamentoIds)
        {
            Equipamento equipamento = equipamentoServico.ConsultarPorId(equipamentoId);
            equipamento.MarcarIndisponivel();

            ItemEmprestimo item = new ItemEmprestimo(proximoItemId, equipamento);
            emprestimo.AdicionarItem(item);
            proximoItemId++;
        }

        emprestimos.Add(emprestimo);
        proximoEmprestimoId++;
        return true;
    }

    public bool RegistrarDevolucao(int emprestimoId, int equipamentoId)
    {
        Emprestimo emprestimo = ConsultarPorId(emprestimoId);

        if (emprestimo == null)
        {
            return false;
        }

        ItemEmprestimo item = emprestimo.ConsultarItem(equipamentoId);

        if (item == null)
        {
            return false;
        }

        return item.RegistrarDevolucao();
    }

    public Emprestimo ConsultarPorId(int id)
    {
        foreach (Emprestimo emprestimo in emprestimos)
        {
            if (emprestimo.Id == id)
            {
                return emprestimo;
            }
        }

        return null;
    }

    public List<Emprestimo> ListarTodos()
    {
        return new List<Emprestimo>(emprestimos);
    }

    public List<Emprestimo> ListarAtivos()
    {
        List<Emprestimo> lista = new List<Emprestimo>();

        foreach (Emprestimo emprestimo in emprestimos)
        {
            if (emprestimo.EstaFinalizado() == false)
            {
                lista.Add(emprestimo);
            }
        }

        return lista;
    }

    public List<Emprestimo> ListarFinalizados()
    {
        List<Emprestimo> lista = new List<Emprestimo>();

        foreach (Emprestimo emprestimo in emprestimos)
        {
            if (emprestimo.EstaFinalizado() == true)
            {
                lista.Add(emprestimo);
            }
        }

        return lista;
    }

    public bool UsuarioPossuiHistorico(int usuarioId)
    {
        foreach (Emprestimo emprestimo in emprestimos)
        {
            if (emprestimo.Usuario.Id == usuarioId)
            {
                return true;
            }
        }

        return false;
    }

    public bool EquipamentoPossuiHistorico(int equipamentoId)
    {
        foreach (Emprestimo emprestimo in emprestimos)
        {
            foreach (ItemEmprestimo item in emprestimo.Itens)
            {
                if (item.Equipamento.Id == equipamentoId)
                {
                    return true;
                }
            }
        }

        return false;
    }
}
