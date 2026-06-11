using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyslenkySaver
{
   public class Settings
   {
      public static Point panelLocation = new(14, 42);
      public static Size panelSize = new(1280, 705);

      public static Dictionary<Panel, Button> panelButtonMap = new();

      public static string DbPath = Path.Combine(Application.StartupPath, "sqlite.db");
      public static string ConnectionString => $"Data Source={DbPath}";


   }
}
