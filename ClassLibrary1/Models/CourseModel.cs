using System;
using System.Collections.Generic;
using System.Text;

namespace Magbojos_GonzalesMiro_SchoolMS.Models
{
    public class CourseModel
    {
        public int courseId { get; set; }
        public string courseName { get; set; } = string.Empty;

        public int Units { get; set; }

        public string CourseCode { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
    }
}
