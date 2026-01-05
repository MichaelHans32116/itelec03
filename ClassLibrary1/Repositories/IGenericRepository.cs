using System;
using System.Collections.Generic;
using System.Text;

namespace Magbojos_GonzalesMiro_SchoolMS.Repositories
{
    public interface IGenericRepository <T> where  T : class
    {
        T GetbyId (int id);
        IEnumerable<T> GetAll ();
        IEnumerable<T> GetAll (int id);
        bool Add (T entity);
        bool Update (T entity);
        bool Delete (T entity);


    }
  
}
