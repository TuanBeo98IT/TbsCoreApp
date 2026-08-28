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
    public class AnnouncementConfiguration : DbEntityConfiguration<Announcement>
    {
        public override void Configure(EntityTypeBuilder<Announcement> entity)
        {
            entity.HasKey(c => c.Id);
            entity.Property(c => c.Id).HasMaxLength(128).IsRequired(); // Đặt 128 cho khớp với AnnouncementUser.AnnouncementId
        }
    }
}
