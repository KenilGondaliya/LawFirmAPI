using System.Collections.Generic;
using System.Threading.Tasks;
using LawFirmAPI.DTOs;

namespace LawFirmAPI.Services.Interfaces
{
    public interface ITaskService
    {
        Task<IEnumerable<TaskListDto>> GetAllTasksAsync(long firmId, string status = null, string priority = null, long? assigneeId = null);
        Task<TaskDetailDto> GetTaskByIdAsync(long id, long firmId);
        Task<TaskDetailDto> CreateTaskAsync(CreateTaskDto createTaskDto, long firmId, long userId);
        Task<TaskDetailDto> UpdateTaskAsync(UpdateTaskDto updateTaskDto, long firmId, long userId);
        Task<bool> DeleteTaskAsync(long id, long firmId);
        Task<TaskDetailDto> UpdateTaskStatusAsync(long id, long statusId, long firmId);
        Task<IEnumerable<TaskListDto>> GetTasksAssignedToMeAsync(long userId, long firmId);
        Task<IEnumerable<TaskListDto>> GetTasksCreatedByMeAsync(long userId, long firmId);
        Task<IEnumerable<TaskListDto>> GetOverdueTasksAsync(long firmId);
        Task<IEnumerable<TaskListDto>> GetTodayTasksAsync(long firmId);
        Task<IEnumerable<TaskListDto>> GetTasksByMatterAsync(long matterId, long firmId);
        Task<IEnumerable<TaskListDto>> GetTasksByContactAsync(long contactId, long firmId);
        Task<TaskStatsDto> GetTaskStatsAsync(long firmId);
        Task<bool> AddAssigneeToTaskAsync(long taskId, long userId, long assignedBy, long firmId);
        Task<bool> RemoveAssigneeFromTaskAsync(long taskId, long userId, long firmId);
        Task<TaskCommentDto> AddCommentToTaskAsync(long taskId, string comment, long userId, long firmId);
        Task<IEnumerable<TaskCommentDto>> GetTaskCommentsAsync(long taskId, long firmId);
    }
}