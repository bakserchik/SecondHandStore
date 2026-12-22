namespace SecondHandStore.Data;

public class SalesRepository
{
    public decimal GetRevenue(DateTime from, DateTime to)
    {
        using var c=Database.Open(); using var cmd=c.CreateCommand();
        cmd.CommandText="SELECT COALESCE(SUM(Total),0) FROM Sales WHERE date(SaleDate) BETWEEN date($f) AND date($t);";
        cmd.Parameters.AddWithValue("$f",from.ToString("yyyy-MM-dd"));
        cmd.Parameters.AddWithValue("$t",to.ToString("yyyy-MM-dd"));
        return (decimal)(double)cmd.ExecuteScalar()!;
    }
}
