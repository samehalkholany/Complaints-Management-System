using System;

namespace WebApplication19.Models
{
    public class ClsRegisterComplaint
    {


        public int  Id { get; set; }
        public string DetilsProcess { get; set; }
        public DateTime DateProcessComplaint { get; set; }



        public int ClsEmplloyId { get; set; }


        public ClsEmplloy ClsEmplloy { get; set; }


        public int ClsComplaintId { get; set; }


        public ClsComplaint ClsComplaint { get; set; }

    }
}
