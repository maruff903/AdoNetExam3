using System.Data;
using Infrastructure.Data;
using Npgsql;

namespace Infrastructure.Services;

public class OrderService
{
    ApplicationDbContext context = new();

    //4.

    public DataSet GetOrderCountByCustomer()
    {
        using var conn = context.Connect();

        string sql = @" select c.id,c.first_name,c.last_name,
            count(o.id) as order_count
            from customers c
            LEFT JOIN orders o in c.id = o.customer_id
            group by c.id, c.first_name, c.last_name
            order by order_count desc";

        using var cmd = new NpgsqlCommand(sql, conn);

        using var adapter = new NpgsqlDataAdapter(cmd);

        DataSet ds = new DataSet();

        adapter.Fill(ds);
        return ds;

    }


    //5.

    public DataSet GetCustomerWithMaxOrders()
    {
        using var conn = context.Connect();

        string sql = @"select c.id,c.first_name,c.last_name,
                count(o.id) AS order_count
                from customers c
                join orders o ON c.id = o.customer_id
                group by c.id, c.first_name, c.last_name
                order by order_count DESC
                limit 1";


        using var cmd = new NpgsqlCommand(sql, conn);

        using var adapter = new NpgsqlDataAdapter(cmd);

        DataSet ds = new DataSet();

        adapter.Fill(ds);
        return ds;
    }

    //6.

    public DataSet GetOrdersAboveAverageTotalPrice()
    {
        using var conn = context.Connect();

        string sql = @"select * from orders where
        total_price > (select avg(total_price) from orders)
        order by total_price DESC";

        using var cmd = new NpgsqlCommand(sql, conn);

        using var adapter = new NpgsqlDataAdapter(cmd);

        DataSet ds = new DataSet();

        adapter.Fill(ds);
        return ds;
    }

    //7.

    public DataSet GetOrdersByCustomer(int customerId)
    {
        using var conn = context.Connect();

        string sql = @"select o.id AS order_id, 
                c.first_name,c.last_name,p.name AS product_name,
                o.quantity,o.total_price,o.order_date,o.status
                from orders o
                join customers c ON o.customer_id = c.id
                join products p ON o.product_id = p.id
                where c.id = @customerId
                order by o.order_date";
            


        using var cmd = new NpgsqlCommand(sql, conn);

        cmd.Parameters.AddWithValue("@CustomerId", customerId);

        using var adapter = new NpgsqlDataAdapter(cmd);

        DataSet ds = new DataSet();

        adapter.Fill(ds);
        return ds;
    }

    //8.

    public DataSet GetNewOrdersSortedByDate()
    {
        using var conn = context.Connect();

        string sql = @"select 
            o.id AS order_id,
            c.first_name,c.last_name,
            p.name AS product_name,
            o.quantity,o.total_price,o.order_date,o.status
            from orders o
            join customers c ON o.customer_id = c.id
            join products p ON o.product_id = p.id
            where o.status = 'новый'
            order by o.order_date";

        using var cmd = new NpgsqlCommand(sql, conn);

        using var adapter = new NpgsqlDataAdapter(cmd);

        DataSet ds = new DataSet();

        adapter.Fill(ds);
        return ds;
    }

    //9.

    public DataSet GetTotalOrderValueByCustomer()
    {
        using var conn = context.Connect();

        string sql = @"select c.id AS customer_id,
                c.first_name,c.last_name,
                SUM(o.total_price) AS total_order_value,
                COUNT(o.id) AS order_count
                FROM customers c
                LEFT JOIN orders o ON c.id = o.customer_id
                GROUP BY c.id, c.first_name, c.last_name
                ORDER BY total_order_value DESC";

        using var cmd = new NpgsqlCommand(sql, conn);

        using var adapter = new NpgsqlDataAdapter(cmd);

        DataSet ds = new DataSet();

        adapter.Fill(ds);
        return ds;
    }

    //10.

    public DataSet GetProductOrderStatistics()
    {
        using var conn = context.Connect();

        string sql = @"select 
                p.id AS product_id,p.name AS product_name,
                COUNT(o.id) AS order_count,";//

        using var cmd = new NpgsqlCommand(sql, conn);

        using var adapter = new NpgsqlDataAdapter(cmd);

        DataSet ds = new DataSet();

        adapter.Fill(ds);
        return ds;
    }
}

