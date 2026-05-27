namespace WindowsFormsApp5
{
    partial class Form1
    {
        /// <summary>
        /// Обязательная переменная конструктора.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Освободить все используемые ресурсы.
        /// </summary>
        /// <param name="disposing">истинно, если управляемый ресурс должен быть удален; иначе ложно.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Код, автоматически созданный конструктором форм Windows

        /// <summary>
        /// Требуемый метод для поддержки конструктора — не изменяйте 
        /// содержимое этого метода с помощью редактора кода.
        /// </summary>
        private void InitializeComponent()
        {
            this.listBoxStrings = new System.Windows.Forms.ListBox();
            this.txtI = new System.Windows.Forms.TextBox();
            this.txtJ = new System.Windows.Forms.TextBox();
            this.lblResult = new System.Windows.Forms.Label();
            this.btnStart = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // listBoxStrings
            // 
            this.listBoxStrings.FormattingEnabled = true;
            this.listBoxStrings.ItemHeight = 16;
            this.listBoxStrings.Items.AddRange(new object[] {
            "Hello world and programming",
            "Csharp is a powerful language",
            "Visual Studio environment"});
            this.listBoxStrings.Location = new System.Drawing.Point(158, 3);
            this.listBoxStrings.Name = "listBoxStrings";
            this.listBoxStrings.Size = new System.Drawing.Size(120, 84);
            this.listBoxStrings.TabIndex = 0;
            // 
            // txtI
            // 
            this.txtI.Location = new System.Drawing.Point(178, 93);
            this.txtI.Name = "txtI";
            this.txtI.Size = new System.Drawing.Size(100, 22);
            this.txtI.TabIndex = 1;
            // 
            // txtJ
            // 
            this.txtJ.Location = new System.Drawing.Point(178, 118);
            this.txtJ.Name = "txtJ";
            this.txtJ.Size = new System.Drawing.Size(100, 22);
            this.txtJ.TabIndex = 2;
            // 
            // lblResult
            // 
            this.lblResult.AutoSize = true;
            this.lblResult.Location = new System.Drawing.Point(106, 93);
            this.lblResult.Name = "lblResult";
            this.lblResult.Size = new System.Drawing.Size(66, 16);
            this.lblResult.TabIndex = 3;
            this.lblResult.Text = "Введіть i:";
            // 
            // btnStart
            // 
            this.btnStart.Location = new System.Drawing.Point(190, 155);
            this.btnStart.Name = "btnStart";
            this.btnStart.Size = new System.Drawing.Size(75, 23);
            this.btnStart.TabIndex = 4;
            this.btnStart.Text = "пуск";
            this.btnStart.UseVisualStyleBackColor = true;
            this.btnStart.Click += new System.EventHandler(this.btnStart_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(106, 118);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(66, 16);
            this.label1.TabIndex = 5;
            this.label1.Text = "Введіть j:";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.btnStart);
            this.Controls.Add(this.lblResult);
            this.Controls.Add(this.txtJ);
            this.Controls.Add(this.txtI);
            this.Controls.Add(this.listBoxStrings);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ListBox listBoxStrings;
        private System.Windows.Forms.TextBox txtI;
        private System.Windows.Forms.TextBox txtJ;
        private System.Windows.Forms.Label lblResult;
        private System.Windows.Forms.Button btnStart;
        private System.Windows.Forms.Label label1;
    }
}

