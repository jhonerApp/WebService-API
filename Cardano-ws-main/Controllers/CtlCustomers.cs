
using CtlDialogsCustomers;
using DocumentFormat.OpenXml.ExtendedProperties;
using DocumentFormat.OpenXml.Office2010.Excel;
using DocumentFormat.OpenXml.VariantTypes;
using Microsoft.AspNetCore.Mvc;
using Company = Cardano.Database.Company;



namespace cardano_ws_main.Controllers
{
    public class CtlCustomers : ControllerBase
    {
        private readonly ThermokeyCustomer _ctCustomer = new ThermokeyCustomer();


        [HttpPost("InsertCompanyDetails")]
        public IActionResult Create([FromBody] CompanyQuery comp)
        {
            bool value = _ctCustomer.SaveCustomerDetails(comp);

            if (!value)
            {
                return Conflict("Customer data already exists. Only one record is allowed.");
            }

            return Created("Success", comp);
        }

        [HttpGet("GetCompanyDetails")]
        public IActionResult Get()
        {
            // Sample response
            var companyDetails = _ctCustomer.GetCustomerDetails();
            return Ok(companyDetails);
        }

        [HttpPut("UpdateCompanyDetails")]
        public IActionResult UpdateCompanyDetails(Int32 id, [FromBody] CompanyQuery comp)
        {
            var value = _ctCustomer.UpdateCustomerDetails(id, comp);

            if (value == null)
            {
                return Conflict("Customer not exists.");
            }

            return Created("Success", value);
        }

    }
}
