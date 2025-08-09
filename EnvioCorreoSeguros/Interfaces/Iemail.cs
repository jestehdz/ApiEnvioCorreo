namespace EnvioCorreoSeguros.Interfaces
{
    public interface Iemail
    {
        public Task EnviarEmail(string nombre, string numero);

    }
}
