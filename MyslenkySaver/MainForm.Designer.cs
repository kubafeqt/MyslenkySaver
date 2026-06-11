namespace MyslenkySaver
{
   partial class MainForm
   {
      /// <summary>
      ///  Required designer variable.
      /// </summary>
      private System.ComponentModel.IContainer components = null;

      /// <summary>
      ///  Clean up any resources being used.
      /// </summary>
      /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
      protected override void Dispose(bool disposing)
      {
         if (disposing && (components != null))
         {
            components.Dispose();
         }
         base.Dispose(disposing);
      }

      #region Windows Form Designer generated code

      /// <summary>
      ///  Required method for Designer support - do not modify
      ///  the contents of this method with the code editor.
      /// </summary>
      private void InitializeComponent()
      {
         rtbMyslenka = new RichTextBox();
         tbMyslenkaName = new TextBox();
         lbMyslenkaName = new Label();
         btnMyslenkaSave = new Button();
         panelMain = new Panel();
         btnMainPanel = new Button();
         btnShowPanel = new Button();
         panelShow = new Panel();
         lbMyslenkyCount = new Label();
         lbCreatedAt = new Label();
         btnDeleteMyslenka = new Button();
         btnEditMyslenka = new Button();
         tbMyslenkaNameShow = new SilentTextBox();
         lbMyslenka = new Label();
         rtbMyslenkaContentShow = new SilentRichTextBox();
         lbSwitchMyslenka = new Label();
         btnNextMyslenka = new Button();
         btnPrevMyslenka = new Button();
         button1 = new Button();
         panelMain.SuspendLayout();
         panelShow.SuspendLayout();
         SuspendLayout();
         // 
         // rtbMyslenka
         // 
         rtbMyslenka.Location = new Point(14, 42);
         rtbMyslenka.Name = "rtbMyslenka";
         rtbMyslenka.Size = new Size(1265, 705);
         rtbMyslenka.TabIndex = 3;
         rtbMyslenka.Text = "";
         // 
         // tbMyslenkaName
         // 
         tbMyslenkaName.Location = new Point(76, 13);
         tbMyslenkaName.Name = "tbMyslenkaName";
         tbMyslenkaName.Size = new Size(1122, 23);
         tbMyslenkaName.TabIndex = 2;
         tbMyslenkaName.TextChanged += tbMyslenkaName_TextChanged;
         // 
         // lbMyslenkaName
         // 
         lbMyslenkaName.AutoSize = true;
         lbMyslenkaName.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
         lbMyslenkaName.Location = new Point(14, 12);
         lbMyslenkaName.Name = "lbMyslenkaName";
         lbMyslenkaName.Size = new Size(56, 20);
         lbMyslenkaName.TabIndex = 2;
         lbMyslenkaName.Text = "Název:";
         // 
         // btnMyslenkaSave
         // 
         btnMyslenkaSave.Location = new Point(1204, 13);
         btnMyslenkaSave.Name = "btnMyslenkaSave";
         btnMyslenkaSave.Size = new Size(75, 23);
         btnMyslenkaSave.TabIndex = 4;
         btnMyslenkaSave.Text = "save";
         btnMyslenkaSave.UseVisualStyleBackColor = true;
         btnMyslenkaSave.Click += btnMyslenkaSave_Click;
         // 
         // panelMain
         // 
         panelMain.Controls.Add(lbMyslenkaName);
         panelMain.Controls.Add(btnMyslenkaSave);
         panelMain.Controls.Add(rtbMyslenka);
         panelMain.Controls.Add(tbMyslenkaName);
         panelMain.Location = new Point(178, 6);
         panelMain.Name = "panelMain";
         panelMain.Size = new Size(315, 103);
         panelMain.TabIndex = 4;
         // 
         // btnMainPanel
         // 
         btnMainPanel.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
         btnMainPanel.Location = new Point(16, 6);
         btnMainPanel.Name = "btnMainPanel";
         btnMainPanel.Size = new Size(75, 29);
         btnMainPanel.TabIndex = 0;
         btnMainPanel.Text = "Write";
         btnMainPanel.UseVisualStyleBackColor = true;
         btnMainPanel.Click += btnMainPanel_Click;
         // 
         // btnShowPanel
         // 
         btnShowPanel.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
         btnShowPanel.Location = new Point(97, 6);
         btnShowPanel.Name = "btnShowPanel";
         btnShowPanel.Size = new Size(75, 29);
         btnShowPanel.TabIndex = 1;
         btnShowPanel.Text = "Show";
         btnShowPanel.UseVisualStyleBackColor = true;
         btnShowPanel.Click += btnShowPanel_Click;
         // 
         // panelShow
         // 
         panelShow.Controls.Add(lbMyslenkyCount);
         panelShow.Controls.Add(lbCreatedAt);
         panelShow.Controls.Add(btnDeleteMyslenka);
         panelShow.Controls.Add(btnEditMyslenka);
         panelShow.Controls.Add(tbMyslenkaNameShow);
         panelShow.Controls.Add(lbMyslenka);
         panelShow.Controls.Add(rtbMyslenkaContentShow);
         panelShow.Controls.Add(lbSwitchMyslenka);
         panelShow.Controls.Add(btnNextMyslenka);
         panelShow.Controls.Add(btnPrevMyslenka);
         panelShow.Controls.Add(button1);
         panelShow.Location = new Point(14, 42);
         panelShow.Name = "panelShow";
         panelShow.Size = new Size(1276, 711);
         panelShow.TabIndex = 7;
         // 
         // lbMyslenkyCount
         // 
         lbMyslenkyCount.AutoSize = true;
         lbMyslenkyCount.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
         lbMyslenkyCount.Location = new Point(353, 23);
         lbMyslenkyCount.Name = "lbMyslenkyCount";
         lbMyslenkyCount.Size = new Size(51, 20);
         lbMyslenkyCount.TabIndex = 18;
         lbMyslenkyCount.Text = "Count";
         // 
         // lbCreatedAt
         // 
         lbCreatedAt.AutoSize = true;
         lbCreatedAt.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
         lbCreatedAt.Location = new Point(597, 23);
         lbCreatedAt.Name = "lbCreatedAt";
         lbCreatedAt.Size = new Size(85, 20);
         lbCreatedAt.TabIndex = 17;
         lbCreatedAt.Text = "Created at:";
         // 
         // btnDeleteMyslenka
         // 
         btnDeleteMyslenka.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
         btnDeleteMyslenka.Location = new Point(904, 20);
         btnDeleteMyslenka.Name = "btnDeleteMyslenka";
         btnDeleteMyslenka.Size = new Size(169, 27);
         btnDeleteMyslenka.TabIndex = 4;
         btnDeleteMyslenka.Text = "Delete myšlenka";
         btnDeleteMyslenka.UseVisualStyleBackColor = true;
         btnDeleteMyslenka.Click += btnDeleteMyslenka_Click;
         // 
         // btnEditMyslenka
         // 
         btnEditMyslenka.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
         btnEditMyslenka.Location = new Point(1079, 20);
         btnEditMyslenka.Name = "btnEditMyslenka";
         btnEditMyslenka.Size = new Size(169, 27);
         btnEditMyslenka.TabIndex = 5;
         btnEditMyslenka.Text = "Edit myšlenka";
         btnEditMyslenka.UseVisualStyleBackColor = true;
         btnEditMyslenka.Click += btnEditMyslenka_Click;
         // 
         // tbMyslenkaNameShow
         // 
         tbMyslenkaNameShow.Location = new Point(102, 57);
         tbMyslenkaNameShow.Name = "tbMyslenkaNameShow";
         tbMyslenkaNameShow.ReadOnly = true;
         tbMyslenkaNameShow.Size = new Size(1146, 23);
         tbMyslenkaNameShow.TabIndex = 6;
         tbMyslenkaNameShow.TextChanged += tbMyslenkaNameShow_TextChanged;
         // 
         // lbMyslenka
         // 
         lbMyslenka.AutoSize = true;
         lbMyslenka.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
         lbMyslenka.Location = new Point(17, 57);
         lbMyslenka.Name = "lbMyslenka";
         lbMyslenka.Size = new Size(79, 20);
         lbMyslenka.TabIndex = 12;
         lbMyslenka.Text = "Myšlenka:";
         // 
         // rtbMyslenkaContentShow
         // 
         rtbMyslenkaContentShow.Location = new Point(17, 88);
         rtbMyslenkaContentShow.Name = "rtbMyslenkaContentShow";
         rtbMyslenkaContentShow.ReadOnly = true;
         rtbMyslenkaContentShow.Size = new Size(1231, 598);
         rtbMyslenkaContentShow.TabIndex = 7;
         rtbMyslenkaContentShow.Text = "";
         // 
         // lbSwitchMyslenka
         // 
         lbSwitchMyslenka.AutoSize = true;
         lbSwitchMyslenka.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
         lbSwitchMyslenka.Location = new Point(17, 23);
         lbSwitchMyslenka.Name = "lbSwitchMyslenka";
         lbSwitchMyslenka.Size = new Size(125, 20);
         lbSwitchMyslenka.TabIndex = 10;
         lbSwitchMyslenka.Text = "Přepni Myšlenku";
         // 
         // btnNextMyslenka
         // 
         btnNextMyslenka.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold);
         btnNextMyslenka.Location = new Point(257, 20);
         btnNextMyslenka.Name = "btnNextMyslenka";
         btnNextMyslenka.Size = new Size(80, 27);
         btnNextMyslenka.TabIndex = 3;
         btnNextMyslenka.Text = " >";
         btnNextMyslenka.UseVisualStyleBackColor = true;
         btnNextMyslenka.Click += btnNextMyslenka_Click;
         // 
         // btnPrevMyslenka
         // 
         btnPrevMyslenka.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold);
         btnPrevMyslenka.Location = new Point(171, 20);
         btnPrevMyslenka.Name = "btnPrevMyslenka";
         btnPrevMyslenka.Size = new Size(80, 27);
         btnPrevMyslenka.TabIndex = 2;
         btnPrevMyslenka.Text = "<";
         btnPrevMyslenka.UseVisualStyleBackColor = true;
         btnPrevMyslenka.Click += btnPrevMyslenka_Click;
         // 
         // button1
         // 
         button1.Location = new Point(34, 23);
         button1.Name = "button1";
         button1.Size = new Size(0, 0);
         button1.TabIndex = 0;
         button1.Text = "button1";
         button1.UseVisualStyleBackColor = true;
         // 
         // MainForm
         // 
         AutoScaleDimensions = new SizeF(7F, 15F);
         AutoScaleMode = AutoScaleMode.Font;
         ClientSize = new Size(1318, 777);
         Controls.Add(panelShow);
         Controls.Add(btnShowPanel);
         Controls.Add(btnMainPanel);
         Controls.Add(panelMain);
         Name = "MainForm";
         Text = "MyslenkySaver";
         panelMain.ResumeLayout(false);
         panelMain.PerformLayout();
         panelShow.ResumeLayout(false);
         panelShow.PerformLayout();
         ResumeLayout(false);
      }

      #endregion

      private RichTextBox rtbMyslenka;
      private TextBox tbMyslenkaName;
      private Label lbMyslenkaName;
      private Button btnMyslenkaSave;
      private Panel panelMain;
      private Button btnMainPanel;
      private Button btnShowPanel;
      private Panel panelShow;
      private Button button1;
      private Label lbMyslenka;
      private SilentRichTextBox rtbMyslenkaContentShow;
      private Label lbSwitchMyslenka;
      private Button btnNextMyslenka;
      private Button btnPrevMyslenka;
      private SilentTextBox tbMyslenkaNameShow;
      private Button btnEditMyslenka;
      private Button btnDeleteMyslenka;
      private Label lbCreatedAt;
      private Label lbMyslenkyCount;
   }
}
