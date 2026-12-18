using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

[Keyless]
public class CartridgeStats
{
    public int Total {  get; set; }
    public int New {  get; set; }
    public int Use { get; set; }
    public int Zapravka { get; set; }
    public int Empty { get; set; }
    public int Ytil {  get; set; }
}

