using System;
using System.Collections.Generic;
using System.Text;

namespace Magbojos_GonzalesMiro_SchoolMS.Repositories
{
    public class GenericRepository <T> : I  GenericRepository<T> where T : class
    {
        public GenericRepository() { 
        
        }
    }
}
