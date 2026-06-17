using InspectionApi.Data;
using InspectionApi.Models;
using ClosedXML.Excel; // Убедись, что эта директива есть!
using Microsoft.AspNetCore.Mvc;
using System.IO;

namespace InspectionApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ExportController : ControllerBase
    {
        private readonly AppDbContext _db;

        public ExportController(AppDbContext db)
        {
            _db = db;
        }

        [HttpGet("excel")]
        public IActionResult GetExcel()
        {
            using var workbook = new XLWorkbook();
            // workbook.Worksheets.Add возвращает IXLWorksheet, но мы будем работать с workbook для автоподбора
            var worksheet = workbook.Worksheets.Add("Лист1");

            // --- ЗАГОЛОВКИ ---
            var headers = new[]
            {
                 "№", "Дата", "ФИО", "Канал (общий)", "Помещение",
        "Площадь (м²)", "Объем (м³)", "Высота (м)", "Здание", "Этаж", "Тип здания",
        "Город", "Улица", "Дом", "Котел", "Плита",
        "Температура (°C)", "Давление (мм рт.ст.)", "Ветер",
        "Тип канала 1", "Материал 1", "Сечение 1", "Скорость 1", "Па 1",
        "Тип канала 2", "Материал 2", "Сечение 2", "Скорость 2", "Па 2",
        "Тип канала 3", "Материал 3", "Сечение 3", "Скорость 3", "Па 3",
        "Прибор учета", "Номер прибора", "Дата поверки"
            };

            for (int i = 0; i < headers.Length; i++)
            {
                worksheet.Cell(1, i + 1).Value = headers[i];
            }

            worksheet.Row(1).Style.Font.Bold = true;
            worksheet.Row(1).Style.Fill.BackgroundColor = XLColor.LightGray;

            var records = _db.Inspections.ToList();
            int row = 2;

            foreach (var r in records)
            {
                int col = 1;

                // 1. ID (int -> string)
                worksheet.Cell(row, col++).Value = r.Id.ToString();

                // 2. Дата
                worksheet.Cell(row, col++).Value = r.DateValue?.ToString("dd.MM.yyyy") ?? "";

                // 3. Строки
                worksheet.Cell(row, col++).Value = r.FIO ?? "";
                worksheet.Cell(row, col++).Value = r.Kanal ?? "";
                worksheet.Cell(row, col++).Value = r.pomeshchenie ?? "";

                // 4. Числа (double? -> string с форматом)
                worksheet.Cell(row, col++).Value = (r.AreaVent ?? 0).ToString("F2");
                worksheet.Cell(row, col++).Value = (r.Volume ?? 0).ToString("F2");

                // 5. Здание, Этаж (ИСПРАВЛЕНО: r.Zdanie вместо r.zdanie)
                worksheet.Cell(row, col++).Value = r.Zdanie ?? "";
                worksheet.Cell(row, col++).Value = r.Etaj ?? "";

                // 6. Адрес
                worksheet.Cell(row, col++).Value = r.Gorod ?? "";
                worksheet.Cell(row, col++).Value = r.Ulica ?? "";
                worksheet.Cell(row, col++).Value = r.Dom ?? "";

                // 7. Оборудование
                worksheet.Cell(row, col++).Value = r.Kotel ?? "";
                worksheet.Cell(row, col++).Value = r.Plita ?? "";

                worksheet.Cell(row, col++).Value = (r.Visota ?? 0).ToString("F2");
                worksheet.Cell(row, col++).Value = (r.Temperature ?? 0).ToString("F1");
                worksheet.Cell(row, col++).Value = (r.Pressure ?? 0).ToString("F0");
                worksheet.Cell(row, col++).Value = r.WindDirection ?? "";

                // 8. Каналы
                worksheet.Cell(row, col++).Value = MapChannelType(r.channel_type);
                worksheet.Cell(row, col++).Value = r.MatKanala1 ?? "";
                worksheet.Cell(row, col++).Value = r.SechenKanala1 ?? "";
                worksheet.Cell(row, col++).Value = (r.speed ?? 0).ToString("F2");
                worksheet.Cell(row, col++).Value = (r.pa ?? 0).ToString("F1");

                worksheet.Cell(row, col++).Value = MapChannelType(r.ChannelType2);
                worksheet.Cell(row, col++).Value = r.MatKanala2 ?? "";
                worksheet.Cell(row, col++).Value = r.SechenKanala2 ?? "";
                worksheet.Cell(row, col++).Value = (r.speed2 ?? 0).ToString("F2");
                worksheet.Cell(row, col++).Value = (r.pa2 ?? 0).ToString("F1");

                worksheet.Cell(row, col++).Value = MapChannelType(r.ChannelType3);
                worksheet.Cell(row, col++).Value = r.MatKanala3 ?? "";
                worksheet.Cell(row, col++).Value = r.SechenKanala3 ?? "";
                worksheet.Cell(row, col++).Value = (r.speed3 ?? 0).ToString("F2");
                worksheet.Cell(row, col++).Value = (r.pa3 ?? 0).ToString("F1");

                // 9. Приборы
                worksheet.Cell(row, col++).Value = r.Pribor ?? "";
                worksheet.Cell(row, col++).Value = r.Nomer ?? "";
                worksheet.Cell(row, col++).Value = r.DataPoverki?.ToString("dd.MM.yyyy") ?? "";

                row++;
            }

            // ✅ ГЛАВНОЕ ИСПРАВЛЕНИЕ ЗДЕСЬ:
            // Используем workbook.AdjustToContents(), так как у IXLWorksheet нет этого метода
      

            using (var stream = new MemoryStream())
            {
                workbook.SaveAs(stream);
                stream.Position = 0;
                return File(stream, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "Inspections_Export.xlsx");
            }
        }

        private string MapChannelType(string? typeCode)
        {
            if (string.IsNullOrEmpty(typeCode)) return "";

            return typeCode.ToLower() switch
            {
                "smoke" => "Дымовой",
                "vent" => "Вентиляционный",
                _ => typeCode
            };
        }
    }
}