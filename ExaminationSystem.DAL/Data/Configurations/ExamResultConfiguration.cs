using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace ExaminationSystem.DAL
{
    public class ExamResultConfiguration:IEntityTypeConfiguration<ExamResult>
    {
        public void Configure(EntityTypeBuilder<ExamResult> builder)
        {
            builder.HasKey(r => r.Id);

            builder.Property(r => r.Score)
                   .HasColumnType("decimal(5,2)")
                   .IsRequired();

            builder.Property(r => r.TotalScore)
                   .HasColumnType("decimal(5,2)")
                   .IsRequired();

            builder.Property(r => r.IsPassed)
                   .IsRequired();

            builder.Property(r => r.StartedAt)
                   .IsRequired();

            builder.Property(r => r.CreatedBy)
                   .HasMaxLength(100)
                   .IsRequired(false);

            builder.Property(r => r.UpdatedBy)
                   .HasMaxLength(100)
                   .IsRequired(false);

            // ExamResult → Student
            builder.HasOne(r => r.Student)
                   .WithMany(s => s.ExamResults)
                   .HasForeignKey(r => r.StudentId)
                   .OnDelete(DeleteBehavior.Restrict);

            // ExamResult → Exam
            builder.HasOne(r => r.Exam)
                   .WithMany(e => e.ExamResults)
                   .HasForeignKey(r => r.ExamId)
                   .OnDelete(DeleteBehavior.Restrict);

            // Soft delete global filter
            builder.HasQueryFilter(r => !r.IsDeleted);
        }
    }
}

