namespace RenameToFileName
{
    partial class Form1
    {
        /// <summary>
        /// 必要なデザイナー変数です。
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// 使用中のリソースをすべてクリーンアップします。
        /// </summary>
        /// <param name="disposing">マネージド リソースを破棄する場合は true を指定し、その他の場合は false を指定します。</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows フォーム デザイナーで生成されたコード

        /// <summary>
        /// デザイナー サポートに必要なメソッドです。このメソッドの内容を
        /// コード エディターで変更しないでください。
        /// </summary>
        private void InitializeComponent()
        {
            this.renameFileList = new System.Windows.Forms.ListView();
            this.label1 = new System.Windows.Forms.Label();
            this.txtSerch = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.txtReplace = new System.Windows.Forms.TextBox();
            this.previewBtn = new System.Windows.Forms.Button();
            this.RenameActionBtn = new System.Windows.Forms.Button();
            this.changeFontBox = new System.Windows.Forms.CheckBox();
            this.SuspendLayout();
            // 
            // renameFileList
            // 
            this.renameFileList.HideSelection = false;
            this.renameFileList.Location = new System.Drawing.Point(71, 41);
            this.renameFileList.Name = "renameFileList";
            this.renameFileList.Size = new System.Drawing.Size(733, 249);
            this.renameFileList.TabIndex = 0;
            this.renameFileList.UseCompatibleStateImageBehavior = false;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(54, 322);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(127, 18);
            this.label1.TabIndex = 1;
            this.label1.Text = "検索する文字列";
            // 
            // txtSerch
            // 
            this.txtSerch.Location = new System.Drawing.Point(194, 317);
            this.txtSerch.Name = "txtSerch";
            this.txtSerch.Size = new System.Drawing.Size(189, 25);
            this.txtSerch.TabIndex = 2;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(395, 322);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(127, 18);
            this.label2.TabIndex = 3;
            this.label2.Text = "置換する文字列";
            // 
            // txtReplace
            // 
            this.txtReplace.Location = new System.Drawing.Point(535, 317);
            this.txtReplace.Name = "txtReplace";
            this.txtReplace.Size = new System.Drawing.Size(180, 25);
            this.txtReplace.TabIndex = 4;
            // 
            // previewBtn
            // 
            this.previewBtn.Location = new System.Drawing.Point(737, 313);
            this.previewBtn.Name = "previewBtn";
            this.previewBtn.Size = new System.Drawing.Size(89, 37);
            this.previewBtn.TabIndex = 5;
            this.previewBtn.Text = "プレビュー";
            this.previewBtn.UseVisualStyleBackColor = true;
            this.previewBtn.Click += new System.EventHandler(this.previewBtn_Click);
            // 
            // RenameActionBtn
            // 
            this.RenameActionBtn.Location = new System.Drawing.Point(737, 381);
            this.RenameActionBtn.Name = "RenameActionBtn";
            this.RenameActionBtn.Size = new System.Drawing.Size(90, 37);
            this.RenameActionBtn.TabIndex = 6;
            this.RenameActionBtn.Text = "実行";
            this.RenameActionBtn.UseVisualStyleBackColor = true;
            this.RenameActionBtn.Click += new System.EventHandler(this.RenameActionBtn_Click_1);
            // 
            // changeFontBox
            // 
            this.changeFontBox.AutoSize = true;
            this.changeFontBox.Location = new System.Drawing.Point(587, 389);
            this.changeFontBox.Name = "changeFontBox";
            this.changeFontBox.Size = new System.Drawing.Size(104, 22);
            this.changeFontBox.TabIndex = 7;
            this.changeFontBox.Text = "連番：ON";
            this.changeFontBox.UseVisualStyleBackColor = true;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(10F, 18F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(854, 450);
            this.Controls.Add(this.changeFontBox);
            this.Controls.Add(this.RenameActionBtn);
            this.Controls.Add(this.previewBtn);
            this.Controls.Add(this.txtReplace);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.txtSerch);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.renameFileList);
            this.Name = "Form1";
            this.Text = "RenameTool";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ListView renameFileList;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtSerch;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtReplace;
        private System.Windows.Forms.Button previewBtn;
        private System.Windows.Forms.Button RenameActionBtn;
        private System.Windows.Forms.CheckBox changeFontBox;
    }
}

