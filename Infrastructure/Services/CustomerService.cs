using System.Data;
using Infrastructure.Data;
using Npgsql;

namespace Infrastructure.Services;

public class CustomerService
{
    ApplicationDbContext context = new();

    //3.
    public DataSet GetCustomersRegisteredBetween(DateTime startDate, DateTime endDate)
    {
        using var conn = context.Connect();

        string sql = @"
            select * from customers where registration_date 
            between @start and @end
            order by registration_date";


        using var cmd = new NpgsqlCommand(sql, conn);

        cmd.Parameters.AddWithValue("@start", startDate);
        cmd.Parameters.AddWithValue("@end", endDate);


        using var adapter = new NpgsqlDataAdapter(cmd);

        DataSet ds = new DataSet();
        adapter.Fill(ds);

        return ds;
    }
}


