using ClosedXML.Excel;

namespace TaxIdnProject.Data
{
    public static class ExcelManipulation
    {
        public static byte[] RenameExcelSheet(byte[] originalExcel, string sheetName, int sheetPos = 0) {

            byte[] result = new byte[0];

            using (XLWorkbook workBook = new XLWorkbook(new MemoryStream(originalExcel)) ) {
                workBook.Worksheet(sheetPos).Name = sheetName;
                using (var ms = new MemoryStream())
                {
                    workBook.SaveAs(ms);
                    result = ms.ToArray();
                }
            }

            return result;
        }
    }
}
