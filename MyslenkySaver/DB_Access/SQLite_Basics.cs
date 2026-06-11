using Microsoft.Data.Sqlite;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyslenkySaver.DB_Access
{
   public class SQLite_Basics
   {
      public static void InitializeDatabase()
      {
         using var con = new SqliteConnection(Settings.ConnectionString);
         con.Open();

         using var cmd = con.CreateCommand();
         cmd.CommandText = @"
                CREATE TABLE IF NOT EXISTS Myslenky (
                    Id        INTEGER PRIMARY KEY AUTOINCREMENT,
                    Name      TEXT    NOT NULL,
                    Content   TEXT    NULL,
                    CreatedAt TEXT    NOT NULL
                );";
         cmd.ExecuteNonQuery();
      }

      public static void SaveMyslenka(string name, string? content)
      {
         using var con = new SqliteConnection(Settings.ConnectionString);
         con.Open();

         using var cmd = con.CreateCommand();
         cmd.CommandText = @"
        INSERT INTO Myslenky (Name, Content, CreatedAt)
        VALUES (@name, @content, @createdAt);";

         cmd.Parameters.AddWithValue("@name", name);
         cmd.Parameters.AddWithValue("@content", content ?? (object)DBNull.Value);
         cmd.Parameters.AddWithValue("@createdAt", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));

         cmd.ExecuteNonQuery();
      }

      public static List<Myslenka> GetAllMyslenky()
      {
         var list = new List<Myslenka>();

         using var con = new SqliteConnection(Settings.ConnectionString);
         con.Open();

         using var cmd = con.CreateCommand();
         cmd.CommandText = "SELECT Id, Name, Content, CreatedAt FROM Myslenky ORDER BY CreatedAt DESC;";

         using var reader = cmd.ExecuteReader();
         while (reader.Read())
         {
            list.Add(new Myslenka(
                reader.GetInt32(0),
                reader.GetString(1),
                reader.IsDBNull(2) ? null : reader.GetString(2),
                DateTime.Parse(reader.GetString(3))
            ));
         }

         return list;
      }

      public static void DeleteMyslenka(int id)
      {
         using var con = new SqliteConnection(Settings.ConnectionString);
         con.Open();

         using var cmd = con.CreateCommand();
         cmd.CommandText = "DELETE FROM Myslenky WHERE Id = @id;";
         cmd.Parameters.AddWithValue("@id", id);
         cmd.ExecuteNonQuery();
      }

      public static void UpdateMyslenka(int id, string name, string? content)
      {
         using var con = new SqliteConnection(Settings.ConnectionString);
         con.Open();

         using var cmd = con.CreateCommand();
         cmd.CommandText = @"
        UPDATE Myslenky SET Name = @name, Content = @content
        WHERE Id = @id;";

         cmd.Parameters.AddWithValue("@id", id);
         cmd.Parameters.AddWithValue("@name", name);
         cmd.Parameters.AddWithValue("@content", content ?? (object)DBNull.Value);

         cmd.ExecuteNonQuery();
      }

   }
}
