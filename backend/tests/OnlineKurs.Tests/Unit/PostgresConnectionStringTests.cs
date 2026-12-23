using Npgsql;
using OnlineKurs.Api.Data;

namespace OnlineKurs.Tests.Unit;

public class PostgresConnectionStringTests
{
    [Fact]
    public void Normalize_UrlBiciminiNpgsqlBicimineCevirir_SifredekiOzelKarakterleriCozer()
    {
        var result = new NpgsqlConnectionStringBuilder(
            PostgresConnectionString.Normalize("postgresql://kurs:p%40ss%3Aword@db.ornek.com:6543/online_kurs?sslmode=require"));

        Assert.Equal("db.ornek.com", result.Host);
        Assert.Equal(6543, result.Port);
        Assert.Equal("kurs", result.Username);
        Assert.Equal("p@ss:word", result.Password);
        Assert.Equal("online_kurs", result.Database);
    }

    [Fact]
    public void Normalize_PortYoksa5432Kullanir_NpgsqlBiciminiDegistirmez()
    {
        const string native = "Host=localhost;Port=5432;Database=online_kurs;Username=postgres;Password=x";

        Assert.Equal(5432, new NpgsqlConnectionStringBuilder(PostgresConnectionString.Normalize("postgres://a:b@sunucu/vt")).Port);
        Assert.Equal(native, PostgresConnectionString.Normalize(native));
    }
}
