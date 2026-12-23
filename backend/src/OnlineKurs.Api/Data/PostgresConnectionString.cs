using Npgsql;

namespace OnlineKurs.Api.Data;

/// <summary>
/// Bulut servisleri PostgreSQL adresini "postgresql://kullanici:sifre@sunucu:port/veritabani" biçiminde verir;
/// Npgsql ise "Host=...;Port=..." biçimini bekler. URL biçimi çevrilir, diğerleri olduğu gibi bırakılır.
/// </summary>
public static class PostgresConnectionString
{
    public static string Normalize(string value)
    {
        if (!value.StartsWith("postgres://") && !value.StartsWith("postgresql://")) return value;

        var uri = new Uri(value);
        var credentials = uri.UserInfo.Split(':', 2);
        return new NpgsqlConnectionStringBuilder
        {
            Host = uri.Host,
            Port = uri.Port > 0 ? uri.Port : 5432,
            Database = Uri.UnescapeDataString(uri.AbsolutePath.TrimStart('/')),
            Username = Uri.UnescapeDataString(credentials[0]),
            Password = credentials.Length > 1 ? Uri.UnescapeDataString(credentials[1]) : null
        }.ConnectionString;
    }
}
