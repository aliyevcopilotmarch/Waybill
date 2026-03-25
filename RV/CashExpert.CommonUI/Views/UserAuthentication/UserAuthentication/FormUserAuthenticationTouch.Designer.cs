namespace CashExpert.CommonUI.Views
{
    partial class FormUserAuthenticationTouch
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
            this.tabPane1 = new DevExpress.XtraBars.Navigation.TabPane();
            this.tab1 = new DevExpress.XtraBars.Navigation.TabNavigationPage();
            this.txtUsername = new DevExpress.XtraEditors.ComboBoxEdit();
            this.labelControl2 = new DevExpress.XtraEditors.LabelControl();
            this.labelControl1 = new DevExpress.XtraEditors.LabelControl();
            this.txtPassword = new DevExpress.XtraEditors.TextEdit();
            this.tab2 = new DevExpress.XtraBars.Navigation.TabNavigationPage();
            this.txtBarcode = new CashExpert.CommonUI.Controls.UcSimpleBarcodeControl();
            this.labelControl3 = new DevExpress.XtraEditors.LabelControl();
            this.simpleButton1 = new DevExpress.XtraEditors.SimpleButton();
            this.ucTouchNumpad1 = new CashExpert.CommonUI.Controls.TouchControls.UcTouchNumpad();
            ((System.ComponentModel.ISupportInitialize)(this.tabPane1)).BeginInit();
            this.tabPane1.SuspendLayout();
            this.tab1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.txtUsername.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtPassword.Properties)).BeginInit();
            this.tab2.SuspendLayout();
            this.SuspendLayout();
            // 
            // tabPane1
            // 
            this.tabPane1.AllowTransitionAnimation = DevExpress.Utils.DefaultBoolean.True;
            this.tabPane1.Controls.Add(this.tab1);
            this.tabPane1.Controls.Add(this.tab2);
            this.tabPane1.Dock = System.Windows.Forms.DockStyle.Top;
            this.tabPane1.Location = new System.Drawing.Point(0, 5);
            this.tabPane1.Name = "tabPane1";
            this.tabPane1.Pages.AddRange(new DevExpress.XtraBars.Navigation.NavigationPageBase[] {
            this.tab1,
            this.tab2});
            this.tabPane1.RegularSize = new System.Drawing.Size(308, 103);
            this.tabPane1.SelectedPage = this.tab2;
            this.tabPane1.Size = new System.Drawing.Size(308, 103);
            this.tabPane1.TabAlignment = DevExpress.XtraEditors.Alignment.Center;
            this.tabPane1.TabIndex = 0;
            this.tabPane1.Text = "tabPane1";
            this.tabPane1.TransitionAnimationProperties.FrameCount = 10000;
            this.tabPane1.TransitionAnimationProperties.FrameInterval = 150;
            this.tabPane1.SelectedPageChanged += new DevExpress.XtraBars.Navigation.SelectedPageChangedEventHandler(this.MethodChanged);
            // 
            // tab1
            // 
            this.tab1.Caption = "İstifadəçi ilə";
            this.tab1.Controls.Add(this.txtUsername);
            this.tab1.Controls.Add(this.labelControl2);
            this.tab1.Controls.Add(this.labelControl1);
            this.tab1.Controls.Add(this.txtPassword);
            this.tab1.Name = "tab1";
            this.tab1.Size = new System.Drawing.Size(290, 59);
            // 
            // txtUsername
            // 
            this.txtUsername.Location = new System.Drawing.Point(3, 17);
            this.txtUsername.Name = "txtUsername";
            this.txtUsername.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.txtUsername.Size = new System.Drawing.Size(140, 20);
            this.txtUsername.TabIndex = 0;
            // 
            // labelControl2
            // 
            this.labelControl2.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.labelControl2.Location = new System.Drawing.Point(147, 3);
            this.labelControl2.Name = "labelControl2";
            this.labelControl2.Size = new System.Drawing.Size(50, 13);
            this.labelControl2.TabIndex = 3;
            this.labelControl2.Text = "Parol:";
            // 
            // labelControl1
            // 
            this.labelControl1.Location = new System.Drawing.Point(3, 3);
            this.labelControl1.Name = "labelControl1";
            this.labelControl1.Size = new System.Drawing.Size(142, 13);
            this.labelControl1.TabIndex = 2;
            this.labelControl1.Text = "İstifadəçi adı:";
            // 
            // txtPassword
            // 
            this.txtPassword.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.txtPassword.Location = new System.Drawing.Point(147, 17);
            this.txtPassword.Name = "txtPassword";
            this.txtPassword.Properties.UseSystemPasswordChar = true;
            this.txtPassword.Size = new System.Drawing.Size(140, 20);
            this.txtPassword.TabIndex = 1;
            // 
            // tab2
            // 
            this.tab2.Caption = "Barkod ilə";
            this.tab2.Controls.Add(this.txtBarcode);
            this.tab2.Controls.Add(this.labelControl3);
            this.tab2.Name = "tab2";
            this.tab2.Size = new System.Drawing.Size(290, 59);
            // 
            // txtBarcode
            // 
            this.txtBarcode.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtBarcode.AutoSize = true;
            this.txtBarcode.ElapsedTime = ((long)(0));
            this.txtBarcode.Location = new System.Drawing.Point(3, 16);
            this.txtBarcode.Name = "txtBarcode";
            this.txtBarcode.Size = new System.Drawing.Size(284, 34);
            this.txtBarcode.TabIndex = 5;
            this.txtBarcode.UseSystemPasswordChar = true;
            // 
            // labelControl3
            // 
            this.labelControl3.Location = new System.Drawing.Point(3, 3);
            this.labelControl3.Name = "labelControl3";
            this.labelControl3.Size = new System.Drawing.Size(54, 13);
            this.labelControl3.TabIndex = 4;
            this.labelControl3.Text = "Barkodu:";
            // 
            // simpleButton1
            // 
            this.simpleButton1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.simpleButton1.Appearance.Font = new System.Drawing.Font("Tahoma", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.simpleButton1.Appearance.Options.UseFont = true;
            this.simpleButton1.Location = new System.Drawing.Point(12, 420);
            this.simpleButton1.Name = "simpleButton1";
            this.simpleButton1.ShowFocusRectangle = DevExpress.Utils.DefaultBoolean.False;
            this.simpleButton1.Size = new System.Drawing.Size(284, 51);
            this.simpleButton1.TabIndex = 1;
            this.simpleButton1.Text = "OK";
            this.simpleButton1.Click += new System.EventHandler(this.OK);
            // 
            // ucTouchNumpad1
            // 
            this.ucTouchNumpad1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.ucTouchNumpad1.BackColor = System.Drawing.Color.Transparent;
            this.ucTouchNumpad1.Location = new System.Drawing.Point(12, 111);
            this.ucTouchNumpad1.Margin = new System.Windows.Forms.Padding(0);
            this.ucTouchNumpad1.Name = "ucTouchNumpad1";
            this.ucTouchNumpad1.Size = new System.Drawing.Size(284, 306);
            this.ucTouchNumpad1.TabIndex = 2;
            // 
            // FormUserAuthenticationTouch
            // 
            this.AcceptButton = this.simpleButton1;
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(308, 477);
            this.Controls.Add(this.simpleButton1);
            this.Controls.Add(this.tabPane1);
            this.Controls.Add(this.ucTouchNumpad1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.LookAndFeel.SkinName = "Office 2016 Dark";
            this.LookAndFeel.UseDefaultLookAndFeel = false;
            this.MaximizeBox = false;
            this.Name = "FormUserAuthenticationTouch";
            this.Padding = new System.Windows.Forms.Padding(0, 5, 0, 0);
            this.Text = "İstifadəçi idektifikasiyası";
            this.TopMost = true;
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.KeyPressed);
            ((System.ComponentModel.ISupportInitialize)(this.tabPane1)).EndInit();
            this.tabPane1.ResumeLayout(false);
            this.tab1.ResumeLayout(false);
            this.tab1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.txtUsername.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtPassword.Properties)).EndInit();
            this.tab2.ResumeLayout(false);
            this.tab2.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private DevExpress.XtraBars.Navigation.TabPane tabPane1;
        private DevExpress.XtraBars.Navigation.TabNavigationPage tab1;
        private DevExpress.XtraBars.Navigation.TabNavigationPage tab2;
        private DevExpress.XtraEditors.TextEdit txtPassword;
        private DevExpress.XtraEditors.LabelControl labelControl2;
        private DevExpress.XtraEditors.LabelControl labelControl1;
        private DevExpress.XtraEditors.SimpleButton simpleButton1;
        private DevExpress.XtraEditors.LabelControl labelControl3;
        private DevExpress.XtraEditors.ComboBoxEdit txtUsername;
        private Controls.TouchControls.UcTouchNumpad ucTouchNumpad1;
        private Controls.UcSimpleBarcodeControl txtBarcode;
    }
}