using System;
using System.Collections.Generic;

namespace WebApplication19.Models
{
    public class ClsComplaint
    {
        public int Id { get; set; }
        public DateTime DateComplaint { get; set; }
        public string TitleComplaint { get; set; }
        public string DetlisComplaint { get; set; }
        public string TypeComplaint { get; set; }
        public string StiteComplaint { get; set; }



        public string ImageUrl { get; set; }

        public int ClsStudentId { get; set; }


        public ClsStudent ClsStudent { get; set; }
        public List<ClsResponseComplaints> ClsResponseComplaints
        {
            get; set;
        }

    }
}
