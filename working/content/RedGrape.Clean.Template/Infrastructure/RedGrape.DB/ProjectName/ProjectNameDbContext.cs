using Microsoft.EntityFrameworkCore;
using RedGrape.DB.ProjectName.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace RedGrape.DB.ProjectName
{
    public class ProjectNameDbContext : DbContext
    {

        public ProjectNameDbContext(DbContextOptions<ProjectNameDbContext> options) : base(options)
        {
        }

        public DbSet<CommonDataEntity> CommonDatas { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
            base.OnModelCreating(modelBuilder);
        }
    }
}
