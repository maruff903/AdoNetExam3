using Npgsql;

namespace Infrastructure.Data;

public class ApplicationDbContext
{
    private readonly string connectString = "Host=localhost;Port=5432;Username=postgres;Database=adonetexam3;Password=maruf500507205";

    public NpgsqlConnection Connect()
    {
        return new NpgsqlConnection(connectString);
    }
}

