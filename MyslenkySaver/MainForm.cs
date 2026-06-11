using MyslenkySaver.DB_Access;
using System.Windows.Forms;

namespace MyslenkySaver
{
   public partial class MainForm : Form
   {
      #region init
      public MainForm()
      {
         InitializeComponent();
         LoadDefPanelSizesAndLocations();
         SQLite_Basics.InitializeDatabase();
      }

      private void LoadDefPanelSizesAndLocations()
      {
         foreach (Panel panel in Controls.OfType<Panel>())
         {
            panel.Location = Settings.panelLocation;
            panel.Size = Settings.panelSize;
         }
         Settings.panelButtonMap = new() //for switch enabled buttons when opened panel
         {
            { panelMain, btnMainPanel },
            { panelShow, btnShowPanel }
         };
         SwitchPanelVisible(panelMain);
         SwitchButton(panelMain);
      }
      #endregion

      #region Panel Write
      private void btnMyslenkaSave_Click(object sender, EventArgs e)
      {
         string name = tbMyslenkaName.Text.Trim();
         string? content = string.IsNullOrWhiteSpace(rtbMyslenka.Text) ? null : rtbMyslenka.Text;

         if (string.IsNullOrWhiteSpace(name))
         {
            MessageBox.Show("Zadej název myšlenky.", "Chyba", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
         }

         SQLite_Basics.SaveMyslenka(name, content);
         MessageBox.Show($"Myšlenka {name} uložena.", "OK", MessageBoxButtons.OK, MessageBoxIcon.Information);

         tbMyslenkaName.Clear();
         rtbMyslenka.Clear();
      }

      private void tbMyslenkaName_TextChanged(object sender, EventArgs e)
      {
         int textWidth = TextRenderer.MeasureText(tbMyslenkaName.Text, tbMyslenkaName.Font).Width;
         if (textWidth >= tbMyslenkaName.Width)
         {
            tbMyslenkaName.MaxLength = tbMyslenkaName.Text.Length;
         }
         else
         {
            tbMyslenkaName.MaxLength = int.MaxValue;
         }
      }
      #endregion


      #region Panel Show
      private void DisplayCurrentMyslenka()
      {
         if (_myslenky.Count == 0)
         {
            tbMyslenkaNameShow.Text = "";
            rtbMyslenkaContentShow.Text = "";
            lbSwitchMyslenka.Text = "Žádné myšlenky";
            lbMyslenkyCount.Text = "";
            lbCreatedAt.Text = "";
            return;
         }

         var m = _myslenky[_currentIndex];
         tbMyslenkaNameShow.Text = m.Name;
         rtbMyslenkaContentShow.Text = m.Content ?? "";
         lbCreatedAt.Text = $"Vytvořeno: {m.CreatedAt:g}";
         lbMyslenkyCount.Text = $"{_currentIndex + 1} / {_myslenky.Count}";
      }

      private void btnPrevMyslenka_Click(object sender, EventArgs e)
      {
         if (_myslenky.Count == 0) return;
         _currentIndex = (_currentIndex - 1 + _myslenky.Count) % _myslenky.Count;
         DisplayCurrentMyslenka();
      }

      private void btnNextMyslenka_Click(object sender, EventArgs e)
      {
         if (_myslenky.Count == 0) return;
         _currentIndex = (_currentIndex + 1) % _myslenky.Count;
         DisplayCurrentMyslenka();
      }

      private void btnEditMyslenka_Click(object sender, EventArgs e)
      {
         if (_myslenky.Count == 0) return;

         var m = _myslenky[_currentIndex];

         tbMyslenkaNameShow.ReadOnly = false;
         rtbMyslenkaContentShow.ReadOnly = false;
         btnEditMyslenka.Text = "Uložit";
         btnEditMyslenka.Click -= btnEditMyslenka_Click;
         btnEditMyslenka.Click += btnSaveEdit_Click;
      }

      private void btnSaveEdit_Click(object sender, EventArgs e)
      {
         var m = _myslenky[_currentIndex];
         string name = tbMyslenkaNameShow.Text.Trim();
         string? content = string.IsNullOrWhiteSpace(rtbMyslenkaContentShow.Text) ? null : rtbMyslenkaContentShow.Text;

         if (string.IsNullOrWhiteSpace(name))
         {
            MessageBox.Show("Název nesmí být prázdný.", "Chyba", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
         }

         SQLite_Basics.UpdateMyslenka(m.Id, name, content);
         m.Name = name;
         m.Content = content;

         tbMyslenkaNameShow.ReadOnly = true;
         rtbMyslenkaContentShow.ReadOnly = true;
         btnEditMyslenka.Text = "Edit myslenka";
         btnEditMyslenka.Click -= btnSaveEdit_Click;
         btnEditMyslenka.Click += btnEditMyslenka_Click;
      }

      private void btnDeleteMyslenka_Click(object sender, EventArgs e)
      {
         if (_myslenky.Count == 0) return;

         var m = _myslenky[_currentIndex];
         var result = MessageBox.Show($"Smazat myšlenku \"{m.Name}\"?", "Potvrdit", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
         if (result != DialogResult.Yes) return;

         SQLite_Basics.DeleteMyslenka(m.Id);
         _myslenky.RemoveAt(_currentIndex);

         if (_myslenky.Count == 0)
            _currentIndex = 0;
         else
            _currentIndex = Math.Min(_currentIndex, _myslenky.Count - 1);

         DisplayCurrentMyslenka();
      }

      private void tbMyslenkaNameShow_TextChanged(object sender, EventArgs e)
      {
         int textWidth = TextRenderer.MeasureText(tbMyslenkaNameShow.Text, tbMyslenkaName.Font).Width;
         if (textWidth >= tbMyslenkaNameShow.Width)
         {
            tbMyslenkaNameShow.MaxLength = tbMyslenkaNameShow.Text.Length;
         }
         else
         {
            tbMyslenkaNameShow.MaxLength = int.MaxValue;
         }
      }

      #endregion

      #region Panel Switching
      private void btnMainPanel_Click(object sender, EventArgs e)
      {
         SwitchPanelVisible(panelMain);
         SwitchButton(panelMain);
      }

      private List<Myslenka> _myslenky = new();
      private int _currentIndex = 0;
      private void btnShowPanel_Click(object sender, EventArgs e)
      {
         SwitchPanelVisible(panelShow);
         SwitchButton(panelShow);
         _myslenky = SQLite_Basics.GetAllMyslenky();
         _currentIndex = 0;
         DisplayCurrentMyslenka();
      }

      private void SwitchPanelVisible(Panel showPanel)
      {
         foreach (Panel panel in Controls.OfType<Panel>())
         {
            panel.Hide();
         }
         showPanel.Show();
      }

      private void SwitchButton(Panel activePanel)
      {
         foreach (var kvp in Settings.panelButtonMap)
         {
            if (kvp.Key == activePanel)
            {
               kvp.Value.Enabled = false;
            }
            else
            {
               kvp.Value.Enabled = true;
            }
         }
      }

      #endregion
   }
}
