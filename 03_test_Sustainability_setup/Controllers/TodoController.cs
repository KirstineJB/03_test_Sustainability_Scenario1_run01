using Microsoft.AspNetCore.Mvc;
using _03_test_Sustainability_setup.Data;

namespace _03_test_Sustainability_setup.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TodoController : ControllerBase
    {
        [HttpGet]
        public IActionResult GetTodos()
        {
            var result = TodoMockData.Tasks
                .Join(TodoMockData.Details,
                    task => task.TodoDetailId,
                    detail => detail.Id,
                    (task, detail) => new
                    {
                        title = task.Title,
                        status = detail.Status,
                        description = detail.Description,
                        deadline = detail.Deadline.ToString("yyyy-MM-dd"),
                        priority = detail.Priority
                    })
                .ToList();

            return Ok(result);
        }
    }
}
