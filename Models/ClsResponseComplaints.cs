using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebApplication19.Models
{
    public class ClsResponseComplaints
    {


        public int Id { get; set; }
        public string DetilsProcess { get; set; }
        public DateTime DateProcessComplaint { get; set; }


        [ForeignKey("ClsEmplloyId ")]

        public int ClsEmplloyId { get; set; }


        public ClsEmplloy ClsEmplloy { get; set; }



        [ForeignKey("ClsComplaintId ")]

        public int ClsComplaintId { get; set; }


        public ClsComplaint ClsComplaint { get; set; }

    }
}
