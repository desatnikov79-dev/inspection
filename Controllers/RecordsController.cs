using InspectionApi.Data;
using InspectionApi.Models;
using Microsoft.AspNetCore.Mvc;

namespace InspectionApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class RecordsController : ControllerBase
    {
        private readonly AppDbContext _db;

        public RecordsController(AppDbContext db)
        {
            _db = db;
        }

        [HttpGet]
        public IActionResult GetAll()
        {
            var records = _db.Inspections.ToList();
            return Ok(records);
        }

        // ИСПРАВЛЕНИЕ 1: Добавлен [FromForm]

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] Inspection inspection)
        {
            if (string.IsNullOrWhiteSpace(inspection.FIO))
            {
                return BadRequest(new { message = "ФИО обязательно для заполнения" });
            }

            try

            {
                _db.Inspections.Add(inspection);
                await _db.SaveChangesAsync();

                return Ok(new
                {
                    message = "Запись успешно сохранена!",
                    id = inspection.Id
                });
            }
            catch (Exception ex)
            {
                // ИСПРАВЛЕНИЕ 2: Получаем реальную ошибку из InnerException
                var realError = ex.InnerException?.Message ?? ex.Message;

                // ВАЖНО: Смотри эту строку в терминале VS Code / консоли
                Console.WriteLine($"[SERVER ERROR] {realError}");

                // Теперь в браузере (Network -> Response) ты увидишь реальную причину!
                return StatusCode(500, new
                {
                    message = "Ошибка сервера",
                    details = realError
                });
            }
        }
    }
}