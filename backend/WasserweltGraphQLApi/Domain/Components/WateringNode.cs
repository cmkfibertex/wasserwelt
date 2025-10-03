using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;

namespace WasserweltGraphQLApi.Domain.Components
{
    public class WateringNode : IGardenComponent 
    {
        public Guid Id { get; set; }

        public Collection<IAutomationNode> AutomationNodes { get; set; } = new Collection<IAutomationNode>();
        public Collection<ISensorNode> SensorNodes { get; set; } = new Collection<ISensorNode>();
    }
}