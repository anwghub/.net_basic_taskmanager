using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using task.Data;


namespace task.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TaskController : ControllerBase
    {
        private readonly AppDbContext _context;

        //constructor
        public TaskController(AppDbContext context)
        {
            _context = context;
        }

        //create
        [HttpPost]
        public async Task<IActionResult> Create(TaskItem task)
        {
            _context.Tasks.Add(task);
            await _context.SaveChangesAsync();
            return Ok(task);
        }

        //GetAll
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var task = await _context.Tasks.ToListAsync();
            return Ok(task);
        }

        //GetById
        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int id)
        {
            var task = await _context.Tasks.FindAsync(id);
            if (task == null)
            {
                return NotFound();
            }
            return Ok(task);
        }

        //update
        [HttpPatch("{id}")]
        public async Task<IActionResult> Update(int id, TaskItem updatedtask)
        {
            var task = await _context.Tasks.FindAsync(id);

            if (task == null)
            {
                return NotFound();
            }
            if (!string.IsNullOrEmpty(updatedtask.Title))
                task.Title = updatedtask.Title;

            if (!string.IsNullOrEmpty(updatedtask.Description))
                task.Description = updatedtask.Description;

            task.IsCompleted = updatedtask.IsCompleted;
            task.DueDate = updatedtask.DueDate;


            await _context.SaveChangesAsync();

            return Ok(task);
        }

        //deleted
        [HttpDelete("{id}")]

        public async Task<IActionResult> Delete(int id)
        {
            var task = await _context.Tasks.FindAsync(id);
            if (task == null)
            {
                return NotFound();
            }
            _context.Tasks.Remove(task);
            await _context.SaveChangesAsync();

            return Ok("Deleted");
        }
    }
}