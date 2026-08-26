using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using TbsCoreApp.Infrastructure.ShareKernel;

namespace TbsCoreApp.Data.Entities
{
    [Table("Permissions")]
    public class Permission : DomainEntity<int>
    {
        [Required]
        [StringLength(450)]
        public string RoleId { get; set; }

        [Required]
        [StringLength(128)]
        public string FuntionId { get; set; }

        public bool CanCreate { get; set; }
        public bool CanRead { get; set; }
        public bool CanUpdate { get; set; }
        public bool CanDelete { get; set; }

        [ForeignKey("RoleId")]
        public AppRole AppRole { get; set; }

        [ForeignKey("FuntionId")]
        public Function Function { get; set; }
    }
}