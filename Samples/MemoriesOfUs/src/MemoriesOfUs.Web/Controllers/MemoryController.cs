using MemoriesOfUs.Web.Models;
using Microsoft.AspNetCore.Mvc;

namespace MemoriesOfUs.Web.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class MemoryController : ControllerBase
    {
        [HttpGet]
        public IActionResult Get()
        {
            return Ok(memories);
        }

        //Get by id
        [HttpGet("{id}")]
        public IActionResult Get(int id)
        {
            var memory =
                memories.FirstOrDefault(x => x.Id == id);

            if (memory == null)
                return NotFound();

            return Ok(memory);
        }

        [HttpPost]
        public IActionResult Create(Memory memory)
        {
            memories.Add(memory);

            return Ok(memory);
        }

        [HttpPut]
        public IActionResult Update(int id, Memory memory)
        {
            var existingMemory = memories.FirstOrDefault(x => x.Id == id);

            if (existingMemory == null)
                return NotFound();

            memories.Remove(existingMemory);
            memories.Add(memory);

            return Ok(memory);
        }

        [HttpDelete]
        public IActionResult Delete(int id)
        {
            var memory = memories.FirstOrDefault(x => x.Id == id);

            if (memory == null)
                return NotFound();

            memories.Remove(memory);

            return Ok(memory);
        }




        private static List<Memory> memories =
        [
            new Memory
            {
                Id = 1,
                Title = "First Meeting",
                Description = "The day we met ❤️"
            },

            new Memory
            {
                Id = 2,
                Title = "Birthday",
                Description = "Birthday celebration ❤️"
                }
        ];

    }
}
