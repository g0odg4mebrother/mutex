namespace mutex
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
            this.listBox1 = new System.Windows.Forms.ListBox();
            this.potoc1 = new System.Windows.Forms.Button();
            this.potoc2 = new System.Windows.Forms.Button();
            this.start = new System.Windows.Forms.Button();
            this.button1 = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // listBox1
            // 
            this.listBox1.FormattingEnabled = true;
            this.listBox1.Location = new System.Drawing.Point(21, 178);
            this.listBox1.Name = "listBox1";
            this.listBox1.Size = new System.Drawing.Size(767, 251);
            this.listBox1.TabIndex = 0;
            // 
            // potoc1
            // 
            this.potoc1.Location = new System.Drawing.Point(472, 142);
            this.potoc1.Name = "potoc1";
            this.potoc1.Size = new System.Drawing.Size(75, 23);
            this.potoc1.TabIndex = 1;
            this.potoc1.Text = "поток старт 2 задание ";
            this.potoc1.UseVisualStyleBackColor = true;
            this.potoc1.Click += new System.EventHandler(this.potoc1_Click);
            // 
            // potoc2
            // 
            this.potoc2.Location = new System.Drawing.Point(21, 142);
            this.potoc2.Name = "potoc2";
            this.potoc2.Size = new System.Drawing.Size(134, 23);
            this.potoc2.TabIndex = 2;
            this.potoc2.Text = "запуск приложения";
            this.potoc2.UseVisualStyleBackColor = true;
            this.potoc2.Click += new System.EventHandler(this.potoc2_Click);
            // 
            // start
            // 
            this.start.Location = new System.Drawing.Point(350, 142);
            this.start.Name = "start";
            this.start.Size = new System.Drawing.Size(75, 23);
            this.start.TabIndex = 3;
            this.start.Text = "старт";
            this.start.UseVisualStyleBackColor = true;
            this.start.Click += new System.EventHandler(this.start_Click);
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(210, 142);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(75, 23);
            this.button1.TabIndex = 4;
            this.button1.Text = "Смерть";
            this.button1.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.start);
            this.Controls.Add(this.potoc2);
            this.Controls.Add(this.potoc1);
            this.Controls.Add(this.listBox1);
            this.Name = "Form1";
            this.Text = "mutex";
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.ListBox listBox1;
        private System.Windows.Forms.Button potoc1;
        private System.Windows.Forms.Button potoc2;
        private System.Windows.Forms.Button start;
        private System.Windows.Forms.Button button1;
    }
}

