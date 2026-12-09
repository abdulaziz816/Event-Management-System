using Microsoft.Data.SqlClient;
using System.Data;
namespace WebProposal_Part1;

// A small helper to open the connection and run direct SQL commands.
public class Database
{
    private readonly string connectionString;
    public Database(IConfiguration config)
    {
        connectionString = config.GetConnectionString("CampusEvents")!;
    }
    public SqlConnection Open()
    {
        var con = new SqlConnection(connectionString);
        try { con.Open(); return con; }
        catch { con.Dispose(); throw; }
    }
    public DataTable Select(string sql, params SqlParameter[] parameters)
    {
        using var con = Open();
        using var cmd = new SqlCommand(sql, con);
        cmd.Parameters.AddRange(parameters);
        using var reader = cmd.ExecuteReader();
        var table = new DataTable();
        table.Load(reader);
        return table;
    }
    public int Execute(string sql, params SqlParameter[] parameters)
    {
        using var con = Open();
        using var cmd = new SqlCommand(sql, con);
        cmd.Parameters.AddRange(parameters);
        return cmd.ExecuteNonQuery();
    }
}
