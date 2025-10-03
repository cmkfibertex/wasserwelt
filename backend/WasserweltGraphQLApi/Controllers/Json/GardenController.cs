using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;

namespace WasserweltGraphQLApi.Controllers.Json
{
    [ApiController]
    [Route("api/[controller]")]
    public class GardenController : JsonControllerBase
    {
        public GardenController()
        {
        }
    }
}