namespace CashExpert.RemoteViewer.Controls
{
    partial class UcTwoDate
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.labelControl1 = new DevExpress.XtraEditors.LabelControl();
            this.dt1 = new DevExpress.XtraEditors.DateEdit();
            this.dt2 = new DevExpress.XtraEditors.DateEdit();
            this.labelControl2 = new DevExpress.XtraEditors.LabelControl();
            this.btnSearch = new DevExpress.XtraEditors.SimpleButton();
            this.btnClear = new DevExpress.XtraEditors.SimpleButton();
            ((System.ComponentModel.ISupportInitialize)(this.dt1.Properties.CalendarTimeProperties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dt1.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dt2.Properties.CalendarTimeProperties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dt2.Properties)).BeginInit();
            this.SuspendLayout();
            // 
            // labelControl1
            // 
            this.labelControl1.Location = new System.Drawing.Point(3, 8);
            this.labelControl1.Name = "labelControl1";
            this.labelControl1.Size = new System.Drawing.Size(34, 13);
            this.labelControl1.TabIndex = 0;

            //this.labelControl1.Text = "Tarix1:";
            this.labelControl1.Text = "თარიღი1:";
            // 
            // dt1
            // 
            this.dt1.EditValue = null;
            this.dt1.Location = new System.Drawing.Point(43, 3);
            this.dt1.Name = "dt1";
            this.dt1.Properties.AllowFocused = false;
            this.dt1.Properties.AutoHeight = false;
            this.dt1.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.dt1.Properties.CalendarTimeEditing = DevExpress.Utils.DefaultBoolean.True;
            this.dt1.Properties.CalendarTimeProperties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.dt1.Properties.DisplayFormat.FormatString = "dd.MM.yyyy HH:mm";
            this.dt1.Properties.DisplayFormat.FormatType = DevExpress.Utils.FormatType.DateTime;
            this.dt1.Properties.EditFormat.FormatString = "dd.MM.yyyy HH:mm";
            this.dt1.Properties.EditFormat.FormatType = DevExpress.Utils.FormatType.DateTime;
            this.dt1.Properties.Mask.EditMask = "dd.MM.yyyy HH:mm";
            this.dt1.Size = new System.Drawing.Size(166, 23);
            this.dt1.TabIndex = 1;
            // 
            // dt2
            // 
            this.dt2.EditValue = null;
            this.dt2.Location = new System.Drawing.Point(263, 3);
            this.dt2.Name = "dt2";
            this.dt2.Properties.AllowFocused = false;
            this.dt2.Properties.AutoHeight = false;
            this.dt2.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.dt2.Properties.CalendarTimeEditing = DevExpress.Utils.DefaultBoolean.True;
            this.dt2.Properties.CalendarTimeProperties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.dt2.Properties.DisplayFormat.FormatString = "dd.MM.yyyy HH:mm";
            this.dt2.Properties.DisplayFormat.FormatType = DevExpress.Utils.FormatType.DateTime;
            this.dt2.Properties.EditFormat.FormatString = "dd.MM.yyyy HH:mm";
            this.dt2.Properties.EditFormat.FormatType = DevExpress.Utils.FormatType.DateTime;
            this.dt2.Properties.Mask.EditMask = "dd.MM.yyyy HH:mm";
            this.dt2.Size = new System.Drawing.Size(166, 23);
            this.dt2.TabIndex = 3;
            // 
            // labelControl2
            // 
            this.labelControl2.Location = new System.Drawing.Point(223, 8);
            this.labelControl2.Name = "labelControl2";
            this.labelControl2.Size = new System.Drawing.Size(34, 13);
            this.labelControl2.TabIndex = 2;

            //this.labelControl2.Text = "Tarix2:";
            this.labelControl2.Text = "თარიღი2:";

            // 
            // btnSearch
            // 
            this.btnSearch.Location = new System.Drawing.Point(435, 3);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.ShowFocusRectangle = DevExpress.Utils.DefaultBoolean.False;
            this.btnSearch.Size = new System.Drawing.Size(52, 23);
            this.btnSearch.TabIndex = 4;

            //this.btnSearch.Text = "Axtar";
            this.btnSearch.Text = "ძებნა";

            this.btnSearch.Click += new System.EventHandler(this.ButtonsClick);
            // 
            // btnClear
            // 
            this.btnClear.Location = new System.Drawing.Point(493, 3);
            this.btnClear.Name = "btnClear";
            this.btnClear.ShowFocusRectangle = DevExpress.Utils.DefaultBoolean.False;
            this.btnClear.Size = new System.Drawing.Size(52, 23);
            this.btnClear.TabIndex = 5;

            //this.btnClear.Text = "Təmizlə";
            this.btnClear.Text = "გასუფთავება";

            this.btnClear.Click += new System.EventHandler(this.ButtonsClick);
            // 
            // UcTwoDate
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.btnClear);
            this.Controls.Add(this.btnSearch);
            this.Controls.Add(this.dt2);
            this.Controls.Add(this.labelControl2);
            this.Controls.Add(this.dt1);
            this.Controls.Add(this.labelControl1);
            this.Name = "UcTwoDate";
            this.Size = new System.Drawing.Size(553, 29);
            ((System.ComponentModel.ISupportInitialize)(this.dt1.Properties.CalendarTimeProperties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dt1.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dt2.Properties.CalendarTimeProperties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dt2.Properties)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private DevExpress.XtraEditors.LabelControl labelControl1;
        private DevExpress.XtraEditors.DateEdit dt1;
        private DevExpress.XtraEditors.DateEdit dt2;
        private DevExpress.XtraEditors.LabelControl labelControl2;
        private DevExpress.XtraEditors.SimpleButton btnSearch;
        private DevExpress.XtraEditors.SimpleButton btnClear;
    }
}
