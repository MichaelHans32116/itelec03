using System;
using System.Collections.Generic;
using System.Text;

namespace Magbojos_GonzalesMiro_SchoolMS.Models
{
    public class StudentModel
    {
        public int StudentId { get; set; }

        public int StudentNo { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string MiddleName { get; set; } = string.Empty;
        public string LastName {get; set; } = string.Empty;
        public int Age { get; set; }
        public string Gender { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public int Phone { get; set; }

    }
}
