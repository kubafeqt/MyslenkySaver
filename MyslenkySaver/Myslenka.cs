using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyslenkySaver
{
   public class Myslenka
   {

      public int Id { get; set; }
      public string Name { get; set; }
      public string? Content { get; set; }
      public DateTime CreatedAt { get; set; }

      public Myslenka(int id, string name, string? content, DateTime createdAt)
      {
         Id = id;
         Name = name;
         Content = content;
         CreatedAt = createdAt;
      }
   }
}
