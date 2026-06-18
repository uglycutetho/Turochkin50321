using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Turochkin50321.Domain.Entities;

public class Category
{
    public int Id { get; set; }
    public string Name { get; set; }       // мобильные, стационарные, переносные
    public string NormalizedName { get; set; }
}
