public class Usuario
{
    public string Login { get; set; }
    public string Senha { get; set; }
    public string Perfil { get; set; } // opcional (ex.: Admin, Aluno)

    public Usuario(string login, string senha, string perfil)
    {
        Login = login;
        Senha = senha;
        Perfil = perfil;
    }
}
