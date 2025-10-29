namespace ToDoManager_Form
{
    partial class Form1
    {
        /// <summary>
        /// 必要なデザイナー変数です。
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        // Added controls with F prefix in PascalCase
        private System.Windows.Forms.ListBox FListBoxTasks;
        private System.Windows.Forms.Label FLabelTitle;
        private System.Windows.Forms.Label FLabelContent;
        private System.Windows.Forms.Label FLabelDeadline;
        private System.Windows.Forms.TextBox FTextBoxTitle;
        private System.Windows.Forms.TextBox FTextBoxContent;
        private System.Windows.Forms.DateTimePicker FDateTimePickerDeadline;
        private System.Windows.Forms.CheckBox FCheckBoxCompleted;
        private System.Windows.Forms.Button FButtonAdd;
        private System.Windows.Forms.Button FButtonDelete;
        private System.Windows.Forms.Button FButtonSearch;
        private System.Windows.Forms.Button FButtonSortByDate;
        private System.Windows.Forms.Button FButtonXmlSave;
        private System.Windows.Forms.Button FButtonEdit; // 編集
        private System.Windows.Forms.Button FButtonSave; // 保存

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
            this.components = new System.ComponentModel.Container();
            this.FListBoxTasks = new System.Windows.Forms.ListBox();
            this.FLabelTitle = new System.Windows.Forms.Label();
            this.FLabelContent = new System.Windows.Forms.Label();
            this.FLabelDeadline = new System.Windows.Forms.Label();
            this.FTextBoxTitle = new System.Windows.Forms.TextBox();
            this.FTextBoxContent = new System.Windows.Forms.TextBox();
            this.FDateTimePickerDeadline = new System.Windows.Forms.DateTimePicker();
            this.FCheckBoxCompleted = new System.Windows.Forms.CheckBox();
            this.FButtonAdd = new System.Windows.Forms.Button();
            this.FButtonDelete = new System.Windows.Forms.Button();
            this.FButtonSearch = new System.Windows.Forms.Button();
            this.FButtonSortByDate = new System.Windows.Forms.Button();
            this.FButtonXmlSave = new System.Windows.Forms.Button();
            this.FButtonEdit = new System.Windows.Forms.Button();
            this.FButtonSave = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(10F, 18F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(900, 540);
            this.Name = "Form1";
            this.Text = "ToDo管理アプリ";
            // 
            // FListBoxTasks
            // 
            this.FListBoxTasks.Font = new System.Drawing.Font("MS UI Gothic", 16F);
            this.FListBoxTasks.FormattingEnabled = true;
            this.FListBoxTasks.ItemHeight = 21;
            this.FListBoxTasks.Location = new System.Drawing.Point(24, 60);
            this.FListBoxTasks.Name = "FListBoxTasks";
            this.FListBoxTasks.Size = new System.Drawing.Size(360, 420);
            this.FListBoxTasks.TabIndex = 0;
            this.FListBoxTasks.Items.AddRange(new object[] {
            "買い物",
            "会議資料作成",
            "家族と映画",
            "読書",
            "散歩"});
            // 
            // FLabelTitle
            // 
            this.FLabelTitle.AutoSize = true;
            this.FLabelTitle.Font = new System.Drawing.Font("MS UI Gothic", 14F);
            this.FLabelTitle.Location = new System.Drawing.Point(420, 80);
            this.FLabelTitle.Name = "FLabelTitle";
            this.FLabelTitle.Size = new System.Drawing.Size(56, 19);
            this.FLabelTitle.TabIndex = 1;
            this.FLabelTitle.Text = "タイトル";
            // 
            // FTextBoxTitle
            // 
            this.FTextBoxTitle.Font = new System.Drawing.Font("MS UI Gothic", 12F);
            this.FTextBoxTitle.Location = new System.Drawing.Point(520, 76);
            this.FTextBoxTitle.Name = "FTextBoxTitle";
            this.FTextBoxTitle.Size = new System.Drawing.Size(320, 27);
            this.FTextBoxTitle.TabIndex = 2;
            // 
            // FLabelContent
            // 
            this.FLabelContent.AutoSize = true;
            this.FLabelContent.Font = new System.Drawing.Font("MS UI Gothic", 14F);
            this.FLabelContent.Location = new System.Drawing.Point(420, 130);
            this.FLabelContent.Name = "FLabelContent";
            this.FLabelContent.Size = new System.Drawing.Size(48, 19);
            this.FLabelContent.TabIndex = 3;
            this.FLabelContent.Text = "内容";
            // 
            // FTextBoxContent
            // 
            this.FTextBoxContent.Font = new System.Drawing.Font("MS UI Gothic", 12F);
            this.FTextBoxContent.Location = new System.Drawing.Point(520, 126);
            this.FTextBoxContent.Name = "FTextBoxContent";
            this.FTextBoxContent.Size = new System.Drawing.Size(320, 27);
            this.FTextBoxContent.TabIndex = 4;
            // 
            // FLabelDeadline
            // 
            this.FLabelDeadline.AutoSize = true;
            this.FLabelDeadline.Font = new System.Drawing.Font("MS UI Gothic", 14F);
            this.FLabelDeadline.Location = new System.Drawing.Point(420, 180);
            this.FLabelDeadline.Name = "FLabelDeadline";
            this.FLabelDeadline.Size = new System.Drawing.Size(48, 19);
            this.FLabelDeadline.TabIndex = 5;
            this.FLabelDeadline.Text = "期限";
            // 
            // FDateTimePickerDeadline
            // 
            this.FDateTimePickerDeadline.Font = new System.Drawing.Font("MS UI Gothic", 12F);
            this.FDateTimePickerDeadline.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.FDateTimePickerDeadline.Location = new System.Drawing.Point(520, 176);
            this.FDateTimePickerDeadline.Name = "FDateTimePickerDeadline";
            this.FDateTimePickerDeadline.Size = new System.Drawing.Size(200, 27);
            this.FDateTimePickerDeadline.TabIndex = 6;
            // 
            // FCheckBoxCompleted
            // 
            this.FCheckBoxCompleted.AutoSize = true;
            this.FCheckBoxCompleted.Font = new System.Drawing.Font("MS UI Gothic", 14F);
            this.FCheckBoxCompleted.Location = new System.Drawing.Point(520, 220);
            this.FCheckBoxCompleted.Name = "FCheckBoxCompleted";
            this.FCheckBoxCompleted.Size = new System.Drawing.Size(60, 23);
            this.FCheckBoxCompleted.TabIndex = 7;
            this.FCheckBoxCompleted.Text = "完了";
            this.FCheckBoxCompleted.UseVisualStyleBackColor = true;
            // 
            // FButtonAdd
            // 
            this.FButtonAdd.Font = new System.Drawing.Font("MS UI Gothic", 12F);
            this.FButtonAdd.Location = new System.Drawing.Point(520, 260);
            this.FButtonAdd.Name = "FButtonAdd";
            this.FButtonAdd.Size = new System.Drawing.Size(100, 40);
            this.FButtonAdd.TabIndex = 8;
            this.FButtonAdd.Text = "追加";
            this.FButtonAdd.UseVisualStyleBackColor = true;
            // 
            // FButtonDelete
            // 
            this.FButtonDelete.Font = new System.Drawing.Font("MS UI Gothic", 12F);
            this.FButtonDelete.Location = new System.Drawing.Point(640, 260);
            this.FButtonDelete.Name = "FButtonDelete";
            this.FButtonDelete.Size = new System.Drawing.Size(100, 40);
            this.FButtonDelete.TabIndex = 9;
            this.FButtonDelete.Text = "削除";
            this.FButtonDelete.UseVisualStyleBackColor = true;
            // 
            // FButtonSearch
            // 
            this.FButtonSearch.Font = new System.Drawing.Font("MS UI Gothic", 12F);
            this.FButtonSearch.Location = new System.Drawing.Point(760, 260);
            this.FButtonSearch.Name = "FButtonSearch";
            this.FButtonSearch.Size = new System.Drawing.Size(80, 40);
            this.FButtonSearch.TabIndex = 10;
            this.FButtonSearch.Text = "検索";
            this.FButtonSearch.UseVisualStyleBackColor = true;
            // 
            // FButtonSortByDate
            // 
            this.FButtonSortByDate.Font = new System.Drawing.Font("MS UI Gothic", 12F);
            this.FButtonSortByDate.Location = new System.Drawing.Point(520, 320);
            this.FButtonSortByDate.Name = "FButtonSortByDate";
            this.FButtonSortByDate.Size = new System.Drawing.Size(200, 50);
            this.FButtonSortByDate.TabIndex = 11;
            this.FButtonSortByDate.Text = "日付順ソート";
            this.FButtonSortByDate.UseVisualStyleBackColor = true;
            // 
            // FButtonXmlSave
            // 
            this.FButtonXmlSave.Font = new System.Drawing.Font("MS UI Gothic", 12F);
            this.FButtonXmlSave.Location = new System.Drawing.Point(740, 320);
            this.FButtonXmlSave.Name = "FButtonXmlSave";
            this.FButtonXmlSave.Size = new System.Drawing.Size(100, 50);
            this.FButtonXmlSave.TabIndex = 12;
            this.FButtonXmlSave.Text = "XML保存";
            this.FButtonXmlSave.UseVisualStyleBackColor = true;
            // 
            // FButtonEdit
            // 
            this.FButtonEdit.Font = new System.Drawing.Font("MS UI Gothic", 12F);
            this.FButtonEdit.Location = new System.Drawing.Point(520, 420);
            this.FButtonEdit.Name = "FButtonEdit";
            this.FButtonEdit.Size = new System.Drawing.Size(100, 40);
            this.FButtonEdit.TabIndex = 13;
            this.FButtonEdit.Text = "編集";
            this.FButtonEdit.UseVisualStyleBackColor = true;
            // 
            // FButtonSave
            // 
            this.FButtonSave.Font = new System.Drawing.Font("MS UI Gothic", 12F);
            this.FButtonSave.Location = new System.Drawing.Point(640, 420);
            this.FButtonSave.Name = "FButtonSave";
            this.FButtonSave.Size = new System.Drawing.Size(100, 40);
            this.FButtonSave.TabIndex = 14;
            this.FButtonSave.Text = "保存";
            this.FButtonSave.UseVisualStyleBackColor = true;
            // 
            // Add controls to form
            // 
            this.Controls.Add(this.FListBoxTasks);
            this.Controls.Add(this.FLabelTitle);
            this.Controls.Add(this.FTextBoxTitle);
            this.Controls.Add(this.FLabelContent);
            this.Controls.Add(this.FTextBoxContent);
            this.Controls.Add(this.FLabelDeadline);
            this.Controls.Add(this.FDateTimePickerDeadline);
            this.Controls.Add(this.FCheckBoxCompleted);
            this.Controls.Add(this.FButtonAdd);
            this.Controls.Add(this.FButtonDelete);
            this.Controls.Add(this.FButtonSearch);
            this.Controls.Add(this.FButtonSortByDate);
            this.Controls.Add(this.FButtonXmlSave);
            this.Controls.Add(this.FButtonEdit);
            this.Controls.Add(this.FButtonSave);

            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion
    }
}

