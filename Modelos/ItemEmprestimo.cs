namespace SistemaDeEmprestimo.Modelos;

public class ItemEmprestimo
{
    public int Id { get; private set; }
    public Equipamento Equipamento { get; private set; }
    public bool EstaDevolvido { get; private set; }
    public DateTime DataDevolucao { get; private set; }

    public ItemEmprestimo(int id, Equipamento equipamento)
    {
        Id = id;
        Equipamento = equipamento;
        EstaDevolvido = false;
        DataDevolucao = DateTime.MinValue;
    }

    public bool RegistrarDevolucao()
    {
        if (EstaDevolvido == true)
        {
            return false;
        }

        EstaDevolvido = true;
        DataDevolucao = DateTime.Now;
        Equipamento.MarcarDisponivel();
        return true;
    }
}
