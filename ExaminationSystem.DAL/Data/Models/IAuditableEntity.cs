using System;
using System.Collections.Generic;
using System.Text;

namespace ExaminationSystem.DAL
{
    public interface IAuditableEntity
    {
        DateTime CreatedAt { get; set; } 

        string? CreatedBy { get; set; }

        DateTime? UpdatedAt { get; set; }

        string? UpdatedBy { get; set; }

        bool IsDeleted { get; set; }
    }
}
