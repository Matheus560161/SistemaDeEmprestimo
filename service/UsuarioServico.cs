using SistemaDeEmprestimo.Modelos;

namespace SistemaDeEmprestimo.Service;

public class UsuarioServico
{
    private List<Usuario> usuarios = new List<Usuario>();
    private int proximoId = 1;

    public bool Cadastrar(string nome, string email)
    {
        if (string.IsNullOrWhiteSpace(nome) || string.IsNullOrWhiteSpace(email))
        {
            return false;
        }

        if (email.Contains("@") == false || email.Contains(".") == false)
        {
            return false;
        }

        foreach (Usuario usuario in usuarios)
        {
            if (usuario.Email.ToLower() == email.Trim().ToLower())
            {
                return false;
            }
        }

        Usuario novoUsuario = new Usuario(proximoId, nome.Trim(), email.Trim().ToLower());
        usuarios.Add(novoUsuario);
        proximoId++;
        return true;
    }

    public Usuario ConsultarPorId(int id)
    {
        foreach (Usuario usuario in usuarios)
        {
            if (usuario.Id == id)
            {
                return usuario;
            }
        }

        return null;
    }

    public List<Usuario> Listar()
    {
        return new List<Usuario>(usuarios);
    }

    public bool Alterar(int id, string nome, string email)
    {
        Usuario usuario = ConsultarPorId(id);

        if (usuario == null || string.IsNullOrWhiteSpace(nome) || string.IsNullOrWhiteSpace(email))
        {
            return false;
        }

        if (email.Contains("@") == false || email.Contains(".") == false)
        {
            return false;
        }

        foreach (Usuario outroUsuario in usuarios)
        {
            if (outroUsuario.Id != id && outroUsuario.Email.ToLower() == email.Trim().ToLower())
            {
                return false;
            }
        }

        usuario.AlterarDados(nome.Trim(), email.Trim().ToLower());
        return true;
    }

    public bool Excluir(int id, bool possuiHistorico)
    {
        Usuario usuario = ConsultarPorId(id);

        if (usuario == null || possuiHistorico == true)
        {
            return false;
        }

        usuarios.Remove(usuario);
        return true;
    }
}
