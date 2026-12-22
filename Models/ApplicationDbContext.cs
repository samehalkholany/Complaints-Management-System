using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using WebApplication19.Models;

namespace WebApplication19.Models
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {

        }
        public DbSet<ClsCollege> clsColleges { get; set; }

        public DbSet<ClsDeparment> clsDeparments { get; set; }

        public DbSet<ClsStudent> clsStudents { get; set; }

        public DbSet<ClsLevel> clsLevels { get; set; }

        public DbSet<ClsComplaint> clsComplaints { get; set; }
        public DbSet<ClsResponseComplaints> clsResponseComplaintss { get; set; }

        public DbSet<ClsEmplloy> clsEmplloys { get; set; }

        public DbSet<ClsTypeEmplloy> clsTypeEmplloys { get; set; }


    }
}
