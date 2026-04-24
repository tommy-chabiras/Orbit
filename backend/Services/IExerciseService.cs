using backend.Models.Dtos.Exercise;
using backend.Models.Entities;

namespace backend.Services
{
	public interface IExerciseService
	{
		Task<List<Exercise>> GetExercises();
		Task<Exercise?> GetExercise(int id);
		Task<Exercise> CreateExercise(CreateExerciseDto dto);
		Task<bool> UpdateExercise(int id, CreateExerciseDto dto);
		Task<bool> DeleteExercise(int id);
		Task UpdateOrder(List<int> orderedIds);
	}
}