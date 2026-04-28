namespace TEST
{
    partial class TEST
    {
        /// <summary>
        /// 設計工具所需的變數。
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// 清除任何使用中的資源。
        /// </summary>
        /// <param name="disposing">如果應該處置受控資源則為 true，否則為 false。</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form 設計工具產生的程式碼

        /// <summary>
        /// 此為設計工具支援所需的方法 - 請勿使用程式碼編輯器修改
        /// 這個方法的內容。
        /// </summary>
        private void InitializeComponent()
        {
            this.攝氏 = new System.Windows.Forms.Label();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.Turn = new System.Windows.Forms.Button();
            this.華氏 = new System.Windows.Forms.Label();
            this.Answer = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // 攝氏
            // 
            this.攝氏.AutoSize = true;
            this.攝氏.Font = new System.Drawing.Font("微軟正黑體", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.攝氏.Location = new System.Drawing.Point(109, 115);
            this.攝氏.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.攝氏.Name = "攝氏";
            this.攝氏.Size = new System.Drawing.Size(132, 35);
            this.攝氏.TabIndex = 0;
            this.攝氏.Text = "攝氏(C)：";
            // 
            // textBox1
            // 
            this.textBox1.Location = new System.Drawing.Point(248, 120);
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(132, 25);
            this.textBox1.TabIndex = 1;
            // 
            // Turn
            // 
            this.Turn.Location = new System.Drawing.Point(248, 200);
            this.Turn.Name = "Turn";
            this.Turn.Size = new System.Drawing.Size(132, 35);
            this.Turn.TabIndex = 2;
            this.Turn.Text = "轉換";
            this.Turn.UseVisualStyleBackColor = true;
            this.Turn.Click += new System.EventHandler(this.Turn_Click);
            // 
            // 華氏
            // 
            this.華氏.AutoSize = true;
            this.華氏.Font = new System.Drawing.Font("微軟正黑體", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.華氏.Location = new System.Drawing.Point(109, 280);
            this.華氏.Name = "華氏";
            this.華氏.Size = new System.Drawing.Size(129, 35);
            this.華氏.TabIndex = 3;
            this.華氏.Text = "華氏(F)：";
            // 
            // Answer
            // 
            this.Answer.AutoSize = true;
            this.Answer.Font = new System.Drawing.Font("微軟正黑體", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.Answer.Location = new System.Drawing.Point(242, 280);
            this.Answer.Name = "Answer";
            this.Answer.Size = new System.Drawing.Size(0, 35);
            this.Answer.TabIndex = 4;
            // 
            // TEST
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(984, 561);
            this.Controls.Add(this.Answer);
            this.Controls.Add(this.華氏);
            this.Controls.Add(this.Turn);
            this.Controls.Add(this.textBox1);
            this.Controls.Add(this.攝氏);
            this.Font = new System.Drawing.Font("微軟正黑體", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.Name = "TEST";
            this.Text = "期中考";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label 攝氏;
        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.Button Turn;
        private System.Windows.Forms.Label 華氏;
        private System.Windows.Forms.Label Answer;
    }
}

