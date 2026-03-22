using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace ExaminationSystem.DAL
{
    public class StudentConfiguration:IEntityTypeConfiguration<Student>
    {
        public void Configure(EntityTypeBuilder<Student> builder)
        {
            builder.HasKey(s => s.Id);

            builder.Property(s => s.FirstName)
                   .IsRequired()
                   .HasMaxLength(100);

            builder.Property(s => s.LastName)
                   .IsRequired()
                   .HasMaxLength(100);

            builder.Property(s => s.Email)
                   .IsRequired()
                   .HasMaxLength(200);

            builder.Property(s => s.StudentCode)
                   .IsRequired()
                   .HasMaxLength(50);

            builder.Property(s => s.CreatedBy)
                   .HasMaxLength(100)
                   .IsRequired(false);

            builder.Property(s => s.UpdatedBy)
                   .HasMaxLength(100)
                   .IsRequired(false);

            // Unique indexes
            builder.HasIndex(s => s.Email)
                   .IsUnique();

            builder.HasIndex(s => s.StudentCode)
                   .IsUnique();

            // Soft delete global filter
            builder.HasQueryFilter(s => !s.IsDeleted);
        }
    }
}
