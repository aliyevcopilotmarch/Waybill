namespace CashExpert.WindowsUI.Forms
{
    partial class FormRecoverUnexpectedShutdown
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
            this.components = new System.ComponentModel.Container();
            DevExpress.XtraEditors.LabelControl labelControl1;
            DevExpress.XtraEditors.LabelControl labelControl2;
            DevExpress.XtraEditors.LabelControl labelControl5;
            DevExpress.XtraEditors.LabelControl labelControl7;
            DevExpress.XtraEditors.LabelControl labelControl3;
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormRecoverUnexpectedShutdown));
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.lblDate = new DevExpress.XtraEditors.LabelControl();
            this.lblInvName = new DevExpress.XtraEditors.LabelControl();
            this.lblAmount = new DevExpress.XtraEditors.LabelControl();
            this.btnCont = new DevExpress.XtraEditors.SimpleButton();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            labelControl1 = new DevExpress.XtraEditors.LabelControl();
            labelControl2 = new DevExpress.XtraEditors.LabelControl();
            labelControl5 = new DevExpress.XtraEditors.LabelControl();
            labelControl7 = new DevExpress.XtraEditors.LabelControl();
            labelControl3 = new DevExpress.XtraEditors.LabelControl();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // labelControl1
            // 
            labelControl1.Appearance.Font = new System.Drawing.Font("Tahoma", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            labelControl1.Appearance.Options.UseFont = true;
            labelControl1.Location = new System.Drawing.Point(134, 57);
            labelControl1.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            labelControl1.Name = "labelControl1";
            labelControl1.Size = new System.Drawing.Size(334, 33);
            labelControl1.TabIndex = 1;
            labelControl1.Text = "საბუთი არ დადასტურდა ";
            // 
            // labelControl2
            // 
            labelControl2.Appearance.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            labelControl2.Appearance.Options.UseFont = true;
            labelControl2.Location = new System.Drawing.Point(14, 193);
            labelControl2.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            labelControl2.Name = "labelControl2";
            labelControl2.Size = new System.Drawing.Size(49, 14);
            labelControl2.TabIndex = 3;
            labelControl2.Text = "თარიღი:";
            // 
            // labelControl5
            // 
            labelControl5.Appearance.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            labelControl5.Appearance.Options.UseFont = true;
            labelControl5.Location = new System.Drawing.Point(14, 218);
            labelControl5.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            labelControl5.Name = "labelControl5";
            labelControl5.Size = new System.Drawing.Size(47, 14);
            labelControl5.TabIndex = 5;
            labelControl5.Text = "საბუთი:";
            // 
            // labelControl7
            // 
            labelControl7.Appearance.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            labelControl7.Appearance.Options.UseFont = true;
            labelControl7.Location = new System.Drawing.Point(14, 242);
            labelControl7.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            labelControl7.Name = "labelControl7";
            labelControl7.Size = new System.Drawing.Size(37, 14);
            labelControl7.TabIndex = 7;
            labelControl7.Text = "თანხა:";
            // 
            // labelControl3
            // 
            labelControl3.Appearance.Font = new System.Drawing.Font("Tahoma", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            labelControl3.Appearance.Options.UseFont = true;
            labelControl3.Appearance.Options.UseTextOptions = true;
            labelControl3.Appearance.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap;
            labelControl3.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
            labelControl3.Location = new System.Drawing.Point(14, 139);
            labelControl3.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            labelControl3.Name = "labelControl3";
            labelControl3.Size = new System.Drawing.Size(736, 44);
            labelControl3.TabIndex = 10;
            labelControl3.Text = "ქვემო წარმოდგენილი საბუთი წარუმატებელია.ამის მიზეზი ტექნიკური ან პროგრამული ხარვი" +
    "ზი.საბუთი იქნება კორრექტირებული";
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(14, 15);
            this.pictureBox1.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(113, 117);
            this.pictureBox1.TabIndex = 0;
            this.pictureBox1.TabStop = false;
            // 
            // lblDate
            // 
            this.lblDate.Appearance.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDate.Appearance.Options.UseFont = true;
            this.lblDate.Location = new System.Drawing.Point(89, 193);
            this.lblDate.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.lblDate.Name = "lblDate";
            this.lblDate.Size = new System.Drawing.Size(15, 14);
            this.lblDate.TabIndex = 4;
            this.lblDate.Text = "---";
            // 
            // lblInvName
            // 
            this.lblInvName.Appearance.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblInvName.Appearance.Options.UseFont = true;
            this.lblInvName.Location = new System.Drawing.Point(89, 218);
            this.lblInvName.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.lblInvName.Name = "lblInvName";
            this.lblInvName.Size = new System.Drawing.Size(15, 14);
            this.lblInvName.TabIndex = 6;
            this.lblInvName.Text = "---";
            // 
            // lblAmount
            // 
            this.lblAmount.Appearance.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAmount.Appearance.Options.UseFont = true;
            this.lblAmount.Location = new System.Drawing.Point(89, 242);
            this.lblAmount.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.lblAmount.Name = "lblAmount";
            this.lblAmount.Size = new System.Drawing.Size(15, 14);
            this.lblAmount.TabIndex = 8;
            this.lblAmount.Text = "---";
            // 
            // btnCont
            // 
            this.btnCont.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
            this.btnCont.Location = new System.Drawing.Point(310, 257);
            this.btnCont.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btnCont.Name = "btnCont";
            this.btnCont.ShowFocusRectangle = DevExpress.Utils.DefaultBoolean.False;
            this.btnCont.Size = new System.Drawing.Size(149, 50);
            this.btnCont.TabIndex = 9;
            this.btnCont.Text = "პროცესის გაგრძელება";
            this.btnCont.Click += new System.EventHandler(this.btnCont_Click);
            // 
            // timer1
            // 
            this.timer1.Enabled = true;
            this.timer1.Interval = 1000;
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
            // 
            // FormRecoverUnexpectedShutdown
            // 
            this.AcceptButton = this.btnCont;
            this.Appearance.Options.UseFont = true;
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(749, 322);
            this.Controls.Add(labelControl3);
            this.Controls.Add(this.btnCont);
            this.Controls.Add(this.lblAmount);
            this.Controls.Add(labelControl7);
            this.Controls.Add(this.lblInvName);
            this.Controls.Add(labelControl5);
            this.Controls.Add(this.lblDate);
            this.Controls.Add(labelControl2);
            this.Controls.Add(labelControl1);
            this.Controls.Add(this.pictureBox1);
            this.Margin = new System.Windows.Forms.Padding(5, 5, 5, 5);
            this.Name = "FormRecoverUnexpectedShutdown";
            this.Text = "საბუთის აღდგენა";
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox pictureBox1;
        private DevExpress.XtraEditors.LabelControl lblDate;
        private DevExpress.XtraEditors.LabelControl lblInvName;
        private DevExpress.XtraEditors.LabelControl lblAmount;
        private DevExpress.XtraEditors.SimpleButton btnCont;
        private System.Windows.Forms.Timer timer1;
    }
}