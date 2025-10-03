using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace WasserweltGraphQLApi.Domain.Components
{
    public interface IAutomationNode
    {
        public Guid Id { get; }
    }
}