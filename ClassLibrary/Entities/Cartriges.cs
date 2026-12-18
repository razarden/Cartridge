using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClassLibrary.Entities
{
    [Table("Cartriges")]
    public class Cartriges
    {
        [Key]
        public int CartridgeId { get; set; }
        public string? Model { get; set; }
        public string? SerialNumber { get; set; }
        public int? PrinterId { get; set; }

        [ForeignKey("PrinterId")]
        public Printers? Printers { get; set; }
        public DateTime? DataPurchase {  get; set; }
        public string? Status { get; set; }
        public int? TypeId { get; set; }

        [ForeignKey("TypeId")]
        public CartridgeType? cartridgeType { get; set; }
        public DateTime? DataInstall {  get; set; }
        public decimal? Price { get; set; }
        public int? ResourcePage { get; set; }
        public string? ColorType { get; set; }


    }
}
 

