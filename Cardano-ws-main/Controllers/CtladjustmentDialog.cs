
using AdjustmentDialogs;
using CtlThermokeyCondensers;
using Microsoft.AspNetCore.Mvc;
using static AdjustmentDialogs.Adjusment;

namespace cardano_ws_main.Controllers
{
    public class CtladjustmentDialog : ControllerBase
    {

      
        private readonly AdjustmentFan _adjustFanDialog = new AdjustmentFan();
        private readonly AdjustmentCapacity _adjustCapacityDialog = new AdjustmentCapacity();

        [HttpPost("GetFanAdjustment")]
        public IActionResult GetFanFlowComputation([FromBody] AdjustQuery query)
        {
            return Ok(_adjustFanDialog.GetFanFlowAdjustment(query));

        }


        [HttpPost("GetCapacityAdjustment")]
        public IActionResult GetCapacityComputation([FromBody] AdjustQuery query)
        {
            return Ok(_adjustCapacityDialog.GetCapacityAdjustment(query));

        }

    }
}
