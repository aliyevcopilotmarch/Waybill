namespace CashExpert.RemoteViewer.Forms
{
    partial class FormCancelExportation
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
            DevExpress.XtraEditors.LabelControl labelControl2;
            DevExpress.XtraEditors.LabelControl labelControl3;
            DevExpress.XtraEditors.LabelControl labelControl4;
            this.dt2 = new DevExpress.XtraEditors.DateEdit();
            this.dt1 = new DevExpress.XtraEditors.DateEdit();
            this.lblCashMachineId = new DevExpress.XtraEditors.LabelControl();
            this.simpleButton1 = new DevExpress.XtraEditors.SimpleButton();
            labelControl2 = new DevExpress.XtraEditors.LabelControl();
            labelControl3 = new DevExpress.XtraEditors.LabelControl();
            labelControl4 = new DevExpress.XtraEditors.LabelControl();
            ((System.ComponentModel.ISupportInitialize)(this.dt2.Properties.CalendarTimeProperties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dt2.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dt1.Properties.CalendarTimeProperties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dt1.Properties)).BeginInit();
            this.SuspendLayout();
            // 
            // dt2
            // 
            this.dt2.EditValue = null;
            this.dt2.Location = new System.Drawing.Point(50, 57);
            this.dt2.Name = "dt2";
            this.dt2.Properties.AllowFocused = false;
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
            this.dt2.Size = new System.Drawing.Size(214, 20);
            this.dt2.TabIndex = 7;
            // 
            // labelControl2
            // 
            labelControl2.Location = new System.Drawing.Point(10, 60);
            labelControl2.Name = "labelControl2";
            labelControl2.Size = new System.Drawing.Size(34, 13);
            labelControl2.TabIndex = 6;

            //labelControl2.Text = "Tarix2:";
            labelControl2.Text = "თარიღი2:";

            // 
            // dt1
            // 
            this.dt1.EditValue = null;
            this.dt1.Location = new System.Drawing.Point(50, 31);
            this.dt1.Name = "dt1";
            this.dt1.Properties.AllowFocused = false;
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
            this.dt1.Size = new System.Drawing.Size(214, 20);
            this.dt1.TabIndex = 5;
            // 
            // labelControl3
            // 
            labelControl3.Location = new System.Drawing.Point(10, 34);
            labelControl3.Name = "labelControl3";
            labelControl3.Size = new System.Drawing.Size(34, 13);
            labelControl3.TabIndex = 4;

            //labelControl3.Text = "Tarix1:";
            labelControl3.Text = "თარიღი1:";

            // 
            // labelControl4
            // 
            labelControl4.Location = new System.Drawing.Point(12, 12);
            labelControl4.Name = "labelControl4";
            labelControl4.Size = new System.Drawing.Size(32, 13);
            labelControl4.TabIndex = 9;
            labelControl4.Text = "Kassa:";
            // 
            // lblCashMachineId
            // 
            this.lblCashMachineId.Location = new System.Drawing.Point(50, 12);
            this.lblCashMachineId.Name = "lblCashMachineId";
            this.lblCashMachineId.Size = new System.Drawing.Size(12, 13);
            this.lblCashMachineId.TabIndex = 10;
            this.lblCashMachineId.Text = "---";
            // 
            // simpleButton1
            // 
            this.simpleButton1.Location = new System.Drawing.Point(50, 84);
            this.simpleButton1.Name = "simpleButton1";
            this.simpleButton1.ShowFocusRectangle = DevExpress.Utils.DefaultBoolean.False;
            this.simpleButton1.Size = new System.Drawing.Size(214, 23);
            this.simpleButton1.TabIndex = 11;
            this.simpleButton1.Text = "Davam et";
            this.simpleButton1.Click += new System.EventHandler(this.SaveClose);
            // 
            // FormCancelExportation
            // 
            this.AcceptButton = this.simpleButton1;
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(276, 122);
            this.Controls.Add(this.simpleButton1);
            this.Controls.Add(this.lblCashMachineId);
            this.Controls.Add(labelControl4);
            this.Controls.Add(this.dt2);
            this.Controls.Add(labelControl2);
            this.Controls.Add(this.dt1);
            this.Controls.Add(labelControl3);
            this.Name = "FormCancelExportation";
            this.Text = "Eksportun ləğvi";
            ((System.ComponentModel.ISupportInitialize)(this.dt2.Properties.CalendarTimeProperties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dt2.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dt1.Properties.CalendarTimeProperties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dt1.Properties)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private DevExpress.XtraEditors.DateEdit dt2;
        private DevExpress.XtraEditors.DateEdit dt1;
        private DevExpress.XtraEditors.LabelControl lblCashMachineId;
        private DevExpress.XtraEditors.SimpleButton simpleButton1;
    }
}