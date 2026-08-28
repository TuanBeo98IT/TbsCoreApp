using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TbsCoreApp.Data.Entities;
using static TbsCoreApp.Data.EF.Extensions.ModelBuilderExtensions;

namespace TbsCoreApp.Data.EF.Configurations
{
    public class PermissionConfiguration : DbEntityConfiguration<Permission>
    {
        public override void Configure(EntityTypeBuilder<Permission> entity)
        {
            entity.Property(c => c.FuntionId).HasMaxLength(128).IsRequired();
        }
    }
}
