// Controllers/AnimalsController.cs
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using LivestockManagement.Api.Data;
using LivestockManagement.Api.Data.Entities; // Используем сущности EF

namespace LivestockManagement.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AnimalsController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public AnimalsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: api/animals
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Animal>>> GetAnimals(
            bool? alive = null,
            bool archived = false,
            int? penId = null,
            int? reproductiveStatusId = null,
            int? healthStatusId = null,
            [FromQuery] string? searchTerm = null) // Для поиска по ID или имени
        {
            var query = _context.Animals.AsQueryable();

            if (alive.HasValue)
            {
                query = query.Where(a => a.IsAlive == alive.Value);
            }

            if (!archived)
            {
                query = query.Where(a => !a.IsArchived);
            }

            if (penId.HasValue)
            {
                query = query.Where(a => a.CurrentPenId == penId.Value);
            }

            if (reproductiveStatusId.HasValue)
            {
                query = query.Where(a => a.ReproductiveStatusId == reproductiveStatusId.Value);
            }

            if (healthStatusId.HasValue)
            {
                query = query.Where(a => a.HealthStatusId == healthStatusId.Value);
            }

            if (!string.IsNullOrEmpty(searchTerm))
            {
                 // Поиск по AnimalId или Name (с учетом регистра)
                query = query.Where(a => a.AnimalId.Contains(searchTerm) || a.Name.Contains(searchTerm));
            }

            var animals = await query
                .Include(a => a.CurrentPen) // Подгружаем связанные данные
                .Include(a => a.ReproductiveStatus)
                .Include(a => a.HealthStatus)
                .Include(a => a.LastSire)
                .Include(a => a.LastPregnancySire)
                .ToListAsync();

            return Ok(animals);
        }

        // GET: api/animals/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Animal>> GetAnimal(int id)
        {
            var animal = await _context.Animals
                .Include(a => a.CurrentPen)
                .Include(a => a.ReproductiveStatus)
                .Include(a => a.HealthStatus)
                .Include(a => a.LastSire)
                .Include(a => a.LastPregnancySire)
                .Include(a => a.Father) // Подгрузим родителей
                .Include(a => a.Mother)
                .FirstOrDefaultAsync(a => a.Id == id && !a.IsArchived); // Скрытые архивные животные не возвращаются

            if (animal == null)
            {
                return NotFound();
            }

            return Ok(animal);
        }

        // POST: api/animals
        [HttpPost]
        public async Task<ActionResult<Animal>> PostAnimal(Animal animal)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            animal.CreatedDate = DateTime.UtcNow;
            animal.UpdatedDate = DateTime.UtcNow;

            _context.Animals.Add(animal);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetAnimal), new { id = animal.Id }, animal);
        }

        // PUT: api/animals/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutAnimal(int id, Animal animal)
        {
            if (id != animal.Id)
            {
                return BadRequest();
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var existingAnimal = await _context.Animals.FindAsync(id);
            if (existingAnimal == null || existingAnimal.IsArchived)
            {
                return NotFound();
            }

            // Обновляем только изменённые свойства, не трогая IsArchived
            animal.UpdatedDate = DateTime.UtcNow;
            animal.IsArchived = existingAnimal.IsArchived; // Сохраняем текущий статус архива

            _context.Entry(existingAnimal).CurrentValues.SetValues(animal);

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!_context.Animals.Any(e => e.Id == id && !e.IsArchived))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            return NoContent();
        }

        // DELETE: api/animals/5 (Mark as archived)
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteAnimal(int id)
        {
            var animal = await _context.Animals.FindAsync(id);
            if (animal == null || animal.IsArchived)
            {
                return NotFound();
            }

            animal.IsArchived = true; // Помечаем как архивное
            animal.UpdatedDate = DateTime.UtcNow;
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool AnimalExists(int id)
        {
            return _context.Animals.Any(e => e.Id == id && !e.IsArchived);
        }
    }
}