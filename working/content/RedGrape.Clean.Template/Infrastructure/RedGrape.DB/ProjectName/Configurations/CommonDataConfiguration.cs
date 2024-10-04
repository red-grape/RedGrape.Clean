using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RedGrape.DB.ProjectName.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RedGrape.DB.ProjectName.Configurations
{
    internal class CommonDataConfiguration : IEntityTypeConfiguration<CommonDataEntity>
    {
        public void Configure(EntityTypeBuilder<CommonDataEntity> builder)
        {
            builder.HasKey(a => a.ID);
            builder.Property(a => a.ID)
                .ValueGeneratedOnAdd();

            builder.Property(a => a.FixID)
                .IsRequired();

            builder.Property(a => a.Tag)
                .HasColumnType("nvarchar")
                .HasMaxLength(50);


            builder.Property(a => a.Caption)
                .HasColumnType("nvarchar")
                .HasMaxLength(100);

        }
    }
}
