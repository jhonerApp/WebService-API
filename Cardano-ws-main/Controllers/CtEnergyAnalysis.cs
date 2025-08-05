
using Microsoft.AspNetCore.Mvc;
using EnergyAnalysis;
using static EnergyAnalysis.EAnalysisDetails;


namespace Cardano_ws_main.Controllers
{

    public class CtEnergyAnalysis : ControllerBase
    {
        ///GetCalculateEnergyAnalysis
        ///
        private readonly EAnalysis _energyAnalysis = new EAnalysis();

        [HttpPost("GetEnergyAnalysis")]
        public IActionResult GetEnergyAnalysis([FromBody] EAnalysisQuery query)
        {

            return Ok(_energyAnalysis.GetCalculateEnergyAnalysis(query));
        }
   
    }
}
