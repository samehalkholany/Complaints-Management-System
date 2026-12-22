using System.Collections.Generic;

namespace WebApplication19.Models
{
    public class ClsDeparment
        : ClsAbInfromation
    {

        public int ClsCollegeId { get; set; }

        public ClsCollege ClsCollege { get; set; }
        public List<ClsStudent> ClsStudent
        {
            get; set;
        }

    
    }
}
