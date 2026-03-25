namespace CashExpert.WindowsUI.Controls.AdminTabs
{
    partial class UcSettingsUI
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(UcSettingsUI));
            this.repositoryItemLookUpEdit1 = new DevExpress.XtraEditors.Repository.RepositoryItemLookUpEdit();
            this.gridControl1 = new DevExpress.XtraGrid.GridControl();
            this.gridView1 = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.colMenuCaption = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colShortcut = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gridColumn3 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.btnSave = new DevExpress.XtraEditors.SimpleButton();
            this.checkEdit1 = new DevExpress.XtraEditors.CheckEdit();
            this.btnReset = new DevExpress.XtraEditors.SimpleButton();
            this.labelControl1 = new DevExpress.XtraEditors.LabelControl();
            this.comboUiMode = new DevExpress.XtraEditors.ComboBoxEdit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemLookUpEdit1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridControl1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridView1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.checkEdit1.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.comboUiMode.Properties)).BeginInit();
            this.SuspendLayout();
            // 
            // repositoryItemLookUpEdit1
            // 
            this.repositoryItemLookUpEdit1.AllowFocused = false;
            this.repositoryItemLookUpEdit1.AutoHeight = false;
            this.repositoryItemLookUpEdit1.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.repositoryItemLookUpEdit1.Columns.AddRange(new DevExpress.XtraEditors.Controls.LookUpColumnInfo[] {
            new DevExpress.XtraEditors.Controls.LookUpColumnInfo("Text", "Qısayol düymələri")});
            this.repositoryItemLookUpEdit1.DisplayMember = "Text";
            this.repositoryItemLookUpEdit1.Name = "repositoryItemLookUpEdit1";
            this.repositoryItemLookUpEdit1.NullText = "-Təyin olunmayıb-";
            this.repositoryItemLookUpEdit1.ValueMember = "Key";
            // 
            // gridControl1
            // 
            this.gridControl1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.gridControl1.Location = new System.Drawing.Point(0, 87);
            this.gridControl1.MainView = this.gridView1;
            this.gridControl1.Name = "gridControl1";
            this.gridControl1.Size = new System.Drawing.Size(732, 409);
            this.gridControl1.TabIndex = 0;
            this.gridControl1.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] {
            this.gridView1});
            this.gridControl1.Click += new System.EventHandler(this.gridControl1_Click);
            // 
            // gridView1
            // 
            this.gridView1.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {
            this.colMenuCaption,
            this.colShortcut,
            this.gridColumn3});
            this.gridView1.GridControl = this.gridControl1;
            this.gridView1.Name = "gridView1";
            this.gridView1.OptionsCustomization.AllowFilter = false;
            this.gridView1.OptionsView.ShowGroupPanel = false;
            // 
            // colMenuCaption
            // 
            this.colMenuCaption.Caption = "მენიუ";
            this.colMenuCaption.FieldName = "MenuText";
            this.colMenuCaption.Name = "colMenuCaption";
            this.colMenuCaption.OptionsColumn.AllowEdit = false;
            this.colMenuCaption.OptionsFilter.AllowAutoFilter = false;
            this.colMenuCaption.OptionsFilter.AllowFilter = false;
            this.colMenuCaption.Visible = true;
            this.colMenuCaption.VisibleIndex = 0;
            this.colMenuCaption.Width = 262;
            // 
            // colShortcut
            // 
            this.colShortcut.Caption = "სწრაფი ღილაკები";
            this.colShortcut.ColumnEdit = this.repositoryItemLookUpEdit1;
            this.colShortcut.FieldName = "Shortcut.Key";
            this.colShortcut.Name = "colShortcut";
            this.colShortcut.OptionsFilter.AllowAutoFilter = false;
            this.colShortcut.OptionsFilter.AllowFilter = false;
            this.colShortcut.Visible = true;
            this.colShortcut.VisibleIndex = 1;
            this.colShortcut.Width = 226;
            // 
            // gridColumn3
            // 
            this.gridColumn3.Caption = "ჩანდეს";
            this.gridColumn3.FieldName = "Visible";
            this.gridColumn3.Name = "gridColumn3";
            this.gridColumn3.OptionsFilter.AllowAutoFilter = false;
            this.gridColumn3.OptionsFilter.AllowFilter = false;
            this.gridColumn3.Visible = true;
            this.gridColumn3.VisibleIndex = 2;
            this.gridColumn3.Width = 331;
            // 
            // btnSave
            // 
            this.btnSave.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnSave.Location = new System.Drawing.Point(3, 502);
            this.btnSave.Name = "btnSave";
            this.btnSave.ShowFocusRectangle = DevExpress.Utils.DefaultBoolean.False;
            this.btnSave.Size = new System.Drawing.Size(166, 23);
            this.btnSave.TabIndex = 2;
            this.btnSave.Text = "დაიმახსოვრე";
            this.btnSave.Click += new System.EventHandler(this.ButtonsClick);
            // 
            // checkEdit1
            // 
            this.checkEdit1.Location = new System.Drawing.Point(3, 50);
            this.checkEdit1.Name = "checkEdit1";
            this.checkEdit1.Properties.AllowFocused = false;
            this.checkEdit1.Properties.AutoHeight = false;
            this.checkEdit1.Properties.Caption = "ნება მიიეცი მენიუს სათაურების შეცვლაზე";
            this.checkEdit1.Size = new System.Drawing.Size(248, 31);
            this.checkEdit1.TabIndex = 3;
            this.checkEdit1.CheckedChanged += new System.EventHandler(this.ChangeStyle);
            // 
            // btnReset
            // 
            this.btnReset.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnReset.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("btnReset.ImageOptions.Image")));
            this.btnReset.Location = new System.Drawing.Point(3, 531);
            this.btnReset.Name = "btnReset";
            this.btnReset.ShowFocusRectangle = DevExpress.Utils.DefaultBoolean.False;
            this.btnReset.Size = new System.Drawing.Size(166, 23);
            this.btnReset.TabIndex = 4;
            this.btnReset.Text = "დააბრუნე დასაწყის ფორმაზე";
            this.btnReset.Click += new System.EventHandler(this.ButtonsClick);
            // 
            // labelControl1
            // 
            this.labelControl1.Location = new System.Drawing.Point(3, 13);
            this.labelControl1.Name = "labelControl1";
            this.labelControl1.Size = new System.Drawing.Size(77, 13);
            this.labelControl1.TabIndex = 5;
            this.labelControl1.Text = "ინტერფეისის რეჟიმი:";
            // 
            // comboUiMode
            // 
            this.comboUiMode.Location = new System.Drawing.Point(88, 10);
            this.comboUiMode.Name = "comboUiMode";
            this.comboUiMode.Properties.AutoHeight = false;
            this.comboUiMode.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.comboUiMode.Properties.DropDownRows = 3;
            this.comboUiMode.Properties.Items.AddRange(new object[] {
            "Standart",
            "Touch"});
            this.comboUiMode.Properties.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.DisableTextEditor;
            this.comboUiMode.Size = new System.Drawing.Size(107, 20);
            this.comboUiMode.TabIndex = 6;
            this.comboUiMode.SelectedIndexChanged += new System.EventHandler(this.UIModeChanged);
            // 
            // UcSettingsUI
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.comboUiMode);
            this.Controls.Add(this.labelControl1);
            this.Controls.Add(this.btnReset);
            this.Controls.Add(this.checkEdit1);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.gridControl1);
            this.Name = "UcSettingsUI";
            this.Size = new System.Drawing.Size(843, 717);
            this.Load += new System.EventHandler(this.Loaded);
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemLookUpEdit1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridControl1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridView1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.checkEdit1.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.comboUiMode.Properties)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private DevExpress.XtraGrid.GridControl gridControl1;
        private DevExpress.XtraGrid.Views.Grid.GridView gridView1;
        private DevExpress.XtraGrid.Columns.GridColumn colMenuCaption;
        private DevExpress.XtraGrid.Columns.GridColumn colShortcut;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn3;
        private DevExpress.XtraEditors.SimpleButton btnSave;
        private DevExpress.XtraEditors.CheckEdit checkEdit1;
        private DevExpress.XtraEditors.SimpleButton btnReset;
        private DevExpress.XtraEditors.LabelControl labelControl1;
        private DevExpress.XtraEditors.ComboBoxEdit comboUiMode;
        private DevExpress.XtraEditors.Repository.RepositoryItemLookUpEdit repositoryItemLookUpEdit1;

    }
}
