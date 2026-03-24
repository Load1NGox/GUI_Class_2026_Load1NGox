namespace GUI_Class_2026_Load1NGox
{
    partial class frm_BigForm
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
            this.btn_FuckMe = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // btn_FuckMe
            // 
            this.btn_FuckMe.Location = new System.Drawing.Point(534, 319);
            this.btn_FuckMe.Margin = new System.Windows.Forms.Padding(5, 4, 5, 4);
            this.btn_FuckMe.Name = "btn_FuckMe";
            this.btn_FuckMe.Size = new System.Drawing.Size(101, 35);
            this.btn_FuckMe.TabIndex = 0;
            this.btn_FuckMe.Text = "FUCK ME";
            this.btn_FuckMe.UseVisualStyleBackColor = true;
            this.btn_FuckMe.Click += new System.EventHandler(this.btn_FuckMe_Click);
            // 
            // frm_BigForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1178, 653);
            this.Controls.Add(this.btn_FuckMe);
            this.Font = new System.Drawing.Font("微軟正黑體", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.Margin = new System.Windows.Forms.Padding(5, 4, 5, 4);
            this.Name = "frm_BigForm";
            this.Text = "超大視窗";
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button btn_FuckMe;
    }
}

