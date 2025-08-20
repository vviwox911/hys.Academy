using HYS.Core.Models;
using HYS.Data.Entities;
using HYS.Data.Entity;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HYS.Data
{
    public class MeetingDbContext : DbContext
    {
        public MeetingDbContext(DbContextOptions<MeetingDbContext> options) : base(options) {}

        public DbSet<UserEntity> Users { get; set; }
        public DbSet<MeetingEntity> Meetings { get; set; }

    }
}
