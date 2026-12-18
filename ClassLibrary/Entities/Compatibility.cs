using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System.ComponentModel.DataAnnotations.Schema;

public class Compatibility
{
    [ForeignKey("Id")]
    public int Id { get; set; }

    [ForeignKey("PrinterId")]
    public int PrinterId { get; set; }

}


