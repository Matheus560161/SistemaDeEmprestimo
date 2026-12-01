namespace SistemaDeEmprestimo.Modelos;

public class Equipamento
{
    public int Id { get; private set; }
    public string Nome { get; private set; }
    public bool Disponivel { get; private set; }

    public Equipamento(int id, string nome)
    {
        Id = id;
        Nome = nome;
        Disponivel = true;
    }

    public void AlterarNome(string nome)
    {
        Nome = nome;
    }

    public void MarcarIndisponivel()
    {
        Disponivel = false;
    }

    public void MarcarDisponivel()
    {
        Disponivel = true;
    }
}
