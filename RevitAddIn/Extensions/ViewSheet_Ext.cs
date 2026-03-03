using Autodesk.Revit.DB;

namespace RevitAddIn.Extensions
{
    public static class ViewSheet_Ext
    {
        public static string Ext_ToSheetKey(this ViewSheet sheet, bool includeId = false)
        {
            if (sheet == null) { return "Invalid sheet"; }

            if (includeId)
            {
                return $"{sheet.SheetNumber}: {sheet.Name} - [{sheet.Id.ToString()}]";
            }
            else
            {
                return $"{sheet.SheetNumber}: {sheet.Name}";
            }
        }
    }
}
