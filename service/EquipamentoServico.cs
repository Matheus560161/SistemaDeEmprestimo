using SistemaDeEmprestimo.Modelos;

namespace SistemaDeEmprestimo.Service;

public class EquipamentoServico
{
    private List<Equipamento> equipamentos = new List<Equipamento>();
    private int proximoId = 1;

    public bool Cadastrar(string nome)
    {
        if (string.IsNullOrWhiteSpace(nome))
        {
            return false;
        }

        Equipamento equipamento = new Equipamento(proximoId, nome.Trim());
        equipamentos.Add(equipamento);
        proximoId++;
        return true;
    }

    public Equipamento ConsultarPorId(int id)
    {
        foreach (Equipamento equipamento in equipamentos)
        {
            if (equipamento.Id == id)
            {
                return equipamento;
            }
        }

        return null;
    }

    public List<Equipamento> Listar()
    {
        return new List<Equipamento>(equipamentos);
    }

    public bool Alterar(int id, string nome)
    {
        Equipamento equipamento = ConsultarPorId(id);

        if (equipamento == null || string.IsNullOrWhiteSpace(nome))
        {
            return false;
        }

        equipamento.AlterarNome(nome.Trim());
        return true;
    }

    public bool Excluir(int id, bool possuiHistorico)
    {
        Equipamento equipamento = ConsultarPorId(id);

        if (equipamento == null || possuiHistorico == true || equipamento.Disponivel == false)
        {
            return false;
        }

        equipamentos.Remove(equipamento);
        return true;
    }
}
