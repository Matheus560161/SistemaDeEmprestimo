namespace SistemaDeEmprestimo.Modelos;

public class Emprestimo
{
    public int Id { get; private set; }
    public Usuario Usuario { get; private set; }
    public DateTime DataRetirada { get; private set; }
    public List<ItemEmprestimo> Itens { get; private set; }

    public Emprestimo(int id, Usuario usuario)
    {
        Id = id;
        Usuario = usuario;
        DataRetirada = DateTime.Now;
        Itens = new List<ItemEmprestimo>();
    }

    public void AdicionarItem(ItemEmprestimo item)
    {
        Itens.Add(item);
    }

    public ItemEmprestimo ConsultarItem(int equipamentoId)
    {
        foreach (ItemEmprestimo item in Itens)
        {
            if (item.Equipamento.Id == equipamentoId)
            {
                return item;
            }
        }

        return null;
    }

    public bool EstaFinalizado()
    {
        foreach (ItemEmprestimo item in Itens)
        {
            if (item.EstaDevolvido == false)
            {
                return false;
            }
        }

        return true;
    }
}
