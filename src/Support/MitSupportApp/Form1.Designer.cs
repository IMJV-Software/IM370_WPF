namespace MitSupportApp
{
    partial class Form1
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.btnConvertTable = new System.Windows.Forms.Button();
            this.btnLoadFile = new System.Windows.Forms.Button();
            this.textBox_LoadFile = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.cboTable = new System.Windows.Forms.ComboBox();
            this.btnConvertGemcpp = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // btnConvertTable
            // 
            this.btnConvertTable.Location = new System.Drawing.Point(293, 65);
            this.btnConvertTable.Name = "btnConvertTable";
            this.btnConvertTable.Size = new System.Drawing.Size(96, 26);
            this.btnConvertTable.TabIndex = 0;
            this.btnConvertTable.Text = "Convert Table";
            this.btnConvertTable.UseVisualStyleBackColor = true;
            this.btnConvertTable.Click += new System.EventHandler(this.btnConvert_Click);
            // 
            // btnLoadFile
            // 
            this.btnLoadFile.Location = new System.Drawing.Point(418, 25);
            this.btnLoadFile.Name = "btnLoadFile";
            this.btnLoadFile.Size = new System.Drawing.Size(96, 23);
            this.btnLoadFile.TabIndex = 1;
            this.btnLoadFile.Text = "Load File";
            this.btnLoadFile.UseVisualStyleBackColor = true;
            this.btnLoadFile.Click += new System.EventHandler(this.btnLoadFile_Click);
            // 
            // textBox_LoadFile
            // 
            this.textBox_LoadFile.Location = new System.Drawing.Point(15, 25);
            this.textBox_LoadFile.Name = "textBox_LoadFile";
            this.textBox_LoadFile.Size = new System.Drawing.Size(376, 20);
            this.textBox_LoadFile.TabIndex = 2;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(12, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(106, 13);
            this.label1.TabIndex = 3;
            this.label1.Text = "Database File Name:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(15, 52);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(68, 13);
            this.label2.TabIndex = 4;
            this.label2.Text = "Table Name:";
            // 
            // cboTable
            // 
            this.cboTable.FormattingEnabled = true;
            this.cboTable.Location = new System.Drawing.Point(18, 70);
            this.cboTable.Name = "cboTable";
            this.cboTable.Size = new System.Drawing.Size(249, 21);
            this.cboTable.TabIndex = 5;
            // 
            // btnConvertGemcpp
            // 
            this.btnConvertGemcpp.Location = new System.Drawing.Point(417, 62);
            this.btnConvertGemcpp.Name = "btnConvertGemcpp";
            this.btnConvertGemcpp.Size = new System.Drawing.Size(96, 26);
            this.btnConvertGemcpp.TabIndex = 6;
            this.btnConvertGemcpp.Text = "Convert Gemcpp";
            this.btnConvertGemcpp.UseVisualStyleBackColor = true;
            this.btnConvertGemcpp.Click += new System.EventHandler(this.btnConvertGemcpp_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(530, 100);
            this.Controls.Add(this.btnConvertGemcpp);
            this.Controls.Add(this.cboTable);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.textBox_LoadFile);
            this.Controls.Add(this.btnLoadFile);
            this.Controls.Add(this.btnConvertTable);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Fixed3D;
            this.Name = "Form1";
            this.Text = "DataBase Converter";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnConvertTable;
        private System.Windows.Forms.Button btnLoadFile;
        private System.Windows.Forms.TextBox textBox_LoadFile;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ComboBox cboTable;
        private System.Windows.Forms.Button btnConvertGemcpp;
    }
}

