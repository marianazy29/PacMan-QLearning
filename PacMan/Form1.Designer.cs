namespace PacMan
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
            btnReset = new Button();
            btnPaso = new Button();
            rtxtbox = new RichTextBox();
            SuspendLayout();
            // 
            // btnReset
            // 
            btnReset.Location = new Point(126, 350);
            btnReset.Name = "btnReset";
            btnReset.Size = new Size(67, 29);
            btnReset.TabIndex = 0;
            btnReset.Text = "Reset";
            btnReset.UseVisualStyleBackColor = true;
            btnReset.Click += btnReset_Click;
            // 
            // btnPaso
            // 
            btnPaso.Location = new Point(24, 350);
            btnPaso.Name = "btnPaso";
            btnPaso.Size = new Size(94, 29);
            btnPaso.TabIndex = 1;
            btnPaso.Text = "Paso";
            btnPaso.UseVisualStyleBackColor = true;
            btnPaso.Click += btnPaso_Click;
            // 
            // rtxtbox
            // 
            rtxtbox.BackColor = Color.Black;
            rtxtbox.ForeColor = Color.FromArgb(0, 192, 192);
            rtxtbox.Location = new Point(13, 385);
            rtxtbox.Name = "rtxtbox";
            rtxtbox.Size = new Size(417, 194);
            rtxtbox.TabIndex = 2;
            rtxtbox.Text = "";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(443, 593);
            Controls.Add(rtxtbox);
            Controls.Add(btnPaso);
            Controls.Add(btnReset);
            Name = "Form1";
            Padding = new Padding(10, 0, 0, 0);
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Form1";
            Click += btnPaso_Click;
            ResumeLayout(false);
        }

        #endregion

        private Button btnReset;
        private Button btnPaso;
        private RichTextBox rtxtbox;
    }
}
