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
    public class AnnouncementUserConfiguration : DbEntityConfiguration<AnnouncementUser>
    {
        public override void Configure(EntityTypeBuilder<AnnouncementUser> entity)
        {
            entity.HasKey(c => c.Id);
            entity.Property(c => c.AnnouncementId).HasMaxLength(128).IsRequired();
        }
    }
}