namespace Matala4Csharp2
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
            Operations = new MenuStrip();
            addAnimalToolStripMenuItem = new ToolStripMenuItem();
            addAnimalToolStripMenuItem1 = new ToolStripMenuItem();
            viewSystemToolStripMenuItem = new ToolStripMenuItem();
            Operations.SuspendLayout();
            SuspendLayout();
            // 
            // Operations
            // 
            Operations.Items.AddRange(new ToolStripItem[] { addAnimalToolStripMenuItem });
            Operations.Location = new Point(0, 0);
            Operations.Name = "Operations";
            Operations.Size = new Size(800, 24);
            Operations.TabIndex = 0;
            Operations.Text = "menuStrip1";
            // 
            // addAnimalToolStripMenuItem
            // 
            addAnimalToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { addAnimalToolStripMenuItem1, viewSystemToolStripMenuItem });
            addAnimalToolStripMenuItem.Name = "addAnimalToolStripMenuItem";
            addAnimalToolStripMenuItem.Size = new Size(70, 20);
            addAnimalToolStripMenuItem.Text = "Operatins";
            // 
            // addAnimalToolStripMenuItem1
            // 
            addAnimalToolStripMenuItem1.Name = "addAnimalToolStripMenuItem1";
            addAnimalToolStripMenuItem1.Size = new Size(180, 22);
            addAnimalToolStripMenuItem1.Text = "Add Animal";
            addAnimalToolStripMenuItem1.Click += addAnimalToolStripMenuItem1_Click;
            // 
            // viewSystemToolStripMenuItem
            // 
            viewSystemToolStripMenuItem.Name = "viewSystemToolStripMenuItem";
            viewSystemToolStripMenuItem.Size = new Size(180, 22);
            viewSystemToolStripMenuItem.Text = "View System";
            viewSystemToolStripMenuItem.Click += viewSystemToolStripMenuItem_Click;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(Operations);
            MainMenuStrip = Operations;
            Name = "MainForm";
            Text = "Form1";
            Operations.ResumeLayout(false);
            Operations.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip Operations;
        private ToolStripMenuItem addAnimalToolStripMenuItem;
        private ToolStripMenuItem addAnimalToolStripMenuItem1;
        private ToolStripMenuItem viewSystemToolStripMenuItem;
    }
}
