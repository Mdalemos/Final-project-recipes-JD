using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Models
{
    public class Categorys
    {

        public int CategoryId { get; set; }

        public string Description { get; set; }

        public Categorys() { }
        public Categorys(int categoryId, string description)
        {
            CategoryId = categoryId;
            Description = description;
        }
    }
}
