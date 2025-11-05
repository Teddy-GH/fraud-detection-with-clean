using FraudDetection.Core.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace FraudDetectionAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FraudDetectionController : ControllerBase
    {
        private readonly IRuleEngine _ruleEngine;
        public FraudDetectionController(IRuleEngine ruleEngine)
        {
            _ruleEngine = ruleEngine;
        }


    }
}
