using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TaxIdnProject.Models
{
    public class F_CustInvoice
    {
        [Key]
        [Column(TypeName = "int")]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int ID { get; set; }

        [Column(TypeName = "varchar(8)")]
        public string? InvoiceID { get; set; }

        [Column(TypeName = "varchar(128)")]
        public string? CustomerName { get; set; }

        public DateTime? InvoiceDate { get; set; }
        public DateTime? InvoiceDueDate { get; set; }
        // Calculated using Stored Procedure
        public DateTime? InvoicePrintDate { get; set; }

        [Column(TypeName = "varchar(8)")]
        public string? TermCode { get; set; }
        public int? TermDays { get; set; }

        [Column(TypeName = "varchar(32)")]
        public string? CurrencyCode { get; set; }
        [Column(TypeName = "decimal(32,25)")]
        public decimal? ExchangeRate { get; set; }

        [Column(TypeName = "decimal(21,4)")]
        public decimal? TotalNetAmount { get; set; }

        // INPUT
        // This one is Faktur Pajak PrintDate
        public DateTime? InvoiceFPPrintDate { get; set; }

        public DateTime? InvoiceSentEmailDate { get; set; }
        public DateTime? InvoiceConfirmedSentEmailDate { get; set; }
        
        public DateTime? InvoiceSentLetterDateTime { get; set; }

        [Column(TypeName = "varchar(32)")]
        public string? Remark { get; set; }

        // This One is MetaData
        public DateTime? SAPLastChangeDateTime { get; set; }    // Last update by sap
        public DateTime LocalLastChangeDateTime { get; set; }   // Last update by our system

        [Column(TypeName = "varchar(512)")]
        public string? CancellationIndicator { get; set; }
    }
}
