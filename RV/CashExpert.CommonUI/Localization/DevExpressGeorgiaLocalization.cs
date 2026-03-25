
using DevExpress.XtraBars.Localization;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraGrid.Localization;
using DevExpress.XtraPrinting.Localization;

namespace DevExpress.Localizations
{


    //Created and translated by Tamerlan Rustambeyli, July 2016
    public class GeorgiaGirdLocalizer : GridLocalizer
    {
        public override string GetLocalizedString(GridStringId id)
        {
            switch (id)
            {
                case GridStringId.MenuColumnBandCustomization: return "Sütun kollektorunu göstər";
                case GridStringId.MenuColumnColumnCustomization: return "Sütun kollektorunu göstər";
                case GridStringId.MenuGroupPanelShow: return "Qruplaşdırma panelini göstər";
                case GridStringId.MenuGroupPanelHide: return "Qruplaşdırma panelini gizlət";
                case GridStringId.GridGroupPanelText: return "Qruplaşdırmaq istədiyiniz sütunları buraya buraxın";
                case GridStringId.MenuGroupPanelClearGrouping: return "Qruplaşdırmanə ləğv et";
                case GridStringId.MenuGroupPanelFullCollapse: return "Düyümləri bağla";
                case GridStringId.MenuGroupPanelFullExpand: return "Düyümləri aç";
                case GridStringId.PopupFilterCustom: return "(Manual)";
                case GridStringId.MenuColumnAutoFilterRowHide: return "Filtrləmə sətrini gizlət";
                case GridStringId.MenuColumnAutoFilterRowShow: return "Filtrləmə sətrini göstər";
                case GridStringId.MenuColumnClearSorting: return "Nizamlanmanı ləğv et";
                case GridStringId.MenuColumnFilter: return "Filter";
                case GridStringId.MenuColumnFilterEditor: return "Filter redaktor";
                case GridStringId.MenuColumnFilterMode: return "Filter rejimi";
                case GridStringId.MenuColumnRemoveColumn: return "Sütunu sil";
                case GridStringId.MenuColumnShowColumn: return "Sütunu göstər";
                case GridStringId.MenuColumnSortAscending: return "Artan sıra ilə nizamla";
                case GridStringId.MenuColumnSortDescending: return "Azalan sıra ilə nizamla";
                case GridStringId.MenuColumnGroup: return "Bu sütuna görə qruplaşdır";
                case GridStringId.MenuColumnGroupBox: return "Qruplaşdırma qutusu";
                case GridStringId.FindControlClearButton: return "გასუფთავება";
                case GridStringId.FindControlFindButton: return "ძებნა";
                case GridStringId.MenuColumnFindFilterHide: return "Axtarış zolağını gizlət";
                case GridStringId.MenuColumnFindFilterShow: return "Axtarış zolağını göstər";
                case GridStringId.MenuColumnBestFit: return "Optimal genişlik";
                case GridStringId.MenuColumnBestFitAllColumns: return "Bütün sütunları optimal genişlət";
                case GridStringId.PopupFilterAll: return "(Hamısı)";
                case GridStringId.GroupSummaryEditorSummaryAverage: return "Ədədi orta";
                case GridStringId.GroupSummaryEditorSummaryCount: return "დათვლა";
                case GridStringId.GroupSummaryEditorSummaryMax: return "Maks";
                case GridStringId.GroupSummaryEditorSummaryMin: return "Min";
                case GridStringId.GroupSummaryEditorSummarySum: return "Cəm";
                case GridStringId.MenuFooterNone: return "Heç biri";

                case GridStringId.MenuFooterCount: return "Say";
                case GridStringId.MenuFooterMax: return "Maks";
                case GridStringId.MenuFooterMin: return "Min";
                case GridStringId.MenuFooterSum: return "Cəm";
                case GridStringId.MenuFooterAverage: return "Ədədi orta";
                case GridStringId.MenuFooterClearSummaryItems: return "Təmizlə";

                case GridStringId.MenuFooterCountFormat: return "დათვლა: {0:0.0#}";
                case GridStringId.MenuFooterMaxFormat: return "Maks: {0:0.0#}";
                case GridStringId.MenuFooterMinFormat: return "Min: {0:0.0#}";
                case GridStringId.MenuFooterSumFormat: return "Cəm: {0:0.0#}";
                case GridStringId.MenuFooterAverageFormat: return "Orta: {0:0.0#}";

                case GridStringId.MenuFooterAddSummaryItem: return "Yeni aqreqat";

                case GridStringId.PopupFilterBlanks: return "(Boş olanlar)";
                case GridStringId.PopupFilterNonBlanks: return "(Boş olmayanlar)";

                case GridStringId.CustomizationCaption: return "Fərdiləşdirmə";
                case GridStringId.CustomizationFormColumnHint: return "Sütunları kursor ilə tutub buraya sürüşdürməklə cədvəli fərdiləşdirin";

                case GridStringId.FilterBuilderApplyButton: return "Tətbiq et";
                case GridStringId.FilterBuilderCancelButton: return "Ləğv";
                case GridStringId.FilterBuilderCaption: return "Filter generatoru";

                case GridStringId.FilterPanelCustomizeButton: return "Filteri redaktə et";

                case GridStringId.SearchLookUpAddNewButton: return "Yeni sətir əlavə et";

                case GridStringId.GridNewRowText: return "Yeni sətir əlavə et";

            }
            return base.GetLocalizedString(id);
        }
    }
    public class GeorgiaDevExpressLocalizer : Localizer
    {
        public override string GetLocalizedString(StringId id)
        {
            switch (id)
            {

                //Filters
                case StringId.FilterClauseBetween: return "Arasındadır";
                case StringId.FilterClauseAnyOf: return "Bunlardan hansısa biri";
                case StringId.FilterClauseBeginsWith: return "İlə başlayan...";
                case StringId.FilterClauseBetweenAnd: return "və";
                case StringId.FilterClauseContains: return "Özündə saxlayır";
                case StringId.FilterClauseDoesNotContain: return "Özündə saxlamır...";
                case StringId.FilterClauseDoesNotEqual: return "Bərabər deyil";
                case StringId.FilterClauseEndsWith: return "İlə qurtan...";
                case StringId.FilterClauseEquals: return "Bərabərdir";
                case StringId.FilterClauseGreater: return "Böyükdür";
                case StringId.FilterClauseGreaterOrEqual: return "Böyükdür və ya bərabərdir";
                case StringId.FilterClauseIsNotNull: return "Mövcuddur";
                case StringId.FilterClauseIsNotNullOrEmpty: return "Mövcuddur yaxud boş deyil";
                case StringId.FilterClauseIsNull: return "Mövcud deyil";
                case StringId.FilterClauseIsNullOrEmpty: return "Mövcud deyil yaxud boşdur";
                case StringId.FilterClauseLess: return "Kiçikdir";
                case StringId.FilterClauseLessOrEqual: return "Kiçikdir və ya bərabərdir";
                case StringId.FilterClauseLike: return "Oxşardır";
                case StringId.FilterClauseNoneOf: return "Heç biri...";
                case StringId.FilterClauseNotBetween: return "Arasında deyil";
                case StringId.FilterClauseNotLike: return "Oxşamır";


                case StringId.CheckChecked: return "დიახ";
                case StringId.CheckUnchecked: return "არა";
                case StringId.FilterCriteriaToStringFunctionCustomNonDeterministic: return "Manual";
                case StringId.FilterCriteriaToStringFunctionCustom: return "Manual";

                case StringId.TabHeaderButtonClose: return "Bağla";

                case StringId.FilterGroupAnd: return "Və";
                case StringId.FilterGroupNotAnd: return "!Və";
                case StringId.FilterGroupNotOr: return "!Və ya";
                case StringId.FilterGroupOr: return "Və ya";

                case StringId.FilterMenuConditionAdd: return "Şərt əlavə et";
                case StringId.FilterMenuGroupAdd: return "Qruplaşdır";
                case StringId.FilterMenuRowRemove: return "ხაზის წაშლა";
                case StringId.FilterMenuAddNewParameter: return "<Yeni parametr>";
                case StringId.FilterMenuClearAll: return "Hamısını sil";

                case StringId.FilterToolTipElementAdd: return "Siyahıya yeni element əlavə edin";
                case StringId.FilterToolTipKeysAdd: return "('Əlavə et' klavişindən yararlana bilərsiz)";
                case StringId.FilterToolTipKeysRemove: return "(Silmə yaxud Çıxma düymələrini basa bilərsiniz)";
                case StringId.FilterToolTipNodeAction: return "ოპერაციები";
                case StringId.FilterToolTipNodeAdd: return "Bu qrupa yeni şərt əlavə edir";
                case StringId.FilterToolTipNodeRemove: return "Bu şərt ifadəsini silir";
                case StringId.FilterToolTipValueType: return "Qiymətləri müqayisə et";

                case StringId.FilterEmptyEnter: return "<Məlumat daxil edin>";
                case StringId.FilterShowAll: return "Hamısını göstər";


                case StringId.FilterCriteriaToStringFunctionIsOutlookIntervalToday: return "Bu gün";
                case StringId.FilterCriteriaToStringFunctionIsOutlookIntervalBeyondThisYear: return "Qabaq illər";
                case StringId.FilterCriteriaToStringFunctionIsOutlookIntervalEarlierThisMonth: return "Bu aydan əvvəl";
                case StringId.FilterCriteriaToStringFunctionIsOutlookIntervalEarlierThisWeek: return "Bu həftədən əvvəl";
                case StringId.FilterCriteriaToStringFunctionIsOutlookIntervalEarlierThisYear: return "Bu ildən əvvəl";
                case StringId.FilterCriteriaToStringFunctionIsOutlookIntervalLastWeek: return "Keçən həftə";
                case StringId.FilterCriteriaToStringFunctionIsOutlookIntervalLaterThisMonth: return "Bu aydan sonra";
                case StringId.FilterCriteriaToStringFunctionIsOutlookIntervalLaterThisWeek: return "Bu həftədən sonra";
                case StringId.FilterCriteriaToStringFunctionIsOutlookIntervalLaterThisYear: return "Bu ildən sonra";
                case StringId.FilterCriteriaToStringFunctionIsOutlookIntervalNextWeek: return "Gələn həftə";
                case StringId.FilterCriteriaToStringFunctionIsOutlookIntervalPriorThisYear: return "Daha çox bu il";
                case StringId.FilterCriteriaToStringFunctionIsOutlookIntervalTomorrow: return "Sabah";
                case StringId.FilterCriteriaToStringFunctionIsOutlookIntervalYesterday: return "Dünən";

                case StringId.Cancel: return "გაუქმება";
                case StringId.DateEditClear: return "გასუფთავება";
                case StringId.DateEditToday: return "Bu gün";
                case StringId.FilterCriteriaToStringFunctionToday: return "Bu gün";
                case StringId.FilterCriteriaToStringFunctionLocalDateTimeToday: return "Bu gün";
                case StringId.ManageRuleDatesOccurringToday: return "Bu gün";
                case StringId.FilterCriteriaToStringFunctionLocalDateTimeYearBeforeToday: return "Bu gün";

                case StringId.XtraMessageBoxOkButtonText: return "&თანხმობა";
                case StringId.XtraMessageBoxCancelButtonText: return "&გაუქმება";
                case StringId.XtraMessageBoxYesButtonText: return "&დიახ";
                case StringId.XtraMessageBoxNoButtonText: return "&არა";
                case StringId.XtraMessageBoxAbortButtonText: return "&Dayandır";
                case StringId.XtraMessageBoxRetryButtonText: return "&Yenidən cəhd";
                case StringId.XtraMessageBoxIgnoreButtonText: return "&Nəzərə alma";

                case StringId.TextEditMenuCopy: return "Kopyala";
                case StringId.TextEditMenuCut: return "Kəs";
                case StringId.TextEditMenuDelete: return "Sil";
                case StringId.TextEditMenuPaste: return "Yapışdır";
                case StringId.TextEditMenuSelectAll: return "Hamısını seç";
                case StringId.TextEditMenuUndo: return "Geri";

                case StringId.ProgressLoadingData: return "Məlumat yüklənir...";
                case StringId.ProgressPrinting: return "Çap olunur...";
                case StringId.ProgressCancel: return "Ləğv et";
                case StringId.ProgressCreateDocument: return "Sənəd yaradılır...";
                case StringId.ProgressExport: return "Eksport olunur...";
            }

            return base.GetLocalizedString(id);
        }
    }
    public class GeorgiaPreviewLocalizer : PreviewLocalizer
    {
        public override string GetLocalizedString(PreviewStringId id)
        {
            switch (id)
            {
                case PreviewStringId.BarText_MainMenu: return "Əsas menyu";
                case PreviewStringId.BarText_StatusBar: return "Status zolağı";
                case PreviewStringId.BarText_Toolbar: return "Alətlər zolağı";
                case PreviewStringId.Button_Apply: return "Tətbiq et";
                case PreviewStringId.Button_Cancel: return "გაუქმება";
                case PreviewStringId.Button_Help: return "Kömək";
                case PreviewStringId.Button_Ok: return "თანხმობა";
                case PreviewStringId.EMail_From: return "Kimdən";

                case PreviewStringId.TB_TTip_Print: return "Çap et";
                case PreviewStringId.TB_TTip_PrintDirect: return "Sütərli çap";
                case PreviewStringId.MenuItem_BackgrColor: return "Rəng...";
                case PreviewStringId.MenuItem_Background: return "Arxafon rəngi";
                case PreviewStringId.MenuItem_Copy: return "Kopyala";
                case PreviewStringId.MenuItem_CsvDocument: return "CVC faylı";
                case PreviewStringId.MenuItem_Exit: return "Çıxış";
                case PreviewStringId.MenuItem_Export: return "Eksport et";
                case PreviewStringId.MenuItem_File: return "Fayl";
                case PreviewStringId.MenuItem_GraphicDocument: return "Şəkil faylı";
                case PreviewStringId.MenuItem_HtmDocument: return "HTML sənədi";
                case PreviewStringId.MenuItem_MhtDocument: return "MHT faylı";
                case PreviewStringId.MenuItem_PageSetup: return "Səhifənin konfiqurasiyası...";
                case PreviewStringId.MenuItem_PdfDocument: return "PDF fayl";
                case PreviewStringId.MenuItem_Print: return "Çap et...";
                case PreviewStringId.MenuItem_PrintDirect: return "Çap";
                case PreviewStringId.MenuItem_PrintSelection: return "Çap et...";
                case PreviewStringId.MenuItem_RtfDocument: return "RFT faylı";
                case PreviewStringId.MenuItem_Send: return "Göndər";
                case PreviewStringId.MenuItem_TxtDocument: return "Mətn faylı";
                case PreviewStringId.MenuItem_View: return "Görünüş";
                case PreviewStringId.MenuItem_ViewContinuous: return "Mütəmadi";
                case PreviewStringId.MenuItem_ViewFacing: return "Zahiri görünüş";
                case PreviewStringId.MenuItem_ViewStatusbar: return "Status zolağı";
                case PreviewStringId.MenuItem_ViewToolbar: return "Alətlər zolağı";
                case PreviewStringId.MenuItem_Watermark: return "Örtük...";
                case PreviewStringId.MenuItem_XlsDocument: return "XLS faylı";
                case PreviewStringId.MenuItem_XlsxDocument: return "XLSX faylı";
                case PreviewStringId.MenuItem_ZoomPageWidth: return "Səhifə genişliyi";
                case PreviewStringId.MenuItem_ZoomTextWidth: return "Mətnin genişliyi";
                case PreviewStringId.MenuItem_ZoomTwoPages: return "İki səhifə";
                case PreviewStringId.MenuItem_ZoomWholePage: return "Bütün səhifə";

                case PreviewStringId.PrinterStatus_Processing: return "Yüklənir...";
                case PreviewStringId.WaitForm_Caption: return "Lütfən gözləyin";
                case PreviewStringId.Msg_CreatingDocument: return "Sənəd yaradılır...";
            }
            return base.GetLocalizedString(id);
        }
    }

    public class GeorgiaRibbonLocalizer : BarLocalizer
    {
        public override string GetLocalizedString(BarString id)
        {
            switch (id)
            {
                case BarString.SkinsMain: return "Standart mövzular";
                case BarString.SkinsBonus: return "Digər mövzular";
                case BarString.SkinsCustom: return "Fərdi mövzular";
                case BarString.SkinsOffice: return "Ofis mövzular";
                case BarString.SkinsTheme: return "Standart";
                default: return base.GetLocalizedString(id);
            }
        }
    }
}

