using Microsoft.AspNetCore.Mvc;
using PersonalTaskTracker.Models;
using PersonalTaskTracker.Data;
using Microsoft.EntityFrameworkCore;
using System.Runtime.CompilerServices;
using System.Formats.Asn1;
using PersonalTaskTracker.DTOs;

namespace PersonalTaskTracker.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class TasksController : ControllerBase
    {
        private readonly AppDbContext _context;

        public TasksController(AppDbContext context)
        {
            _context = context;
        }

        // 1. GET ALL TASKS
        [HttpGet]
        public async Task<ActionResult<IEnumerable<TaskResponseDto>>> GetTasks()
        {
            var tasks = await _context.Tasks.ToListAsync();

            var response = tasks.Select(t => new TaskResponseDto
            {
                Id = t.Id,
                Title = t.Title,
                Description = t.Description,
                isCompleted = t.IsCompleted,
                DueDate = t.DueDate

            });
            return Ok(response);
        }



        // 2. GET TASK BY ID
        [HttpGet("{id}")]
        public async Task<ActionResult<TaskResponseDto>> GetTask(int id)
        {
            var task = await _context.Tasks.FindAsync(id);
            if (task == null)
            {
                return NotFound();
            }

            var response = new TaskResponseDto
            {
                Id = task.Id,
                Title = task.Title,
                Description = task.Description,
                isCompleted = task.IsCompleted,
                DueDate = task.DueDate
            };
            return Ok(response);
        }



        [HttpPost]
        public async Task <ActionResult<TaskResponseDto>> CreateTask(CreateTaskDto createTaskDto)
        {
            var taskEntity = new TodoTask
            {
                Title = createTaskDto.Title,
                Description = createTaskDto.Description,
                DueDate = createTaskDto.DueDate,
                IsCompleted = false,
                CreatedAt = DateTime.UtcNow
            };

            _context.Tasks.Add(taskEntity);
            await _context.SaveChangesAsync();

            var responseDto = new TaskResponseDto
            {
                Id = taskEntity.Id,
                Title = taskEntity.Title,
                Description = taskEntity.Description,
                isCompleted = taskEntity.IsCompleted,
                DueDate = taskEntity.DueDate
            };

            return CreatedAtAction(nameof(GetTask), new { id = taskEntity.Id }, responseDto);

        }

        [HttpPut("{id}")]

        public async Task <IActionResult> UpdateTask(int id, TodoTask task)
        {
            if (id != task.Id)
            {
                return BadRequest();
            }
            _context.Entry(task).State = EntityState.Modified;
            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!_context.Tasks.Any(e => e.Id == (id))) return NotFound();
                throw;
             }
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteTaask(int id)
        {
            var task = await _context.Tasks.FindAsync(id);
            if (task == null) return NotFound();

            _context.Tasks.Remove(task);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
           
    }

