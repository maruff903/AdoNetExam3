
using System.Data;
using Infrastructure.Services;


var productService = new ProductService();
var customerService = new CustomerService();
var orderService = new OrderService();


DataSet productsByCategory = productService.GetByCategory("Category A");
foreach (DataRow row in productsByCategory.Tables[0].Rows)
{
    Console.WriteLine($"{row["id"]}  {row["name"]}  {row["category"]}  {row["price"]}");
}



