using KataChange.Api.Controllers;
using KataChange.Api.Services;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KataChange.Api.Controllers
{
    [ApiController]
    [Route("api/change")]
    public class ChangeControlle : ControllerBase
    {
        [HttpPost]
        public IActionResult MakeChange([FromBody] ChangeRequest req)
        {
            var result = ChangeService.MakeChange(req.Price, req.Paid, req.Denominations);
            if (!result.Success) return BadRequest(result);
            return Ok(result);
        }
    }
    public record ChangeRequest(int Price, int Paid, int[] Denominations);

}