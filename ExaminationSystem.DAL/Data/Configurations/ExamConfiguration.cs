using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System.Text;
using ExaminationSystem.DAL;

namespace ExaminationSystem.DAL
{
    public class ExamConfiguration : IEntityTypeConfiguration<Exam>
    {
        public void Configure(EntityTypeBuilder<Exam> builder)
        {
            builder.HasKey(e => e.Id);

            builder.Property(e => e.Title)
                   .IsRequired()
                   .HasMaxLength(200);

            builder.Property(e => e.Description)
                   .HasMaxLength(1000)
                   .IsRequired(false);

            builder.Property(e => e.PassingScore)
                   .HasColumnType("decimal(5,2)")
                   .IsRequired();

            builder.Property(e => e.DurationMinutes)
                   .IsRequired();

            builder.Property(e => e.CreatedAt)
                   .IsRequired();

            builder.Property(e => e.CreatedBy)
                   .HasMaxLength(100)
                   .IsRequired(false);

            builder.Property(e => e.UpdatedBy)
                   .HasMaxLength(100)
                   .IsRequired(false);

            // Soft delete global filter
            builder.HasQueryFilter(e => !e.IsDeleted);
        }
    
}
}
