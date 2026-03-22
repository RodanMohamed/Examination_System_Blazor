using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace ExaminationSystem.DAL
{
    public class ChoiceConfiguration : IEntityTypeConfiguration<Choice>
    {
        public void Configure(EntityTypeBuilder<Choice> builder)
        {
            builder.HasKey(c => c.Id);

            builder.Property(c => c.Text)
                   .IsRequired()
                   .HasMaxLength(1000);

            builder.Property(c => c.IsCorrect)
                   .IsRequired();

            builder.Property(c => c.OrderIndex)
                   .IsRequired();

            // Choice → Question
            builder.HasOne(c => c.Question)
                   .WithMany(q => q.Choices)
                   .HasForeignKey(c => c.QuestionId)
                   .OnDelete(DeleteBehavior.Restrict);
        }
    }
    
}
