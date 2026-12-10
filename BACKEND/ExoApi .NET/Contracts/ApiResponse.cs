namespace ExoApi.Contracts;

public static class ApiResponse
{
    public static object Sucesso(string mensagem, object? dados = null)
    {
        if (dados is null)
        {
            return new { sucesso = true, mensagem };
        }

        return new { sucesso = true, mensagem, dados };
    }

    public static object Falha(string mensagem, object? erros = null)
    {
        if (erros is null)
        {
            return new { sucesso = false, mensagem };
        }

        return new { sucesso = false, mensagem, erros };
    }
}
