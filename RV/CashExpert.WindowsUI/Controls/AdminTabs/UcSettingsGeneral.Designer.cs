namespace CashExpert.WindowsUI.Controls.AdminTabs
{
    partial class UcSettingsGeneral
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
            this.components = new System.ComponentModel.Container();
            DevExpress.XtraEditors.LabelControl labelControl5;
            DevExpress.XtraEditors.LabelControl labelControl4;
            DevExpress.XtraEditors.LabelControl labelControl3;
            DevExpress.XtraEditors.LabelControl labelControl2;
            DevExpress.XtraEditors.LabelControl labelControl1;
            DevExpress.XtraEditors.LabelControl labelControl6;
            DevExpress.XtraEditors.LabelControl labelControl7;
            DevExpress.XtraEditors.LabelControl labelControl8;
            DevExpress.XtraEditors.LabelControl labelControl9;
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(UcSettingsGeneral));
            DevExpress.XtraEditors.TextEdit txtDProgLocation;
            this.txtAdminPassword = new DevExpress.XtraEditors.TextEdit();
            this.openFileDialog1 = new System.Windows.Forms.OpenFileDialog();
            this.openFolderBrowserDialog = new System.Windows.Forms.FolderBrowserDialog();
            this.chkAskQuantityFastSelection = new DevExpress.XtraEditors.ToggleSwitch();
            this.simpleButton2 = new DevExpress.XtraEditors.SimpleButton();
            this.cmbCashMachineNumber = new DevExpress.XtraEditors.ComboBoxEdit();
            this.btnOpenFile = new DevExpress.XtraEditors.SimpleButton();
            this.txtGoodNotFound = new DevExpress.XtraEditors.TextEdit();
            this.rdAuthenticationType = new DevExpress.XtraEditors.RadioGroup();
            this.btnPDrogLocation = new DevExpress.XtraEditors.SimpleButton();
            this.askOnlyFiscal = new DevExpress.XtraEditors.ToggleSwitch();
            this.cboTaxType = new DevExpress.XtraEditors.ComboBoxEdit();
            this.comboDp25Port = new System.Windows.Forms.ComboBox();
            this.labelControl11 = new DevExpress.XtraEditors.LabelControl();
            this.txtServerAddress = new System.Windows.Forms.TextBox();
            this.contextMenuStrip1 = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.txtOperationNumber = new System.Windows.Forms.TextBox();
            this.txtOperationPassword = new System.Windows.Forms.MaskedTextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            labelControl5 = new DevExpress.XtraEditors.LabelControl();
            labelControl4 = new DevExpress.XtraEditors.LabelControl();
            labelControl3 = new DevExpress.XtraEditors.LabelControl();
            labelControl2 = new DevExpress.XtraEditors.LabelControl();
            labelControl1 = new DevExpress.XtraEditors.LabelControl();
            labelControl6 = new DevExpress.XtraEditors.LabelControl();
            labelControl7 = new DevExpress.XtraEditors.LabelControl();
            labelControl8 = new DevExpress.XtraEditors.LabelControl();
            labelControl9 = new DevExpress.XtraEditors.LabelControl();
            txtDProgLocation = new DevExpress.XtraEditors.TextEdit();
            ((System.ComponentModel.ISupportInitialize)(this.txtAdminPassword.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.chkAskQuantityFastSelection.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.cmbCashMachineNumber.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtGoodNotFound.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.rdAuthenticationType.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.askOnlyFiscal.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.cboTaxType.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(txtDProgLocation.Properties)).BeginInit();
            this.SuspendLayout();
            // 
            // labelControl5
            // 
            labelControl5.Location = new System.Drawing.Point(3, 108);
            labelControl5.Name = "labelControl5";
            labelControl5.Size = new System.Drawing.Size(100, 13);
            labelControl5.TabIndex = 12;
            labelControl5.Text = "ადმინის პაროლი:";
            // 
            // labelControl4
            // 
            labelControl4.Location = new System.Drawing.Point(0, 216);
            labelControl4.Name = "labelControl4";
            labelControl4.Size = new System.Drawing.Size(236, 13);
            labelControl4.TabIndex = 10;
            labelControl4.Text = "ითხოვეთ რაოდენობების სწრაფი შერჩევა:";
            labelControl4.Click += new System.EventHandler(this.labelControl4_Click);
            // 
            // labelControl3
            // 
            labelControl3.Location = new System.Drawing.Point(3, 79);
            labelControl3.Name = "labelControl3";
            labelControl3.Size = new System.Drawing.Size(98, 13);
            labelControl3.TabIndex = 8;
            labelControl3.Text = "სალაროს ნომერი:";
            // 
            // labelControl2
            // 
            labelControl2.Location = new System.Drawing.Point(3, 53);
            labelControl2.Name = "labelControl2";
            labelControl2.Size = new System.Drawing.Size(223, 13);
            labelControl2.TabIndex = 5;
            labelControl2.Text = "\"პროდუქტი ვერ მოიძებნა\" ხმის ფაილი:";
            // 
            // labelControl1
            // 
            labelControl1.Location = new System.Drawing.Point(3, 18);
            labelControl1.Name = "labelControl1";
            labelControl1.Size = new System.Drawing.Size(218, 13);
            labelControl1.TabIndex = 0;
            labelControl1.Text = "ფაულტის მიხედვით შეყვანის რეჟიმი:";
            // 
            // labelControl6
            // 
            labelControl6.Location = new System.Drawing.Point(0, 253);
            labelControl6.Name = "labelControl6";
            labelControl6.Size = new System.Drawing.Size(138, 13);
            labelControl6.TabIndex = 14;
            labelControl6.Text = "დპროგ ფაილის ადგილი";
            // 
            // labelControl7
            // 
            labelControl7.Location = new System.Drawing.Point(3, 285);
            labelControl7.Name = "labelControl7";
            labelControl7.Size = new System.Drawing.Size(239, 13);
            labelControl7.TabIndex = 18;
            labelControl7.Text = "მარტო ფისკალური პრინტერი გამოიყენოს?";
            labelControl7.Click += new System.EventHandler(this.labelControl7_Click);
            // 
            // labelControl8
            // 
            labelControl8.Location = new System.Drawing.Point(3, 135);
            labelControl8.Name = "labelControl8";
            labelControl8.Size = new System.Drawing.Size(23, 13);
            labelControl8.TabIndex = 25;
            labelControl8.Text = "NMQ";
            // 
            // labelControl9
            // 
            labelControl9.Location = new System.Drawing.Point(3, 168);
            labelControl9.Name = "labelControl9";
            labelControl9.Size = new System.Drawing.Size(72, 13);
            labelControl9.TabIndex = 29;
            labelControl9.Text = "DP25 Com port";
            // 
            // txtAdminPassword
            // 
            this.txtAdminPassword.Location = new System.Drawing.Point(240, 102);
            this.txtAdminPassword.Name = "txtAdminPassword";
            this.txtAdminPassword.Properties.AutoHeight = false;
            this.txtAdminPassword.Size = new System.Drawing.Size(327, 20);
            this.txtAdminPassword.TabIndex = 13;
            // 
            // openFileDialog1
            // 
            this.openFileDialog1.Filter = "WAV fayllar|*.wav;*.wave;";
            this.openFileDialog1.Title = "Fayl seçin";
            // 
            // chkAskQuantityFastSelection
            // 
            this.chkAskQuantityFastSelection.Location = new System.Drawing.Point(260, 205);
            this.chkAskQuantityFastSelection.Name = "chkAskQuantityFastSelection";
            this.chkAskQuantityFastSelection.Properties.OffText = "Off";
            this.chkAskQuantityFastSelection.Properties.OnText = "On";
            this.chkAskQuantityFastSelection.Properties.ShowText = false;
            this.chkAskQuantityFastSelection.Size = new System.Drawing.Size(123, 24);
            this.chkAskQuantityFastSelection.TabIndex = 3;
            // 
            // simpleButton2
            // 
            this.simpleButton2.Location = new System.Drawing.Point(203, 441);
            this.simpleButton2.Name = "simpleButton2";
            this.simpleButton2.Size = new System.Drawing.Size(103, 23);
            this.simpleButton2.TabIndex = 11;
            this.simpleButton2.Text = "დაიმახსოვრე";
            this.simpleButton2.Click += new System.EventHandler(this.Save);
            // 
            // cmbCashMachineNumber
            // 
            this.cmbCashMachineNumber.Location = new System.Drawing.Point(240, 76);
            this.cmbCashMachineNumber.Name = "cmbCashMachineNumber";
            this.cmbCashMachineNumber.Properties.AutoHeight = false;
            this.cmbCashMachineNumber.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.cmbCashMachineNumber.Properties.DropDownRows = 10;
            this.cmbCashMachineNumber.Properties.Items.AddRange(new object[] {
            "1",
            "2",
            "3",
            "4",
            "5",
            "6",
            "7",
            "8",
            "9",
            "10",
            "11",
            "12",
            "13",
            "14",
            "15",
            "16",
            "17",
            "18",
            "19",
            "20",
            "21",
            "22",
            "23",
            "24",
            "25"});
            this.cmbCashMachineNumber.Properties.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.DisableTextEditor;
            this.cmbCashMachineNumber.Size = new System.Drawing.Size(327, 20);
            this.cmbCashMachineNumber.TabIndex = 9;
            // 
            // btnOpenFile
            // 
            this.btnOpenFile.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("btnOpenFile.ImageOptions.Image")));
            this.btnOpenFile.Location = new System.Drawing.Point(543, 46);
            this.btnOpenFile.Name = "btnOpenFile";
            this.btnOpenFile.ShowFocusRectangle = DevExpress.Utils.DefaultBoolean.False;
            this.btnOpenFile.Size = new System.Drawing.Size(24, 20);
            this.btnOpenFile.TabIndex = 7;
            this.btnOpenFile.Click += new System.EventHandler(this.OpenFile);
            // 
            // txtGoodNotFound
            // 
            this.txtGoodNotFound.Location = new System.Drawing.Point(240, 50);
            this.txtGoodNotFound.Name = "txtGoodNotFound";
            this.txtGoodNotFound.Properties.AutoHeight = false;
            this.txtGoodNotFound.Size = new System.Drawing.Size(327, 20);
            this.txtGoodNotFound.TabIndex = 6;
            // 
            // rdAuthenticationType
            // 
            this.rdAuthenticationType.Location = new System.Drawing.Point(240, 3);
            this.rdAuthenticationType.Name = "rdAuthenticationType";
            this.rdAuthenticationType.Properties.AllowFocused = false;
            this.rdAuthenticationType.Properties.Items.AddRange(new DevExpress.XtraEditors.Controls.RadioGroupItem[] {
            new DevExpress.XtraEditors.Controls.RadioGroupItem(1, "მომხმარებლის სახელი და პაროლი"),
            new DevExpress.XtraEditors.Controls.RadioGroupItem(2, "ბარკოდით")});
            this.rdAuthenticationType.Properties.ItemsLayout = DevExpress.XtraEditors.RadioGroupItemsLayout.Flow;
            this.rdAuthenticationType.Size = new System.Drawing.Size(327, 39);
            this.rdAuthenticationType.TabIndex = 4;
            // 
            // btnPDrogLocation
            // 
            this.btnPDrogLocation.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("btnPDrogLocation.ImageOptions.Image")));
            this.btnPDrogLocation.Location = new System.Drawing.Point(560, 246);
            this.btnPDrogLocation.Name = "btnPDrogLocation";
            this.btnPDrogLocation.ShowFocusRectangle = DevExpress.Utils.DefaultBoolean.False;
            this.btnPDrogLocation.Size = new System.Drawing.Size(24, 20);
            this.btnPDrogLocation.TabIndex = 16;
            this.btnPDrogLocation.Click += new System.EventHandler(this.OpenDirectory);
            // 
            // askOnlyFiscal
            // 
            this.askOnlyFiscal.Location = new System.Drawing.Point(261, 274);
            this.askOnlyFiscal.Name = "askOnlyFiscal";
            this.askOnlyFiscal.Properties.OffText = "Off";
            this.askOnlyFiscal.Properties.OnText = "On";
            this.askOnlyFiscal.Properties.ShowText = false;
            this.askOnlyFiscal.Size = new System.Drawing.Size(86, 24);
            this.askOnlyFiscal.TabIndex = 17;
            // 
            // cboTaxType
            // 
            this.cboTaxType.EditValue = "None";
            this.cboTaxType.Location = new System.Drawing.Point(240, 132);
            this.cboTaxType.Name = "cboTaxType";
            this.cboTaxType.Properties.AutoHeight = false;
            this.cboTaxType.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.cboTaxType.Properties.DropDownRows = 10;
            this.cboTaxType.Properties.Items.AddRange(new object[] {
            "None",
            "DProg",
            "ZFP",
            "DP25"});
            this.cboTaxType.Properties.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.DisableTextEditor;
            this.cboTaxType.Size = new System.Drawing.Size(259, 20);
            this.cboTaxType.TabIndex = 24;
            // 
            // comboDp25Port
            // 
            this.comboDp25Port.FormattingEnabled = true;
            this.comboDp25Port.Items.AddRange(new object[] {
            "COM1",
            "COM2",
            "COM3",
            "COM4",
            "COM5",
            "COM6",
            "COM7",
            "COM9",
            "COM10",
            "COM11",
            "COM12",
            "COM13",
            "COM14",
            "COM15",
            "COM16",
            "COM17",
            "COM18",
            "COM19",
            "COM20"});
            this.comboDp25Port.Location = new System.Drawing.Point(240, 165);
            this.comboDp25Port.Name = "comboDp25Port";
            this.comboDp25Port.Size = new System.Drawing.Size(66, 21);
            this.comboDp25Port.TabIndex = 28;
            // 
            // labelControl11
            // 
            this.labelControl11.Location = new System.Drawing.Point(3, 322);
            this.labelControl11.Name = "labelControl11";
            this.labelControl11.Size = new System.Drawing.Size(74, 13);
            this.labelControl11.TabIndex = 31;
            this.labelControl11.Text = "Server Address";
            // 
            // txtServerAddress
            // 
            this.txtServerAddress.Location = new System.Drawing.Point(240, 315);
            this.txtServerAddress.Name = "txtServerAddress";
            this.txtServerAddress.Size = new System.Drawing.Size(327, 20);
            this.txtServerAddress.TabIndex = 32;
            // 
            // contextMenuStrip1
            // 
            this.contextMenuStrip1.Name = "contextMenuStrip1";
            this.contextMenuStrip1.Size = new System.Drawing.Size(61, 4);
            // 
            // txtDProgLocation
            // 
            txtDProgLocation.Location = new System.Drawing.Point(240, 246);
            txtDProgLocation.Name = "txtDProgLocation";
            txtDProgLocation.Properties.AutoHeight = false;
            txtDProgLocation.Size = new System.Drawing.Size(327, 20);
            txtDProgLocation.TabIndex = 15;
            // 
            // txtOperationNumber
            // 
            this.txtOperationNumber.Location = new System.Drawing.Point(240, 362);
            this.txtOperationNumber.Name = "txtOperationNumber";
            this.txtOperationNumber.Size = new System.Drawing.Size(327, 20);
            this.txtOperationNumber.TabIndex = 33;
            // 
            // txtOperationPassword
            // 
            this.txtOperationPassword.Location = new System.Drawing.Point(240, 405);
            this.txtOperationPassword.Name = "txtOperationPassword";
            this.txtOperationPassword.Size = new System.Drawing.Size(327, 20);
            this.txtOperationPassword.TabIndex = 34;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(0, 369);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(93, 13);
            this.label1.TabIndex = 35;
            this.label1.Text = "Operation Number";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(4, 408);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(102, 13);
            this.label2.TabIndex = 36;
            this.label2.Text = "Operarion Password";
            // 
            // UcSettingsGeneral
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.txtOperationPassword);
            this.Controls.Add(this.txtOperationNumber);
            this.Controls.Add(this.txtServerAddress);
            this.Controls.Add(this.labelControl11);
            this.Controls.Add(labelControl9);
            this.Controls.Add(this.comboDp25Port);
            this.Controls.Add(labelControl8);
            this.Controls.Add(this.cboTaxType);
            this.Controls.Add(labelControl7);
            this.Controls.Add(this.askOnlyFiscal);
            this.Controls.Add(this.btnPDrogLocation);
            this.Controls.Add(txtDProgLocation);
            this.Controls.Add(labelControl6);
            this.Controls.Add(this.txtAdminPassword);
            this.Controls.Add(labelControl5);
            this.Controls.Add(this.simpleButton2);
            this.Controls.Add(labelControl4);
            this.Controls.Add(this.cmbCashMachineNumber);
            this.Controls.Add(labelControl3);
            this.Controls.Add(this.btnOpenFile);
            this.Controls.Add(this.txtGoodNotFound);
            this.Controls.Add(labelControl2);
            this.Controls.Add(this.rdAuthenticationType);
            this.Controls.Add(this.chkAskQuantityFastSelection);
            this.Controls.Add(labelControl1);
            this.Name = "UcSettingsGeneral";
            this.Size = new System.Drawing.Size(587, 476);
            this.Load += new System.EventHandler(this.Loaded);
            ((System.ComponentModel.ISupportInitialize)(this.txtAdminPassword.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.chkAskQuantityFastSelection.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.cmbCashMachineNumber.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtGoodNotFound.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.rdAuthenticationType.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.askOnlyFiscal.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.cboTaxType.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(txtDProgLocation.Properties)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private DevExpress.XtraEditors.TextEdit txtAdminPassword;
        private System.Windows.Forms.OpenFileDialog openFileDialog1;
        private System.Windows.Forms.FolderBrowserDialog openFolderBrowserDialog;
        private DevExpress.XtraEditors.ToggleSwitch chkAskQuantityFastSelection;
        private DevExpress.XtraEditors.SimpleButton simpleButton2;
        private DevExpress.XtraEditors.ComboBoxEdit cmbCashMachineNumber;
        private DevExpress.XtraEditors.SimpleButton btnOpenFile;
        private DevExpress.XtraEditors.TextEdit txtGoodNotFound;
        private DevExpress.XtraEditors.RadioGroup rdAuthenticationType;
        private DevExpress.XtraEditors.SimpleButton btnPDrogLocation;
        private DevExpress.XtraEditors.ToggleSwitch askOnlyFiscal;
        private DevExpress.XtraEditors.ComboBoxEdit cboTaxType;
        private System.Windows.Forms.ComboBox comboDp25Port;
        private DevExpress.XtraEditors.LabelControl labelControl11;
        private System.Windows.Forms.TextBox txtServerAddress;
        private System.Windows.Forms.ContextMenuStrip contextMenuStrip1;
        private System.Windows.Forms.TextBox txtOperationNumber;
        private System.Windows.Forms.MaskedTextBox txtOperationPassword;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
    }
}
