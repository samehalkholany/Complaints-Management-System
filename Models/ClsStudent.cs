using System.Collections.Generic;

namespace WebApplication19.Models
{
    public class ClsStudent:ClsAbInfromation
    {

        public string Email { get; set; }
        public string Password { get; set; }

        public int ClsDeparmentId { get; set; }


        public ClsDeparment ClsDeparment { get; set; }

        public int ClsLevelId { get; set; }


        public ClsLevel ClsLevel { get; set; }
        public List<ClsComplaint> ClsStClsComplaintudent
        {
            get; set;
        }



    }
}
