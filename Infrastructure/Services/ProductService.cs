using System.Data;
using Domain.Modelse;
using Infrastructure.Data;
using Npgsql;

namespace Infrastructure.Services;

public class ProductService
{
    ApplicationDbContext context = new();

    //1.
    public DataSet GetByCategory(string category)
    {
        using var conn = context.Connect();
        var cmd = new NpgsqlCommand("select * from products where category=@c", conn);

        cmd.Parameters.AddWithValue("@c", category);

        var adapter = new NpgsqlDataAdapter(cmd);
        var ds = new DataSet();
        adapter.Fill(ds);

        return ds;
    }

    //2.

    public DataSet GetUniqueManufacturers()
    {
        using var conn = context.Connect();

        string sql = "select distinct manufacturer FROM products";

        using var cmd = new NpgsqlCommand(sql, conn);

        using var adapter = new NpgsqlDataAdapter(cmd);


        DataSet ds = new DataSet();

        adapter.Fill(ds);

        return ds;
    }
}






