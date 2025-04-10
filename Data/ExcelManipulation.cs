using ClosedXML.Excel;

namespace TaxIdnProject.Data
{
    public static class ExcelManipulation
    {
        public static byte[] RenameExcelSheet(byte[] originalExcel, string sheetName, int sheetPos = 0) {

            byte[] result = new byte[0];

            using (XLWorkbook workBook = new XLWorkbook(new MemoryStream(originalExcel)) ) {
                // Validate the sheet position
                if (sheetPos < 0 || sheetPos >= workBook.Worksheets.Count)
                {
                    throw new ArgumentOutOfRangeException(nameof(sheetPos), "The specified sheet position does not exist.");
                }

                // Get the worksheet by index
                var worksheet = workBook.Worksheet(sheetPos + 1); // +1 because Worksheet(index) is 1-based in ClosedXML
                worksheet.Name = sheetName;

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
