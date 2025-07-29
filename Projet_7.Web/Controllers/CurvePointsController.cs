using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Projet_7.Core.DTO;
using Projet_7.Web.Services;

namespace Projet_7.Web.Controllers
{
    [ApiController]
    [Route("[controller]")]
    [Authorize(Roles = "User,Admin")]
    public class CurvePointsController : ControllerBase
    {
        private readonly CurvePointService _curvePointService;

        public CurvePointsController(CurvePointService curvePointService)
        {
            _curvePointService = curvePointService;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<CurvePointDto>>> GetAllCurvePoints()
        {
            var result = await _curvePointService.GetAllAsync();
            if (result.IsFailure)
                return BadRequest(result.Error);
            return Ok(result.Value);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<CurvePointDto>> GetCurvePointById(int id)
        {
            var result = await _curvePointService.GetByIdAsync(id);
            if (result.IsFailure)
                return NotFound(result.Error);
            return Ok(result.Value);
        }

        [HttpPost]
        public async Task<ActionResult<CurvePointDto>> CreateCurvePoint([FromBody] CurvePointDto curvePointDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var result = await _curvePointService.CreateAsync(curvePointDto);
            if (result.IsFailure)
                return BadRequest(result.Error);

            return CreatedAtAction(nameof(GetCurvePointById), new { id = result.Value!.Id }, result.Value);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateCurvePoint(int id, CurvePointDto curvePointDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);
            var result = await _curvePointService.UpdateAsync(id, curvePointDto);
            if (result.IsFailure)
                return NotFound(result.Error);

            return Ok(result.Value);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCurvePoint(int id)
        {
            var result = await _curvePointService.DeleteAsync(id);
            if (result.IsFailure)
                return NotFound(result.Error);
            return NoContent();
        }
    }
}
