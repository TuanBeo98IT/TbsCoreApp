using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TbsCoreApp.Data.Enums;
using TbsCoreApp.Data.Interfaces;
using TbsCoreApp.Infrastructure.ShareKernel;

namespace TbsCoreApp.Data.Entities
{
    [Table("Blogs")]
    public class Blog : DomainEntity<int>, ISwitchable
    {
        [Required]
        [StringLength(250)]
        public string Name { get; set; }

        [Required]
        [StringLength(250)]
        public string Seo { get; set; }

        [StringLength(500)]
        public string Description { get; set; }

        public string Content { get; set; }

        [StringLength(250)]
        public string Image { get; set; }

        public int SortingOrder { get; set; }

        public Status Status { get; set; }
    }
}
