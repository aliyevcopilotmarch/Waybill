namespace CashExpert.RemoteViewer.Forms
{
    partial class FormMain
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
            this.ucCashServers1 = new CashExpert.RemoteViewer.Controls.UcCashServers();
            this.xtraTabControl1 = new DevExpress.XtraTab.XtraTabControl();
            this.xtraTabPage1 = new DevExpress.XtraTab.XtraTabPage();
            this.ucTabInvoices1 = new CashExpert.RemoteViewer.Controls.Tabs.UcTabInvoices();
            this.xtraTabPage2 = new DevExpress.XtraTab.XtraTabPage();
            this.ucTabDetails1 = new CashExpert.RemoteViewer.Controls.Tabs.UcTabDetails();
            this.xtraTabPage3 = new DevExpress.XtraTab.XtraTabPage();
            this.ucTabActionLogs1 = new CashExpert.RemoteViewer.Controls.Tabs.UcTabActionLogs();
            ((System.ComponentModel.ISupportInitialize)(this.xtraTabControl1)).BeginInit();
            this.xtraTabControl1.SuspendLayout();
            this.xtraTabPage1.SuspendLayout();
            this.xtraTabPage2.SuspendLayout();
            this.xtraTabPage3.SuspendLayout();
            this.SuspendLayout();
            // 
            // ucCashServers1
            // 
            this.ucCashServers1.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.ucCashServers1.Location = new System.Drawing.Point(12, 12);
            this.ucCashServers1.MaximumSize = new System.Drawing.Size(2805, 80);
            this.ucCashServers1.MinimumSize = new System.Drawing.Size(305, 80);
            this.ucCashServers1.Name = "ucCashServers1";
            this.ucCashServers1.Size = new System.Drawing.Size(1074, 80);
            this.ucCashServers1.TabIndex = 0;
            this.ucCashServers1.ServerSelected += new CashExpert.RemoteViewer.Controls.UcCashServers.ServerSelectedEventHandler(this.ServerChanged);
            // 
            // xtraTabControl1
            // 
            this.xtraTabControl1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.xtraTabControl1.Location = new System.Drawing.Point(12, 98);
            this.xtraTabControl1.Name = "xtraTabControl1";
            this.xtraTabControl1.SelectedTabPage = this.xtraTabPage1;
            this.xtraTabControl1.Size = new System.Drawing.Size(1074, 676);
            this.xtraTabControl1.TabIndex = 1;
            this.xtraTabControl1.TabPages.AddRange(new DevExpress.XtraTab.XtraTabPage[] {
            this.xtraTabPage1,
            this.xtraTabPage2,
            this.xtraTabPage3});
            // 
            // xtraTabPage1
            // 
            this.xtraTabPage1.Controls.Add(this.ucTabInvoices1);
            this.xtraTabPage1.Name = "xtraTabPage1";
            this.xtraTabPage1.Size = new System.Drawing.Size(1068, 648);

            //this.xtraTabPage1.Text = "Sənədlər";
            this.xtraTabPage1.Text = "საბუთები";

            // 
            // ucTabInvoices1
            // 
            this.ucTabInvoices1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.ucTabInvoices1.Location = new System.Drawing.Point(0, 0);
            this.ucTabInvoices1.Name = "ucTabInvoices1";
            this.ucTabInvoices1.Size = new System.Drawing.Size(1068, 648);
            this.ucTabInvoices1.TabIndex = 0;
            // 
            // xtraTabPage2
            // 
            this.xtraTabPage2.Controls.Add(this.ucTabDetails1);
            this.xtraTabPage2.Name = "xtraTabPage2";
            this.xtraTabPage2.Size = new System.Drawing.Size(1068, 648);
            this.xtraTabPage2.Text = "Bütün mallar";
            // 
            // ucTabDetails1
            // 
            this.ucTabDetails1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.ucTabDetails1.Location = new System.Drawing.Point(0, 0);
            this.ucTabDetails1.Name = "ucTabDetails1";
            this.ucTabDetails1.Size = new System.Drawing.Size(1068, 648);
            this.ucTabDetails1.TabIndex = 0;
            // 
            // xtraTabPage3
            // 
            this.xtraTabPage3.Controls.Add(this.ucTabActionLogs1);
            this.xtraTabPage3.Name = "xtraTabPage3";
            this.xtraTabPage3.Size = new System.Drawing.Size(1068, 648);
            this.xtraTabPage3.Text = "Əməliyyat loqları";
            // 
            // ucTabActionLogs1
            // 
            this.ucTabActionLogs1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.ucTabActionLogs1.Location = new System.Drawing.Point(0, 0);
            this.ucTabActionLogs1.Name = "ucTabActionLogs1";
            this.ucTabActionLogs1.Size = new System.Drawing.Size(1068, 648);
            this.ucTabActionLogs1.TabIndex = 0;
            // 
            // FormMain
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1098, 786);
            this.Controls.Add(this.xtraTabControl1);
            this.Controls.Add(this.ucCashServers1);
            this.Name = "FormMain";
            this.Text = "Cash Expert Remote Viewer";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.FormIsClosed);
            ((System.ComponentModel.ISupportInitialize)(this.xtraTabControl1)).EndInit();
            this.xtraTabControl1.ResumeLayout(false);
            this.xtraTabPage1.ResumeLayout(false);
            this.xtraTabPage2.ResumeLayout(false);
            this.xtraTabPage3.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private Controls.UcCashServers ucCashServers1;
        private DevExpress.XtraTab.XtraTabControl xtraTabControl1;
        private DevExpress.XtraTab.XtraTabPage xtraTabPage1;
        private DevExpress.XtraTab.XtraTabPage xtraTabPage2;
        private DevExpress.XtraTab.XtraTabPage xtraTabPage3;
        private Controls.Tabs.UcTabInvoices ucTabInvoices1;
        private Controls.Tabs.UcTabDetails ucTabDetails1;
        private Controls.Tabs.UcTabActionLogs ucTabActionLogs1;
    }
}