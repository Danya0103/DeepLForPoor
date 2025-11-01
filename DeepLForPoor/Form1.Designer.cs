namespace DeepLForPoor
{
    partial class Form1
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
            panel1 = new Panel();
            cmbToLanguage = new ComboBox();
            txtTo = new TextBox();
            panel2 = new Panel();
            cmbFromLanguage = new ComboBox();
            txtFrom = new TextBox();
            btnTranslate = new Button();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.Controls.Add(cmbToLanguage);
            panel1.Controls.Add(txtTo);
            panel1.Location = new Point(401, 64);
            panel1.Name = "panel1";
            panel1.Size = new Size(369, 374);
            panel1.TabIndex = 0;
            // 
            // cmbToLanguage
            // 
            cmbToLanguage.FormattingEnabled = true;
            cmbToLanguage.Location = new Point(215, 17);
            cmbToLanguage.Name = "cmbToLanguage";
            cmbToLanguage.Size = new Size(151, 28);
            cmbToLanguage.TabIndex = 1;
            // 
            // txtTo
            // 
            txtTo.Location = new Point(3, 51);
            txtTo.Multiline = true;
            txtTo.Name = "txtTo";
            txtTo.Size = new Size(363, 306);
            txtTo.TabIndex = 0;
            // 
            // panel2
            // 
            panel2.Controls.Add(cmbFromLanguage);
            panel2.Controls.Add(txtFrom);
            panel2.Location = new Point(12, 64);
            panel2.Name = "panel2";
            panel2.Size = new Size(369, 374);
            panel2.TabIndex = 1;
            // 
            // cmbFromLanguage
            // 
            cmbFromLanguage.FormattingEnabled = true;
            cmbFromLanguage.Location = new Point(215, 17);
            cmbFromLanguage.Name = "cmbFromLanguage";
            cmbFromLanguage.Size = new Size(151, 28);
            cmbFromLanguage.TabIndex = 1;
            // 
            // txtFrom
            // 
            txtFrom.Location = new Point(3, 51);
            txtFrom.Multiline = true;
            txtFrom.Name = "txtFrom";
            txtFrom.Size = new Size(363, 306);
            txtFrom.TabIndex = 0;
            txtFrom.TextChanged += txtFrom_TextChanged;
            // 
            // btnTranslate
            // 
            btnTranslate.Location = new Point(349, 12);
            btnTranslate.Name = "btnTranslate";
            btnTranslate.Size = new Size(94, 29);
            btnTranslate.TabIndex = 2;
            btnTranslate.Text = "Translate";
            btnTranslate.UseVisualStyleBackColor = true;
            btnTranslate.Click += btnTranslate_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnTranslate);
            Controls.Add(panel2);
            Controls.Add(panel1);
            Name = "Form1";
            Text = "Form1";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private TextBox txtTo;
        private ComboBox cmbToLanguage;
        private Panel panel2;
        private ComboBox cmbFromLanguage;
        private TextBox txtFrom;
        private Button btnTranslate;
    }
}
