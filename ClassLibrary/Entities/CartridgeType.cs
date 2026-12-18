using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

public class CartridgeType
{
    [Key]
    public int TypeId { get; set; }
    public string? TypeName { get; set; }
}
