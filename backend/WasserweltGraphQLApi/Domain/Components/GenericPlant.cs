using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace WasserweltGraphQLApi.Domain.Components
{
    public class GenericPlant : IPlant
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public Location? Location { get; set; }
         public GenericPlant(string name, Location? location = null)
        {
            Id = Guid.NewGuid();
            Name = name;
            Location = location;
        }
    }
}