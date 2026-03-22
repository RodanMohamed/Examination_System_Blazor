using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace ExaminationSystem.DAL
{
    public class StudentAnswerConfiguration : IEntityTypeConfiguration<StudentAnswer>
    {
        public void Configure(EntityTypeBuilder<StudentAnswer> builder)
        {
            builder.HasKey(a => a.Id);

            builder.Property(a => a.TextAnswer)
                   .HasMaxLength(2000)
                   .IsRequired(false);

            builder.Property(a => a.IsCorrect)
                   .IsRequired();

            builder.Property(a => a.PointsAwarded)
                   .HasColumnType("decimal(5,2)")
                   .IsRequired();

            // StudentAnswer → ExamResult
            builder.HasOne(a => a.ExamResult)
                   .WithMany(r => r.StudentAnswers)
                   .HasForeignKey(a => a.ExamResultId)
                   .OnDelete(DeleteBehavior.Cascade);

            // StudentAnswer → Question
            builder.HasOne(a => a.Question)
                   .WithMany(q => q.StudentAnswers)
                   .HasForeignKey(a => a.QuestionId)
                   .OnDelete(DeleteBehavior.Restrict);

            // StudentAnswer → Choice (optional)
            builder.HasOne(a => a.Choice)
                   .WithMany()
                   .HasForeignKey(a => a.ChoiceId)
                   .OnDelete(DeleteBehavior.Restrict)
                   .IsRequired(false);
        }
    }
}
