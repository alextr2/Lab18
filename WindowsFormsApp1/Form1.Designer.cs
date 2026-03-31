namespace WindowsFormsApp1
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
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.ResultBox = new System.Windows.Forms.ListBox();
            this.SortButton = new System.Windows.Forms.Button();
            this.SumBeforeMinButton = new System.Windows.Forms.Button();
            this.PositiveSum = new System.Windows.Forms.Button();
            this.CreateButton = new System.Windows.Forms.Button();
            this.ImportTextBox = new System.Windows.Forms.TextBox();
            this.tabPage2 = new System.Windows.Forms.TabPage();
            this.FirstNumber = new System.Windows.Forms.Button();
            this.DisplayListBox = new System.Windows.Forms.ListBox();
            this.DisplayButton = new System.Windows.Forms.Button();
            this.ThirdRowTextBox = new System.Windows.Forms.TextBox();
            this.SecondRowTextBox = new System.Windows.Forms.TextBox();
            this.FirstRowTextBox = new System.Windows.Forms.TextBox();
            this.LastNumber = new System.Windows.Forms.Button();
            this.CreateArrayButton = new System.Windows.Forms.Button();
            this.tabControl1.SuspendLayout();
            this.tabPage1.SuspendLayout();
            this.tabPage2.SuspendLayout();
            this.SuspendLayout();
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tabPage1);
            this.tabControl1.Controls.Add(this.tabPage2);
            this.tabControl1.Location = new System.Drawing.Point(0, 0);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(800, 451);
            this.tabControl1.TabIndex = 0;
            // 
            // tabPage1
            // 
            this.tabPage1.Controls.Add(this.ResultBox);
            this.tabPage1.Controls.Add(this.SortButton);
            this.tabPage1.Controls.Add(this.SumBeforeMinButton);
            this.tabPage1.Controls.Add(this.PositiveSum);
            this.tabPage1.Controls.Add(this.CreateButton);
            this.tabPage1.Controls.Add(this.ImportTextBox);
            this.tabPage1.Location = new System.Drawing.Point(4, 22);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage1.Size = new System.Drawing.Size(792, 425);
            this.tabPage1.TabIndex = 0;
            this.tabPage1.Text = "Одновимірні масиви";
            this.tabPage1.UseVisualStyleBackColor = true;
            // 
            // ResultBox
            // 
            this.ResultBox.FormattingEnabled = true;
            this.ResultBox.Location = new System.Drawing.Point(319, 8);
            this.ResultBox.Name = "ResultBox";
            this.ResultBox.Size = new System.Drawing.Size(453, 186);
            this.ResultBox.TabIndex = 6;
            // 
            // SortButton
            // 
            this.SortButton.Location = new System.Drawing.Point(224, 66);
            this.SortButton.Name = "SortButton";
            this.SortButton.Size = new System.Drawing.Size(89, 23);
            this.SortButton.TabIndex = 4;
            this.SortButton.Text = "Sort";
            this.SortButton.UseVisualStyleBackColor = true;
            this.SortButton.Click += new System.EventHandler(this.SortButton_Click);
            // 
            // SumBeforeMinButton
            // 
            this.SumBeforeMinButton.Location = new System.Drawing.Point(224, 37);
            this.SumBeforeMinButton.Name = "SumBeforeMinButton";
            this.SumBeforeMinButton.Size = new System.Drawing.Size(89, 23);
            this.SumBeforeMinButton.TabIndex = 3;
            this.SumBeforeMinButton.Text = "SumBeforeMin";
            this.SumBeforeMinButton.UseVisualStyleBackColor = true;
            this.SumBeforeMinButton.Click += new System.EventHandler(this.SumBeforeMinButton_Click);
            // 
            // PositiveSum
            // 
            this.PositiveSum.Location = new System.Drawing.Point(224, 8);
            this.PositiveSum.Name = "PositiveSum";
            this.PositiveSum.Size = new System.Drawing.Size(89, 23);
            this.PositiveSum.TabIndex = 2;
            this.PositiveSum.Text = "PositiveSum";
            this.PositiveSum.UseVisualStyleBackColor = true;
            this.PositiveSum.Click += new System.EventHandler(this.PositiveSum_Click);
            // 
            // CreateButton
            // 
            this.CreateButton.Location = new System.Drawing.Point(143, 8);
            this.CreateButton.Name = "CreateButton";
            this.CreateButton.Size = new System.Drawing.Size(75, 23);
            this.CreateButton.TabIndex = 1;
            this.CreateButton.Text = "Create";
            this.CreateButton.UseVisualStyleBackColor = true;
            this.CreateButton.Click += new System.EventHandler(this.CreateButton_Click);
            // 
            // ImportTextBox
            // 
            this.ImportTextBox.Location = new System.Drawing.Point(8, 8);
            this.ImportTextBox.Name = "ImportTextBox";
            this.ImportTextBox.Size = new System.Drawing.Size(129, 20);
            this.ImportTextBox.TabIndex = 0;
            this.ImportTextBox.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.ImportTextBox_KeyPress);
            // 
            // tabPage2
            // 
            this.tabPage2.Controls.Add(this.CreateArrayButton);
            this.tabPage2.Controls.Add(this.LastNumber);
            this.tabPage2.Controls.Add(this.FirstNumber);
            this.tabPage2.Controls.Add(this.DisplayListBox);
            this.tabPage2.Controls.Add(this.DisplayButton);
            this.tabPage2.Controls.Add(this.ThirdRowTextBox);
            this.tabPage2.Controls.Add(this.SecondRowTextBox);
            this.tabPage2.Controls.Add(this.FirstRowTextBox);
            this.tabPage2.Location = new System.Drawing.Point(4, 22);
            this.tabPage2.Name = "tabPage2";
            this.tabPage2.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage2.Size = new System.Drawing.Size(792, 425);
            this.tabPage2.TabIndex = 1;
            this.tabPage2.Text = "Двовимірні масиви";
            this.tabPage2.UseVisualStyleBackColor = true;
            // 
            // FirstNumber
            // 
            this.FirstNumber.Location = new System.Drawing.Point(114, 29);
            this.FirstNumber.Name = "FirstNumber";
            this.FirstNumber.Size = new System.Drawing.Size(75, 23);
            this.FirstNumber.TabIndex = 5;
            this.FirstNumber.Text = "Перше число";
            this.FirstNumber.UseVisualStyleBackColor = true;
            this.FirstNumber.Click += new System.EventHandler(this.FirstNumber_Click);
            // 
            // DisplayListBox
            // 
            this.DisplayListBox.FormattingEnabled = true;
            this.DisplayListBox.Location = new System.Drawing.Point(205, 6);
            this.DisplayListBox.Name = "DisplayListBox";
            this.DisplayListBox.Size = new System.Drawing.Size(569, 108);
            this.DisplayListBox.TabIndex = 4;
            // 
            // DisplayButton
            // 
            this.DisplayButton.Location = new System.Drawing.Point(114, 4);
            this.DisplayButton.Name = "DisplayButton";
            this.DisplayButton.Size = new System.Drawing.Size(75, 23);
            this.DisplayButton.TabIndex = 3;
            this.DisplayButton.Text = "Масив";
            this.DisplayButton.UseVisualStyleBackColor = true;
            this.DisplayButton.Click += new System.EventHandler(this.DisplayButton_Click);
            // 
            // ThirdRowTextBox
            // 
            this.ThirdRowTextBox.Location = new System.Drawing.Point(8, 58);
            this.ThirdRowTextBox.Name = "ThirdRowTextBox";
            this.ThirdRowTextBox.Size = new System.Drawing.Size(100, 20);
            this.ThirdRowTextBox.TabIndex = 2;
            this.ThirdRowTextBox.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.ThirdRowTextBox_KeyPress);
            // 
            // SecondRowTextBox
            // 
            this.SecondRowTextBox.Location = new System.Drawing.Point(8, 32);
            this.SecondRowTextBox.Name = "SecondRowTextBox";
            this.SecondRowTextBox.Size = new System.Drawing.Size(100, 20);
            this.SecondRowTextBox.TabIndex = 1;
            this.SecondRowTextBox.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.SecondRowTextBox_KeyPress);
            // 
            // FirstRowTextBox
            // 
            this.FirstRowTextBox.Location = new System.Drawing.Point(8, 6);
            this.FirstRowTextBox.Name = "FirstRowTextBox";
            this.FirstRowTextBox.Size = new System.Drawing.Size(100, 20);
            this.FirstRowTextBox.TabIndex = 0;
            this.FirstRowTextBox.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.FirstRowTextBox_KeyPress);
            // 
            // LastNumber
            // 
            this.LastNumber.Location = new System.Drawing.Point(114, 58);
            this.LastNumber.Name = "LastNumber";
            this.LastNumber.Size = new System.Drawing.Size(75, 23);
            this.LastNumber.TabIndex = 6;
            this.LastNumber.Text = "Останнє число";
            this.LastNumber.UseVisualStyleBackColor = true;
            this.LastNumber.Click += new System.EventHandler(this.LastNumber_Click);
            // 
            // CreateArrayButton
            // 
            this.CreateArrayButton.Location = new System.Drawing.Point(8, 84);
            this.CreateArrayButton.Name = "CreateArrayButton";
            this.CreateArrayButton.Size = new System.Drawing.Size(100, 23);
            this.CreateArrayButton.TabIndex = 7;
            this.CreateArrayButton.Text = "Створити";
            this.CreateArrayButton.UseVisualStyleBackColor = true;
            this.CreateArrayButton.Click += new System.EventHandler(this.CreateArrayButton_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.tabControl1);
            this.Name = "Form1";
            this.Text = "Form1";
            this.tabControl1.ResumeLayout(false);
            this.tabPage1.ResumeLayout(false);
            this.tabPage1.PerformLayout();
            this.tabPage2.ResumeLayout(false);
            this.tabPage2.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabPage1;
        private System.Windows.Forms.TabPage tabPage2;
        private System.Windows.Forms.Button CreateButton;
        private System.Windows.Forms.TextBox ImportTextBox;
        private System.Windows.Forms.Button SortButton;
        private System.Windows.Forms.Button SumBeforeMinButton;
        private System.Windows.Forms.Button PositiveSum;
        private System.Windows.Forms.ListBox ResultBox;
        private System.Windows.Forms.Button FirstNumber;
        private System.Windows.Forms.ListBox DisplayListBox;
        private System.Windows.Forms.Button DisplayButton;
        private System.Windows.Forms.TextBox ThirdRowTextBox;
        private System.Windows.Forms.TextBox SecondRowTextBox;
        private System.Windows.Forms.TextBox FirstRowTextBox;
        private System.Windows.Forms.Button LastNumber;
        private System.Windows.Forms.Button CreateArrayButton;
    }
}

