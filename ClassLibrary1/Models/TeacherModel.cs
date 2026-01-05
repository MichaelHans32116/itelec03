using System;
using System.Collections.Generic;
using System.Text;

namespace Magbojos_GonzalesMiro_SchoolMS.Models
{
    public class TeacherModel
    {
        public int Id { get; set; }
        public string FullName { get; set; } = string.Empty;

        public int age { get; set; }

        public string gender { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Faculty { get; set; } = string.Empty;
    }
}
