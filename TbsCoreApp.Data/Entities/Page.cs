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
    [Table("Pages")]
    public class Page : DomainEntity<int>, ISwitchable
    {
        [Required]
        [MaxLength(256)]
        public string Name { get; set; }

        [Required]
        [MaxLength(256)]
        public string Alias { get; set; }

        public string Content { get; set; }
        public Status Status { get; set; }
    }
}