namespace WinFormsApp2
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
            components = new System.ComponentModel.Container();
            contextMenuStrip1 = new ContextMenuStrip(components);
            panel1 = new Panel();
            label3 = new Label();
            label2 = new Label();
            lbModule = new Label();
            label1 = new Label();
            lbBrowse = new Button();
            button1 = new Button();
            textBox3 = new TextBox();
            textBox2 = new TextBox();
            textBox1 = new TextBox();
            label4 = new Label();
            label5 = new Label();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // contextMenuStrip1
            // 
            contextMenuStrip1.ImageScalingSize = new Size(20, 20);
            contextMenuStrip1.Name = "contextMenuStrip1";
            contextMenuStrip1.Size = new Size(61, 4);
            // 
            // panel1
            // 
            panel1.BackColor = Color.Linen;
            panel1.Controls.Add(label5);
            panel1.Controls.Add(label3);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(lbModule);
            panel1.Controls.Add(label1);
            panel1.Controls.Add(lbBrowse);
            panel1.Controls.Add(button1);
            panel1.Controls.Add(textBox3);
            panel1.Controls.Add(textBox2);
            panel1.Controls.Add(textBox1);
            panel1.Location = new Point(1, 53);
            panel1.Name = "panel1";
            panel1.Size = new Size(800, 347);
            panel1.TabIndex = 1;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(35, 140);
            label3.Name = "label3";
            label3.Size = new Size(67, 20);
            label3.TabIndex = 9;
            label3.Text = "File Path:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(29, 91);
            label2.Name = "label2";
            label2.Size = new Size(73, 20);
            label2.TabIndex = 8;
            label2.Text = "Semester:";
            // 
            // lbModule
            // 
            lbModule.AutoSize = true;
            lbModule.Location = new Point(39, 46);
            lbModule.Name = "lbModule";
            lbModule.Size = new Size(63, 20);
            lbModule.TabIndex = 7;
            lbModule.Text = "Module:";
            lbModule.Click += label2_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(29, 39);
            label1.Name = "label1";
            label1.Size = new Size(0, 20);
            label1.TabIndex = 6;
            label1.Click += label1_Click;
            // 
            // lbBrowse
            // 
            lbBrowse.BackColor = Color.DimGray;
            lbBrowse.Location = new Point(425, 140);
            lbBrowse.Name = "lbBrowse";
            lbBrowse.Size = new Size(94, 29);
            lbBrowse.TabIndex = 4;
            lbBrowse.Text = "Browse";
            lbBrowse.UseVisualStyleBackColor = false;
            lbBrowse.Click += button2_Click;
            // 
            // button1
            // 
            button1.BackColor = Color.OliveDrab;
            button1.Location = new Point(141, 197);
            button1.Name = "button1";
            button1.Size = new Size(149, 34);
            button1.TabIndex = 3;
            button1.Text = "Save Material";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // textBox3
            // 
            textBox3.Location = new Point(141, 140);
            textBox3.Name = "textBox3";
            textBox3.Size = new Size(267, 27);
            textBox3.TabIndex = 2;
            textBox3.TextChanged += textBox3_TextChanged;
            // 
            // textBox2
            // 
            textBox2.Location = new Point(141, 88);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(267, 27);
            textBox2.TabIndex = 1;
            textBox2.TextChanged += textBox2_TextChanged;
            // 
            // textBox1
            // 
            textBox1.BackColor = SystemColors.InactiveBorder;
            textBox1.ForeColor = SystemColors.ActiveCaptionText;
            textBox1.Location = new Point(141, 43);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(267, 27);
            textBox1.TabIndex = 0;
            textBox1.TextChanged += textBox1_TextChanged;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(266, 9);
            label4.Name = "label4";
            label4.Size = new Size(309, 20);
            label4.TabIndex = 5;
            label4.Text = "                          Upload Tab                              ";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(29, 10);
            label5.Name = "label5";
            label5.Size = new Size(141, 20);
            label5.TabIndex = 6;
            label5.Text = "Enter Details Below:";
            label5.Click += label5_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ControlLightLight;
            ClientSize = new Size(800, 450);
            Controls.Add(label4);
            Controls.Add(panel1);
            Name = "Form1";
            Text = "Form1";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ContextMenuStrip contextMenuStrip1;
        private Panel panel1;
        private Label label1;
        private Button lbBrowse;
        private Button button1;
        private TextBox textBox3;
        private TextBox textBox2;
        private TextBox textBox1;
        private Label lbModule;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
    }
}
