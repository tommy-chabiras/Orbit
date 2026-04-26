using backend.Models.Dtos.Goal;
using backend.Models.Entities;

namespace backend.Services;

public interface IGoalService
{
    Task<List<Goal>> GetGoals();
    Task<Goal?> GetGoal(int id);
    Task<Goal> CreateGoal(CreateGoalDto dto);
    Task<bool> UpdateGoal(int id, UpdateGoalDto dto);
    Task<bool> DeleteGoal(int id);
    Task<bool> ToggleGoalComplete(int id);

    Task<List<GoalStep>> GetGoalSteps(int goalId);
    Task<GoalStep?> GetGoalStep(int id);
    Task<GoalStep> CreateGoalStep(int goalId, CreateGoalStepDto dto);
    Task<bool> UpdateGoalStep(int id, UpdateGoalStepDto dto);
    Task<bool> DeleteGoalStep(int id);
    Task<bool> ToggleGoalStepComplete(int id);

    Task UpdateGoalOrder(List<int> orderedIds);
    Task UpdateGoalStepOrder(List<int> orderedIds);
}