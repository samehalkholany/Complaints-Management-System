using System.Collections.Generic;
using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
namespace WebApplication19.Models.ClsControllAbu.ClsGollege
{
    public class ClsCollegeProcess : ClsAbControllProcess<ClsCollege>
    {

        ApplicationDbContext db;


      public  ClsCollegeProcess(ApplicationDbContext db )
        {
            this.db = db;
        }
        public void Add(ClsCollege table)
        {
            db.Add (table);
            db.SaveChanges();
        }

        public void Delete(ClsCollege table)
        {
            throw new System.NotImplementedException();
        }

        public ClsCollege GetId(int id)
        {

            var g=db.clsColleges.Where(x => x.Id == id);
            return g.FirstOrDefault();
            

        }

        public List<ClsCollege> list()
        {

return (db.clsColleges.ToList());

            // return 
            // db.clsColleges.GetType().to;

        }

        public ClsCollege SearchData(string name)
        {
            throw new System.NotImplementedException();
        }

        public void Update(ClsCollege table)
        {
            throw new System.NotImplementedException();
        }
    }
}
