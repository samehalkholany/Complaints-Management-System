using System.Collections.Generic;

namespace WebApplication19.Models
{
    public class ClsCollege:ClsAbInfromation
    {
        public ICollection<ClsDeparment> ClsDeparment
        {
            get; set;
        }
    }
}
