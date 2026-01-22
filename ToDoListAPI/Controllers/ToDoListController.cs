using Dapper;
using Microsoft.AspNetCore.Mvc;
using ToDoListAPI.Data;
using ToDoListAPI.Models;

namespace ToDoListAPI.Controllers
{


    [ApiController]
    [Route("api/[controller]")]
    public class TodoListController : ControllerBase
    {
        private readonly DapperContext _context;

        public TodoListController(DapperContext context)
        {
            _context = context;
        }

        // 1. GET ALL: api/todolist
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            using var connection = _context.CreateConnection();
            var sql = "SELECT Id, Title, CreationDate, Status FROM todos";
            var todos = await connection.QueryAsync<Todo>(sql);
            return Ok(todos);
        }

        // 2. GET BY ID: api/todolist/5
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            using var connection = _context.CreateConnection();
            var sql = "SELECT * FROM todos WHERE Id = @Id";
            var todo = await connection.QueryFirstOrDefaultAsync<Todo>(sql, new { Id = id });

            if (todo == null) return NotFound();
            return Ok(todo);
        }

        // 3. CREATE: api/todolist
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] Todo todo)
        {
            using var connection = _context.CreateConnection();
            var sql = @"INSERT INTO todos (Title, CreationDate, Status) 
                    VALUES (@Title, @CreationDate, @Status);
                    SELECT LAST_INSERT_ID();"; // MySQL specific to get the new ID

            var id = await connection.ExecuteScalarAsync<int>(sql, todo);
            todo.Id = id;
            return CreatedAtAction(nameof(GetById), new { id = todo.Id }, todo);
        }

        // 4. UPDATE: api/todolist/5
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody]  Todo todo)
        {
            using var connection = _context.CreateConnection();
            var sql = @"UPDATE todos 
                    SET Title = @Title, Status = @Status 
                    WHERE Id = @Id";

            var affectedRows = await connection.ExecuteAsync(sql, new
            {
                todo.Title,
                todo.Status,
                Id = id
            });

            if (affectedRows == 0) return NotFound();
            return NoContent();
        }

        // 5. DELETE: api/todolist/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            using var connection = _context.CreateConnection();
            var sql = "DELETE FROM todos WHERE Id = @Id";
            var affectedRows = await connection.ExecuteAsync(sql, new { Id = id });

            if (affectedRows == 0) return NotFound();
            return Ok(new { message = "Todo deleted successfully" });
        }
    }
}
