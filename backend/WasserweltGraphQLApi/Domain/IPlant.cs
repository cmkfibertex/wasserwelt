using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace WasserweltGraphQLApi.Domain
{
    // Pflanze! Yarr
    public interface IPlant
    {
        public Guid Id { get; }
        public string Name { get; set; }
        public Location? Location { get; set; }
    }
}