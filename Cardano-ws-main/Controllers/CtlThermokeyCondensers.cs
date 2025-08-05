using CtlDialogsCustomers;
using CtlThermokeyCondensers;
using Microsoft.AspNetCore.Mvc;

namespace cardano_ws_main.Controllers
{
    public class CtlThermokeyCondensers : ControllerBase
    {
        private readonly CtlThermokeyCondensersWorkbookIICustomer _ctComputation = new CtlThermokeyCondensersWorkbookIICustomer();

        [HttpPost("GetComputation")]
        public IActionResult GetComputation([FromBody] ComputationQuery query)
        {
            return Ok(_ctComputation.Computation(query));
         
        }

        [HttpPost("GetPerformance")]
        public IActionResult GetPerformance([FromBody] PerformanceQuery query)
        {
            return Ok(_ctComputation.Performance(query));

        }

        [HttpPost("GetAccessories")]
        public IActionResult GetAccessories([FromBody] AccessoriesQuery query)
        {
            return Ok(_ctComputation.Accessories(query));

        }


        [HttpPost("GetAccessoriesPrice")]
        public IActionResult GetAccessoriesPrice([FromBody] AccessoriesPriceQuery query)
        {
            return Ok(_ctComputation.AccessoriesPrice(query));

        }

    }
}
