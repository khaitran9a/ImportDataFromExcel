namespace server.Models;

public class DbConnectionInfo
{
    public string Server { get; set; } = string.Empty;
    public string Database { get; set; } = string.Empty;
    public string Username { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;

    public string GetConnectionString()
    {
        return $"Server={Server};Database={Database};User Id={Username};Password={Password};TrustServerCertificate=True;";
    }
}
