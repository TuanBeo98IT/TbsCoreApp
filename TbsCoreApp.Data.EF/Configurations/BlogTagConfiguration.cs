using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TbsCoreApp.Data.Entities;
using static TbsCoreApp.Data.EF.Extensions.ModelBuilderExtensions;

namespace TbsCoreApp.Data.EF.Configurations
{
    public class BlogTagConfiguration : DbEntityConfiguration<BlogTag>
    {
        public override void Configure(EntityTypeBuilder<BlogTag> entity)
        {
            entity.HasKey(c => new { c.BlogId, c.TagId });
            entity.Property(c => c.TagId).HasMaxLength(50).IsRequired().HasColumnType("varchar(50)");
        }
    }
}