using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using WasserweltGraphQLApi.Domain;
using WasserweltGraphQLApi.Domain.Components;

namespace WasserweltGraphQLApi.Infrastructure.DatabaseContexts
{
    public class PostgresDatabaseContext : DbContext
    {
        public DbSet<IPlant> Plants { get; set; }
        public DbSet<ISensorNode> SensorNodes { get; set; }

        public PostgresDatabaseContext(DbContextOptions<PostgresDatabaseContext> options)
            : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
        }
    }
}