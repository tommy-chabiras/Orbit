


using backend.Models.Dtos.Checklist;
using backend.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace backend.Controllers
{

	[Authorize]
	[ApiController]
	[Route("api/checklist")]
	public class ChecklistController(IChecklistService service) : ControllerBase
	{
		private readonly IChecklistService _service = service;


		[HttpGet]
		public async Task<ActionResult<List<ChecklistEntryResponseDto>>> GetEntries()
		{
			return await _service.GetEntries();
		}

		[HttpGet("{id}")]
		public async Task<ActionResult<ChecklistEntryResponseDto>> GetEntry(int id)
		{
			var entry = await _service.GetEntry(id);
			if (entry == null) return NotFound();

			return entry;
		}

		[HttpPost]
		public async Task<ActionResult<ChecklistEntryResponseDto>> CreateEntry(CreateChecklistEntryDto dto)
		{
			var entry = await _service.CreateEntry(dto);

			return CreatedAtAction(nameof(GetEntry), new { id = entry.Id }, entry);
		}

		[HttpPut("{id}")]
		public async Task<ActionResult> UpdateEntry(int id, UpdateChecklistEntryDto dto)
		{
			var success = await _service.UpdateEntry(id, dto);
			if (!success) return NotFound();

			return NoContent();
		}

		[HttpDelete("{id}")]
		public async Task<IActionResult> DeleteEntry(int id)
		{
			var success = await _service.DeleteEntry(id);
			if (!success) return NotFound();

			return NoContent();
		}

		[HttpPost("{id}/complete")]
		public async Task<IActionResult> LogCompletion(int id)
		{
			var success = await _service.LogCompletion(id);
			if (!success) return BadRequest("Already completed or entry not found");

			return NoContent();
		}

		[HttpDelete("{id}/uncomplete")]
		public async Task<IActionResult> RemoveLastCompletion(int id)
		{
			var success = await _service.RemoveLastCompletion(id);
			if (!success) return BadRequest("No completions found for this period");

			return NoContent();
		}

		[HttpPut("order")]
		public async Task<IActionResult> UpdateOrder([FromBody] List<int> orderedIds)
		{
			await _service.UpdateOrder(orderedIds);
			return NoContent();
		}

		[HttpGet("calendar")]
		public async Task<ActionResult<List<CalendarDayDto>>> GetCalendar([FromQuery] int year, [FromQuery] int month)
		{
			if (year == 0) year = DateTime.UtcNow.Year;

			return await _service.GetCalendar(year);
		}


	}
}