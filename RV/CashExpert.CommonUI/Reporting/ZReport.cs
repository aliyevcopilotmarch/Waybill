using CashExpert.Core.Domain.Entities;
using DevExpress.XtraReports.UI;
using System;

namespace CashExpert.CommonUI.Reporting
{
    public class ZReport : XtraReport, IReport
    {
        private TopMarginBand topMarginBand1;
        private DetailBand detailBand1;
        private ReportHeaderBand ReportHeader;
        private XRLabel lblSellingCount;
        private XRLabel lblSellingAmount;
        private XRLabel lblReturnCount;
        private XRLabel lblReturnAmount;
        private XRLabel lblCancelledCount;
        private XRLabel lblCancelledAmount;
        private XRLabel lblTotalCount;
        private XRLabel lblTotalAmount;
        private XRLine xrLine1;
        private XRLabel lblCashierName;
        private XRLabel lblDate;
        private XRLine xrLine2;
        private XRLabel lblRemovedProductCount;
        private XRLabel lblBankSellingSum;
        private BottomMarginBand bottomMarginBand1;

        public ZReport(SessionReport report, User user)
        {
            InitializeComponent();

            ShowPrintMarginsWarning = false;
            ShowPreviewMarginLines = false;
            ShowPrintStatusDialog = false;

            lblCashierName.Text = user.Fullname;

            //lblDate.Text = DateTime.Now.ToString("D") + ", saat " + DateTime.Now.ToString("HH:mm");
            lblDate.Text = DateTime.Now.ToString("dd.MM.yyyy HH:mm");

            lblSellingCount.Text = report.SellingCount.ToString();
            lblSellingAmount.Text = report.SellingSum.ToDecimalString();
            lblReturnCount.Text = report.ReturnCount.ToString();
            lblReturnAmount.Text = report.ReturnSum.ToDecimalString();
            lblCancelledCount.Text = report.CancelledCount.ToString();
            lblCancelledAmount.Text = report.CancelledSum.ToDecimalString();
            lblRemovedProductCount.Text = report.DeletedRowCount.ToString();
            lblBankSellingSum.Text = report.BankSellingSum.ToString();

            lblTotalCount.Text = report.TotalCount.ToString();
            lblTotalAmount.Text = report.TotalDebt.ToDecimalString();
        }
        public void PrintDirectly()
        {
            this.Print();
        }
        public void ShowPreview()
        {
            this.ShowPreviewDialog();
        }

        private void InitializeComponent()
        {
            DevExpress.XtraReports.UI.XRLabel xrLabel15;
            DevExpress.XtraReports.UI.XRLabel xrLabel1;
            DevExpress.XtraReports.UI.XRLabel xrLabel3;
            DevExpress.XtraReports.UI.XRLabel xrLabel5;
            DevExpress.XtraReports.UI.XRLabel xrLabel7;
            DevExpress.XtraReports.UI.XRLabel xrLabel9;
            DevExpress.XtraReports.UI.XRLabel xrLabel11;
            DevExpress.XtraReports.UI.XRLabel xrLabel13;
            DevExpress.XtraReports.UI.XRLabel xrLabel2;
            DevExpress.XtraReports.UI.XRLabel xrLabel6;
            DevExpress.XtraReports.UI.XRLabel xrLabel8;
            DevExpress.XtraReports.UI.XRLabel xrLabel4;
            DevExpress.XtraReports.UI.XRLabel xrLabel14;
            this.topMarginBand1 = new DevExpress.XtraReports.UI.TopMarginBand();
            this.detailBand1 = new DevExpress.XtraReports.UI.DetailBand();
            this.bottomMarginBand1 = new DevExpress.XtraReports.UI.BottomMarginBand();
            this.ReportHeader = new DevExpress.XtraReports.UI.ReportHeaderBand();
            this.lblBankSellingSum = new DevExpress.XtraReports.UI.XRLabel();
            this.lblRemovedProductCount = new DevExpress.XtraReports.UI.XRLabel();
            this.xrLine2 = new DevExpress.XtraReports.UI.XRLine();
            this.lblDate = new DevExpress.XtraReports.UI.XRLabel();
            this.lblCashierName = new DevExpress.XtraReports.UI.XRLabel();
            this.lblSellingCount = new DevExpress.XtraReports.UI.XRLabel();
            this.lblSellingAmount = new DevExpress.XtraReports.UI.XRLabel();
            this.lblReturnCount = new DevExpress.XtraReports.UI.XRLabel();
            this.lblReturnAmount = new DevExpress.XtraReports.UI.XRLabel();
            this.lblCancelledCount = new DevExpress.XtraReports.UI.XRLabel();
            this.lblCancelledAmount = new DevExpress.XtraReports.UI.XRLabel();
            this.lblTotalCount = new DevExpress.XtraReports.UI.XRLabel();
            this.lblTotalAmount = new DevExpress.XtraReports.UI.XRLabel();
            this.xrLine1 = new DevExpress.XtraReports.UI.XRLine();
            xrLabel15 = new DevExpress.XtraReports.UI.XRLabel();
            xrLabel1 = new DevExpress.XtraReports.UI.XRLabel();
            xrLabel3 = new DevExpress.XtraReports.UI.XRLabel();
            xrLabel5 = new DevExpress.XtraReports.UI.XRLabel();
            xrLabel7 = new DevExpress.XtraReports.UI.XRLabel();
            xrLabel9 = new DevExpress.XtraReports.UI.XRLabel();
            xrLabel11 = new DevExpress.XtraReports.UI.XRLabel();
            xrLabel13 = new DevExpress.XtraReports.UI.XRLabel();
            xrLabel2 = new DevExpress.XtraReports.UI.XRLabel();
            xrLabel6 = new DevExpress.XtraReports.UI.XRLabel();
            xrLabel8 = new DevExpress.XtraReports.UI.XRLabel();
            xrLabel4 = new DevExpress.XtraReports.UI.XRLabel();
            xrLabel14 = new DevExpress.XtraReports.UI.XRLabel();
            ((System.ComponentModel.ISupportInitialize)(this)).BeginInit();
            // 
            // xrLabel15
            // 
            xrLabel15.LocationFloat = new DevExpress.Utils.PointFloat(0F, 270.375F);
            xrLabel15.Name = "xrLabel15";
            xrLabel15.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
            xrLabel15.SizeF = new System.Drawing.SizeF(194.7917F, 22.16666F);
            xrLabel15.StylePriority.UseTextAlignment = false;
            xrLabel15.Text = "საბოლოო ფასი:";
            xrLabel15.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft;
            // 
            // xrLabel1
            // 
            xrLabel1.LocationFloat = new DevExpress.Utils.PointFloat(0F, 69.79166F);
            xrLabel1.Name = "xrLabel1";
            xrLabel1.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
            xrLabel1.SizeF = new System.Drawing.SizeF(194.7917F, 18.83331F);
            xrLabel1.StylePriority.UseTextAlignment = false;
            xrLabel1.Text = "გაყიდვების ნომერი:";
            xrLabel1.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft;
            // 
            // xrLabel3
            // 
            xrLabel3.LocationFloat = new DevExpress.Utils.PointFloat(0F, 88.62497F);
            xrLabel3.Name = "xrLabel3";
            xrLabel3.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
            xrLabel3.SizeF = new System.Drawing.SizeF(194.7917F, 18.83331F);
            xrLabel3.StylePriority.UseTextAlignment = false;
            xrLabel3.Text = "გაყიდვების თანხა:";
            xrLabel3.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft;
            // 
            // xrLabel5
            // 
            xrLabel5.LocationFloat = new DevExpress.Utils.PointFloat(0F, 126.2916F);
            xrLabel5.Name = "xrLabel5";
            xrLabel5.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
            xrLabel5.SizeF = new System.Drawing.SizeF(194.7917F, 18.83331F);
            xrLabel5.StylePriority.UseTextAlignment = false;
            xrLabel5.Text = "დაბრუნების ნომერი:";
            xrLabel5.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft;
            // 
            // xrLabel7
            // 
            xrLabel7.LocationFloat = new DevExpress.Utils.PointFloat(0F, 145.1249F);
            xrLabel7.Name = "xrLabel7";
            xrLabel7.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
            xrLabel7.SizeF = new System.Drawing.SizeF(194.7917F, 18.83331F);
            xrLabel7.StylePriority.UseTextAlignment = false;
            xrLabel7.Text = "დაფარვის თანხა:";
            xrLabel7.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft;
            // 
            // xrLabel9
            // 
            xrLabel9.LocationFloat = new DevExpress.Utils.PointFloat(0F, 163.9583F);
            xrLabel9.Name = "xrLabel9";
            xrLabel9.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
            xrLabel9.SizeF = new System.Drawing.SizeF(194.7917F, 18.83331F);
            xrLabel9.StylePriority.UseTextAlignment = false;
            xrLabel9.Text = "გაუქმების ნომერი:";
            xrLabel9.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft;
            // 
            // xrLabel11
            // 
            xrLabel11.LocationFloat = new DevExpress.Utils.PointFloat(0F, 182.7916F);
            xrLabel11.Name = "xrLabel11";
            xrLabel11.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
            xrLabel11.SizeF = new System.Drawing.SizeF(194.7917F, 18.83331F);
            xrLabel11.StylePriority.UseTextAlignment = false;
            xrLabel11.Text = "თანხის გაუქმება:";
            xrLabel11.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft;
            // 
            // xrLabel13
            // 
            xrLabel13.LocationFloat = new DevExpress.Utils.PointFloat(0F, 220.4582F);
            xrLabel13.Name = "xrLabel13";
            xrLabel13.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
            xrLabel13.SizeF = new System.Drawing.SizeF(194.7917F, 18.83331F);
            xrLabel13.StylePriority.UseTextAlignment = false;
            xrLabel13.Text = "საბოლოო დოკუმენტის ნომერი:";
            xrLabel13.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft;
            // 
            // xrLabel2
            // 
            xrLabel2.LocationFloat = new DevExpress.Utils.PointFloat(0F, 18.8333F);
            xrLabel2.Name = "xrLabel2";
            xrLabel2.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
            xrLabel2.SizeF = new System.Drawing.SizeF(47.9167F, 18.83331F);
            xrLabel2.StylePriority.UseTextAlignment = false;
            xrLabel2.Text = "მოლარე:";
            xrLabel2.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft;
            // 
            // xrLabel6
            // 
            xrLabel6.LocationFloat = new DevExpress.Utils.PointFloat(0F, 0F);
            xrLabel6.Name = "xrLabel6";
            xrLabel6.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
            xrLabel6.SizeF = new System.Drawing.SizeF(267F, 18.83331F);
            xrLabel6.StylePriority.UseTextAlignment = false;
            xrLabel6.Text = "თავის მხრივ, მოხსენება";
            xrLabel6.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter;
            // 
            // xrLabel8
            // 
            xrLabel8.LocationFloat = new DevExpress.Utils.PointFloat(0F, 37.66661F);
            xrLabel8.Name = "xrLabel8";
            xrLabel8.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
            xrLabel8.SizeF = new System.Drawing.SizeF(47.9167F, 18.83331F);
            xrLabel8.StylePriority.UseTextAlignment = false;
            xrLabel8.Text = "თარიღი:";
            xrLabel8.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft;
            // 
            // xrLabel4
            // 
            xrLabel4.LocationFloat = new DevExpress.Utils.PointFloat(0F, 201.6249F);
            xrLabel4.Name = "xrLabel4";
            xrLabel4.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
            xrLabel4.SizeF = new System.Drawing.SizeF(194.7917F, 18.83331F);
            xrLabel4.StylePriority.UseTextAlignment = false;
            xrLabel4.Text = "წაშლილი პროდუქციის რაოდენობა:";
            xrLabel4.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft;
            // 
            // xrLabel14
            // 
            xrLabel14.LocationFloat = new DevExpress.Utils.PointFloat(0F, 107.4583F);
            xrLabel14.Name = "xrLabel14";
            xrLabel14.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
            xrLabel14.SizeF = new System.Drawing.SizeF(194.7917F, 18.83331F);
            xrLabel14.StylePriority.UseTextAlignment = false;
            xrLabel14.Text = "მთლიანი გაყიდვები ბანკის მიერ:";
            xrLabel14.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft;
            // 
            // topMarginBand1
            // 
            this.topMarginBand1.HeightF = 21F;
            this.topMarginBand1.Name = "topMarginBand1";
            // 
            // detailBand1
            // 
            this.detailBand1.Expanded = false;
            this.detailBand1.HeightF = 0F;
            this.detailBand1.Name = "detailBand1";
            // 
            // bottomMarginBand1
            // 
            this.bottomMarginBand1.HeightF = 70.12502F;
            this.bottomMarginBand1.Name = "bottomMarginBand1";
            // 
            // ReportHeader
            // 
            this.ReportHeader.Controls.AddRange(new DevExpress.XtraReports.UI.XRControl[] {
            this.lblBankSellingSum,
            xrLabel14,
            xrLabel4,
            this.lblRemovedProductCount,
            this.xrLine2,
            xrLabel8,
            this.lblDate,
            xrLabel6,
            xrLabel2,
            this.lblCashierName,
            xrLabel15,
            xrLabel1,
            this.lblSellingCount,
            this.lblSellingAmount,
            xrLabel3,
            this.lblReturnCount,
            xrLabel5,
            this.lblReturnAmount,
            xrLabel7,
            this.lblCancelledCount,
            xrLabel9,
            this.lblCancelledAmount,
            xrLabel11,
            this.lblTotalCount,
            xrLabel13,
            this.lblTotalAmount,
            this.xrLine1});
            this.ReportHeader.HeightF = 302.5417F;
            this.ReportHeader.Name = "ReportHeader";
            // 
            // lblBankSellingSum
            // 
            this.lblBankSellingSum.Font = new System.Drawing.Font("Times New Roman", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblBankSellingSum.LocationFloat = new DevExpress.Utils.PointFloat(194.7916F, 107.4583F);
            this.lblBankSellingSum.Name = "lblBankSellingSum";
            this.lblBankSellingSum.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
            this.lblBankSellingSum.SizeF = new System.Drawing.SizeF(72.20833F, 18.83331F);
            this.lblBankSellingSum.StylePriority.UseFont = false;
            this.lblBankSellingSum.StylePriority.UseTextAlignment = false;
            this.lblBankSellingSum.Text = "0.00";
            this.lblBankSellingSum.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight;
            // 
            // lblRemovedProductCount
            // 
            this.lblRemovedProductCount.Font = new System.Drawing.Font("Times New Roman", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRemovedProductCount.LocationFloat = new DevExpress.Utils.PointFloat(194.7916F, 201.6249F);
            this.lblRemovedProductCount.Name = "lblRemovedProductCount";
            this.lblRemovedProductCount.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
            this.lblRemovedProductCount.SizeF = new System.Drawing.SizeF(72.20833F, 18.83331F);
            this.lblRemovedProductCount.StylePriority.UseFont = false;
            this.lblRemovedProductCount.StylePriority.UseTextAlignment = false;
            this.lblRemovedProductCount.Text = "0.00";
            this.lblRemovedProductCount.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight;
            // 
            // xrLine2
            // 
            this.xrLine2.LocationFloat = new DevExpress.Utils.PointFloat(0F, 56.49991F);
            this.xrLine2.Name = "xrLine2";
            this.xrLine2.SizeF = new System.Drawing.SizeF(267F, 10.49998F);
            // 
            // lblDate
            // 
            this.lblDate.LocationFloat = new DevExpress.Utils.PointFloat(47.9167F, 37.66661F);
            this.lblDate.Name = "lblDate";
            this.lblDate.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
            this.lblDate.SizeF = new System.Drawing.SizeF(219.0833F, 18.83331F);
            this.lblDate.StylePriority.UseTextAlignment = false;
            this.lblDate.Text = "Filankəsov Filankəs";
            this.lblDate.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft;
            // 
            // lblCashierName
            // 
            this.lblCashierName.LocationFloat = new DevExpress.Utils.PointFloat(47.9167F, 18.8333F);
            this.lblCashierName.Name = "lblCashierName";
            this.lblCashierName.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
            this.lblCashierName.SizeF = new System.Drawing.SizeF(219.0833F, 18.83331F);
            this.lblCashierName.StylePriority.UseTextAlignment = false;
            this.lblCashierName.Text = "Filankəsov Filankəs";
            this.lblCashierName.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft;
            // 
            // lblSellingCount
            // 
            this.lblSellingCount.Font = new System.Drawing.Font("Times New Roman", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSellingCount.LocationFloat = new DevExpress.Utils.PointFloat(194.7917F, 69.79166F);
            this.lblSellingCount.Name = "lblSellingCount";
            this.lblSellingCount.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
            this.lblSellingCount.SizeF = new System.Drawing.SizeF(72.20833F, 18.83331F);
            this.lblSellingCount.StylePriority.UseFont = false;
            this.lblSellingCount.StylePriority.UseTextAlignment = false;
            this.lblSellingCount.Text = "0.00";
            this.lblSellingCount.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight;
            // 
            // lblSellingAmount
            // 
            this.lblSellingAmount.Font = new System.Drawing.Font("Times New Roman", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSellingAmount.LocationFloat = new DevExpress.Utils.PointFloat(194.7917F, 88.62498F);
            this.lblSellingAmount.Name = "lblSellingAmount";
            this.lblSellingAmount.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
            this.lblSellingAmount.SizeF = new System.Drawing.SizeF(72.20833F, 18.83331F);
            this.lblSellingAmount.StylePriority.UseFont = false;
            this.lblSellingAmount.StylePriority.UseTextAlignment = false;
            this.lblSellingAmount.Text = "0.00";
            this.lblSellingAmount.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight;
            // 
            // lblReturnCount
            // 
            this.lblReturnCount.Font = new System.Drawing.Font("Times New Roman", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblReturnCount.LocationFloat = new DevExpress.Utils.PointFloat(194.7916F, 126.2916F);
            this.lblReturnCount.Name = "lblReturnCount";
            this.lblReturnCount.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
            this.lblReturnCount.SizeF = new System.Drawing.SizeF(72.20833F, 18.83331F);
            this.lblReturnCount.StylePriority.UseFont = false;
            this.lblReturnCount.StylePriority.UseTextAlignment = false;
            this.lblReturnCount.Text = "0.00";
            this.lblReturnCount.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight;
            // 
            // lblReturnAmount
            // 
            this.lblReturnAmount.Font = new System.Drawing.Font("Times New Roman", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblReturnAmount.LocationFloat = new DevExpress.Utils.PointFloat(194.7916F, 145.1249F);
            this.lblReturnAmount.Name = "lblReturnAmount";
            this.lblReturnAmount.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
            this.lblReturnAmount.SizeF = new System.Drawing.SizeF(72.20833F, 18.83331F);
            this.lblReturnAmount.StylePriority.UseFont = false;
            this.lblReturnAmount.StylePriority.UseTextAlignment = false;
            this.lblReturnAmount.Text = "0.00";
            this.lblReturnAmount.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight;
            // 
            // lblCancelledCount
            // 
            this.lblCancelledCount.Font = new System.Drawing.Font("Times New Roman", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCancelledCount.LocationFloat = new DevExpress.Utils.PointFloat(194.7916F, 163.9583F);
            this.lblCancelledCount.Name = "lblCancelledCount";
            this.lblCancelledCount.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
            this.lblCancelledCount.SizeF = new System.Drawing.SizeF(72.20833F, 18.83331F);
            this.lblCancelledCount.StylePriority.UseFont = false;
            this.lblCancelledCount.StylePriority.UseTextAlignment = false;
            this.lblCancelledCount.Text = "0.00";
            this.lblCancelledCount.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight;
            // 
            // lblCancelledAmount
            // 
            this.lblCancelledAmount.Font = new System.Drawing.Font("Times New Roman", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCancelledAmount.LocationFloat = new DevExpress.Utils.PointFloat(194.7916F, 182.7916F);
            this.lblCancelledAmount.Name = "lblCancelledAmount";
            this.lblCancelledAmount.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
            this.lblCancelledAmount.SizeF = new System.Drawing.SizeF(72.20833F, 18.83331F);
            this.lblCancelledAmount.StylePriority.UseFont = false;
            this.lblCancelledAmount.StylePriority.UseTextAlignment = false;
            this.lblCancelledAmount.Text = "0.00";
            this.lblCancelledAmount.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight;
            // 
            // lblTotalCount
            // 
            this.lblTotalCount.Font = new System.Drawing.Font("Times New Roman", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotalCount.LocationFloat = new DevExpress.Utils.PointFloat(194.7916F, 220.4582F);
            this.lblTotalCount.Name = "lblTotalCount";
            this.lblTotalCount.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
            this.lblTotalCount.SizeF = new System.Drawing.SizeF(72.20833F, 18.83331F);
            this.lblTotalCount.StylePriority.UseFont = false;
            this.lblTotalCount.StylePriority.UseTextAlignment = false;
            this.lblTotalCount.Text = "0.00";
            this.lblTotalCount.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight;
            // 
            // lblTotalAmount
            // 
            this.lblTotalAmount.Font = new System.Drawing.Font("Times New Roman", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotalAmount.LocationFloat = new DevExpress.Utils.PointFloat(194.7917F, 273.7083F);
            this.lblTotalAmount.Name = "lblTotalAmount";
            this.lblTotalAmount.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
            this.lblTotalAmount.SizeF = new System.Drawing.SizeF(72.20833F, 18.83331F);
            this.lblTotalAmount.StylePriority.UseFont = false;
            this.lblTotalAmount.StylePriority.UseTextAlignment = false;
            this.lblTotalAmount.Text = "0.00";
            this.lblTotalAmount.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight;
            // 
            // xrLine1
            // 
            this.xrLine1.LocationFloat = new DevExpress.Utils.PointFloat(0F, 258.1248F);
            this.xrLine1.Name = "xrLine1";
            this.xrLine1.SizeF = new System.Drawing.SizeF(267F, 10.49998F);
            // 
            // ZReport
            // 
            this.Bands.AddRange(new DevExpress.XtraReports.UI.Band[] {
            this.topMarginBand1,
            this.detailBand1,
            this.bottomMarginBand1,
            this.ReportHeader});
            this.Margins = new System.Drawing.Printing.Margins(8, 565, 21, 70);
            this.Version = "18.2";
            ((System.ComponentModel.ISupportInitialize)(this)).EndInit();

        }
    }
}
