
using CtlThermokeyDataIII;
using Microsoft.AspNetCore.Mvc;

namespace cardano_ws_main.Controllers
{
    public class CtlThermokeyDataIII : ControllerBase
    {

        private readonly MicrochannelNewDataBase _ctThermoData= new MicrochannelNewDataBase();

        [HttpGet("GetCondenserModel")]
        public IActionResult GetCondenserModel()
        {
            // Sample response
            var companyDetails = _ctThermoData.GetCondenserModel();
            return Ok(companyDetails);
        }

        [HttpGet("GetCondenserTypes")]
        public IActionResult GetCondenserTypes()
        {
            // Sample response
            var companyDetails = _ctThermoData.GetCondenserTypes();
            return Ok(companyDetails);
        }

        [HttpGet("GetFanConnection")]
        public IActionResult GetFanConnection()
        {
            // Sample response
            var companyDetails = _ctThermoData.GetFanConnection();
            return Ok(companyDetails);
        }


        [HttpGet("GetRefType")]
        public IActionResult GetRefType()
        {
            // Sample response
            var companyDetails = _ctThermoData.GetRefType();
            return Ok(companyDetails);
        }

    }
}
