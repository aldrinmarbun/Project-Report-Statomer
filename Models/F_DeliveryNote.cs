using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TaxIdnProject.Models
{
    public class F_DeliveryNote
    {

        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)] 
        public int ID { get; set; }

        [Required]
        [StringLength(8)]
        public string DeliveryNoteID { get; set; } // Required with max length 8

        [Column(TypeName = "nvarchar(64)")]
        public string? InvoiceID { get; set; }
        
        [Column(TypeName = "nvarchar(128)")]
        public string CustomerCode { get; set; }

        [Column(TypeName = "nvarchar(128)")]
        public string CustomerName { get; set; }        
        public DateTime? DeliveryDate { get; set; }  // INI bisa update dari SAP ---> AP_StartTime Technical Name nya

        [Column(TypeName = "nvarchar(128)")]
        public string TransporterCode { get; set; }     // INI bisa di update

        [Column(TypeName = "nvarchar(128)")]
        public string TransporterName { get; set; }     // INI bisa di Update
        public DateTime? ReceiveDate { get; set; }  
        public int? DeliveryInterval { get; set; }      // INI jgn disimpen
        public string? Remark { get; set; }

        public DateTime? LastChangeDateTime { get; set; }       // Keep it Sync with SAP

        [Column(TypeName = "nvarchar(128)")]
        public string? CancellationStatusText { get; set; }

        [Column(TypeName = "nvarchar(128)")]
        public string? ReleaseStatusText { get; set; }

        [Column(TypeName = "varchar(MAX)")]
        public string? _metadata { get; set; }                      // This one is Json
        //public DateTime? LocalUpdateChangeDateTime { get; set; } // Added on ObjectCreation, Updated on Patch
    }

    // For View Only
    // Only Transport Necesarry info only
    public class GetFDeliveryNoteViewDTO {
        public string       DeliveryNoteID      { get; set; }
        public string?      InvoiceID           { get; set; }
        public string       CustomerName        { get; set; }

        public DateTime?    DeliveryDate        { get; set; }
        public string       TransporterCode     { get; set; }

        // Input
        public DateTime?    ReceiveDate         { get; set; }
        public string?      Remark              { get; set; }

        // Metadata
        public string?      _metadata           { get; set; }

        public GetFDeliveryNoteViewDTO () {}
        public GetFDeliveryNoteViewDTO (F_DeliveryNote parent) {
            this.DeliveryNoteID = parent.DeliveryNoteID;
            this.InvoiceID      = parent.InvoiceID;
            this.CustomerName   = parent.CustomerName;

            this.DeliveryDate    = parent.DeliveryDate;
            this.TransporterCode = parent.TransporterCode;

            this.ReceiveDate        = parent.ReceiveDate;
            this.Remark             = parent.Remark;

            
        }
    }
}