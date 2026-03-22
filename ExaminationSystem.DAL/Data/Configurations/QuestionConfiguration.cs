using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace ExaminationSystem.DAL
{
    public class QuestionConfiguration : IEntityTypeConfiguration<Question>
    {
        public void Configure(EntityTypeBuilder<Question> builder)
        {
            builder.HasKey(q => q.Id);

            builder.Property(q => q.Text)
                   .IsRequired();

            builder.Property(q => q.QuestionType)
                   .HasConversion<int>() // enum stored as int
                   .IsRequired();

            builder.Property(q => q.OrderIndex)
                   .IsRequired();

            builder.Property(q => q.Points)
                   .IsRequired();

            builder.Property(q => q.CorrectAnswer)
                   .HasMaxLength(500)
                   .IsRequired(false);

            // Question → Exam (many questions belong to one exam)
            builder.HasOne(q => q.Exam)
                   .WithMany(e => e.Questions)
                   .HasForeignKey(q => q.ExamId)
                   .OnDelete(DeleteBehavior.Restrict);
        }
    
}
}
