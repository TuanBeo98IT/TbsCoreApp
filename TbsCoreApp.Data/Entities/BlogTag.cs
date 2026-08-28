using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TbsCoreApp.Data.Entities
{
    [Table("BlogTags")]
    public class BlogTag
    {
        //[Key]
        //[Column(Order = 1)]
        public int BlogId { get; set; }

        //[Key]
        //[Column(Order = 2)]
        [StringLength(50)]
        public string TagId { get; set; }

        [ForeignKey("BlogId")]
        public virtual Blog Blog { get; set; }

        [ForeignKey("TagId")]
        public virtual Tag Tag { get; set; }
    }
}