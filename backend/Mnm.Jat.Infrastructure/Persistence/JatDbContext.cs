using Microsoft.EntityFrameworkCore;
using Mnm.Jat.Application.Common.Interfaces;
using Mnm.Jat.Domain;
using System;
using System.Collections.Generic;
using System.Text;

namespace Mnm.Jat.Infrastructure.Persistence
{
    public class JatDbContext : DbContext, IJatDbContext
    {
        public JatDbContext(DbContextOptions<JatDbContext> options) : base(options)
        {
        }


        public DbSet<User> Users => Set<User>();

        public DbSet<JobApplication> JobApplications => Set<JobApplication>();
    }
}
