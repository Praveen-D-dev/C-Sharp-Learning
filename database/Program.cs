using System;
using Microsoft.Data.SqlClient;


class Program
{
    static void Main()
    {
        string conStr = "Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=StudentDB;Integrated Security=True";
        SqlConnection con = new SqlConnection(conStr);

        con.Open();

        string query = "INSERT INTO Students (Id, Name, Age, City) VALUES (7,'Arun', 20, 'Chennai')";

        SqlCommand cmd = new SqlCommand(query, con);
        cmd.ExecuteNonQuery();

        Console.WriteLine("Inserted Successfully");

        con.Close();
    }
}
