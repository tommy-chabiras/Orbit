using backend.Models.Dtos.Checklist;

namespace backend.Services;

public interface IChecklistService
{
	Task<List<ChecklistEntryResponseDto>> GetEntries();
	Task<ChecklistEntryResponseDto?> GetEntry(int id);
	Task<ChecklistEntryResponseDto> CreateEntry(CreateChecklistEntryDto dto);
	Task<bool> UpdateEntry(int id, UpdateChecklistEntryDto dto);
	Task<bool> DeleteEntry(int id);
	Task<bool> LogCompletion(int id);
	Task<bool> RemoveLastCompletion(int id);
	Task UpdateOrder(List<int> orderedIds);
	Task<List<CalendarDayDto>> GetCalendar(int year);
}