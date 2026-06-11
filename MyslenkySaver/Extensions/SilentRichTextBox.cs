using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyslenkySaver
{
   public class SilentRichTextBox : RichTextBox
   {
      protected override void WndProc(ref Message m)
      {
         if (m.Msg == 0x0100 || m.Msg == 0x0102) // WM_KEYDOWN, WM_CHAR
         {
            if (ReadOnly) return;
         }
         base.WndProc(ref m);
      }
   }
}
