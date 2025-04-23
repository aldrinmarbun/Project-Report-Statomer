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
        
        [Column(TypeName = "nvarchar(128)")]
        public string CustomerCode { get; set; }

        [Column(TypeName = "nvarchar(128)")]
        public string CustomerName { get; set; }        
        public DateTime? DeliveryDate { get; set; }  // INI bisa update dari SAP

        [Column(TypeName = "nvarchar(128)")]
        public string TransporterCode { get; set; }     // INI bisa di update

        [Column(TypeName = "nvarchar(128)")]
        public string TransporterName { get; set; }     // INI bisa di Update
        public DateTime? ReceiveDate { get; set; }
        public int? DeliveryInterval { get; set; }   
        public string? Remark { get; set; }

        public DateTime? LastChangeDateTime { get; set; }       // Keep it Sync with SAP

        [Column(TypeName = "nvarchar(128)")]
        public string? CancellationStatusText { get; set; }

        [Column(TypeName = "nvarchar(128)")]
        public string? ReleaseStatusText { get; set; }

        //public DateTime? LocalUpdateChangeDateTime { get; set; } // Added on ObjectCreation, Updated on Patch
    }
}