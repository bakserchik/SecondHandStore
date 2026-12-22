using Microsoft.Data.Sqlite;
using SecondHandStore.Models;

namespace SecondHandStore.Data;

public class ProductRepository
{
    public List<Product> GetAll(string search = "")
    {
        var result = new List<Product>();
        using var c = Database.Open();
        using var cmd = c.CreateCommand();
        cmd.CommandText = """
        SELECT Id,Name,Category,Size,Color,Condition,Price,Quantity,Material,Season,ProductType
        FROM Products WHERE Name LIKE $s OR Category LIKE $s ORDER BY Name;
        """;
        cmd.Parameters.AddWithValue("$s", $"%{search}%");
        using var r = cmd.ExecuteReader();
        while (r.Read())
        {
            result.Add(new Clothing {
                Id=r.GetInt32(0), Name=r.GetString(1), Category=r.GetString(2),
                Size=r.IsDBNull(3)?"":r.GetString(3), Color=r.IsDBNull(4)?"":r.GetString(4),
                Condition=r.IsDBNull(5)?"":r.GetString(5), Price=(decimal)r.GetDouble(6),
                Quantity=r.GetInt32(7), Material=r.IsDBNull(8)?"":r.GetString(8),
                Season=r.IsDBNull(9)?"":r.GetString(9)
            });
        }
        return result;
    }

    public void Add(Clothing p) => Execute("""
        INSERT INTO Products(Name,Category,Size,Color,Condition,Price,Quantity,Material,Season,ProductType)
        VALUES($n,$c,$s,$co,$st,$p,$q,$m,$se,'Одяг');
        """, p);

    public void Update(Clothing p)
    {
        using var c=Database.Open(); using var cmd=c.CreateCommand();
        cmd.CommandText="""UPDATE Products SET Name=$n,Category=$c,Size=$s,Color=$co,Condition=$st,
          Price=$p,Quantity=$q,Material=$m,Season=$se WHERE Id=$id;""";
        Bind(cmd,p); cmd.Parameters.AddWithValue("$id",p.Id); cmd.ExecuteNonQuery();
    }

    public void Delete(int id)
    {
        using var c=Database.Open(); using var cmd=c.CreateCommand();
        cmd.CommandText="DELETE FROM Products WHERE Id=$id;"; cmd.Parameters.AddWithValue("$id",id); cmd.ExecuteNonQuery();
    }

    private static void Execute(string sql, Clothing p)
    {
        using var c=Database.Open(); using var cmd=c.CreateCommand();
        cmd.CommandText=sql; Bind(cmd,p); cmd.ExecuteNonQuery();
    }
    private static void Bind(SqliteCommand cmd, Clothing p)
    {
        cmd.Parameters.AddWithValue("$n",p.Name); cmd.Parameters.AddWithValue("$c",p.Category);
        cmd.Parameters.AddWithValue("$s",p.Size); cmd.Parameters.AddWithValue("$co",p.Color);
        cmd.Parameters.AddWithValue("$st",p.Condition); cmd.Parameters.AddWithValue("$p",p.Price);
        cmd.Parameters.AddWithValue("$q",p.Quantity); cmd.Parameters.AddWithValue("$m",p.Material);
        cmd.Parameters.AddWithValue("$se",p.Season);
    }
}
