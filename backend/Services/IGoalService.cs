using backend.Models.Dtos.Goal;

namespace backend.Services;

public interface IGoalService
{
    Task<List<GoalResponseDto>> GetGoals();
    Task<GoalResponseDto?> GetGoal(int id);
    Task<GoalResponseDto> CreateGoal(CreateGoalDto dto);
    Task<bool> UpdateGoal(int id, UpdateGoalDto dto);
    Task<bool> DeleteGoal(int id);
    Task<bool> ToggleGoalComplete(int id);
    Task UpdateGoalOrder(List<int> orderedIds);

    Task<List<GoalStepResponseDto>> GetGoalSteps(int goalId);
    Task<GoalStepResponseDto?> GetGoalStep(int goalId, int id);
    Task<GoalStepResponseDto> CreateGoalStep(int goalId, CreateGoalStepDto dto);
    Task<bool> UpdateGoalStep(int goalId, int id, UpdateGoalStepDto dto);
    Task<bool> DeleteGoalStep(int goalId, int id);
    Task<bool> ToggleGoalStepComplete(int goalId, int id);

    Task UpdateGoalStepOrder(int goalId, List<int> orderedIds);
}