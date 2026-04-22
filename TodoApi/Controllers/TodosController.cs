using Microsoft.AspNetCore.Mvc;
using TodoApi.Models;

namespace TodoApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TodosController : ControllerBase
    {
        private static readonly List<TodoItem> _todos = new()
        {
            new TodoItem { Id = 1, Title = "Learn React", Completed = true },
            new TodoItem { Id = 2, Title = "Master .NET Core", Completed = false }
        };

        // GET: api/todos
        [HttpGet]
        public ActionResult<IEnumerable<TodoItem>> GetTodos()
        {
            return Ok(_todos);
        }

        // POST: api/todos
        [HttpPost]
        public ActionResult<TodoItem> PostTodo(TodoItem todo)
        {
            todo.Id = _todos.Count > 0 ? _todos.Max(t => t.Id) + 1 : 1;
            _todos.Add(todo);
            return CreatedAtAction(nameof(GetTodos), new { id = todo.Id }, todo);
        }

        // PUT: api/todos/{id}
        [HttpPut("{id}")]
        public IActionResult PutTodo(int id, TodoItem todo)
        {
            var existingTodo = _todos.FirstOrDefault(t => t.Id == id);
            if (existingTodo == null)
            {
                return NotFound();
            }

            existingTodo.Title = todo.Title;
            existingTodo.Completed = todo.Completed;

            return NoContent();
        }

        // DELETE: api/todos/{id}
        [HttpDelete("{id}")]
        public IActionResult DeleteTodo(int id)
        {
            var todo = _todos.FirstOrDefault(t => t.Id == id);
            if (todo == null)
            {
                return NotFound();
            }

            _todos.Remove(todo);
            return NoContent();
        }
    }
}
