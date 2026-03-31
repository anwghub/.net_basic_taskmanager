using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace task.Data
{
    public class AppDbContext :DbContext
    {
        public DbSet<TaskItem> Tasks { get; set;}
        public AppDbContext(DbContextOptions<AppDbContext>options): base(options)
        {
            
        }
    }
}