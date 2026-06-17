using System.ComponentModel.DataAnnotations;

namespace InspectionApi.Models
{
    public class Inspection
    {
        public int Id { get; set; }

        // --- Основные данные ---
        public DateTime? DateValue { get; set; }
        [Required(ErrorMessage = "ФИО обязательно для заполнения")] // <-- ЭТОТ АТРИБУТ ДОЛЖЕН БЫТЬ ЗДЕСЬ
        public string FIO { get; set; }

        public string? CheckType { get; set; }


        // --- Адрес ---
        public string? Gorod { get; set; }
        public string? StreetType { get; set; }
        public string? Ulica { get; set; }
        public string? Dom { get; set; }
        public string? Etaj { get; set; }

        // --- Здание и оборудование ---
        // Убрал дубликат 'zdanie', оставил 'Zdanie'. Если в БД колонка называется 'zdanie' (маленькими), 
        // добавь над свойством: [Column("zdanie")]
        public string? Zdanie { get; set; }
        public string? Kotel { get; set; }
        public string? Plita { get; set; }

        // --- Вентиляция и расчеты (общие) ---
        public string? Kanal { get; set; }
        public string? pomeshchenie { get; set; }
        public double? AreaVent { get; set; }
        public double? Volume { get; set; }

        public double? Temperature { get; set; }
        public double? Pressure { get; set; }
        public string WindDirection { get; set; }
        public double? Visota { get; set; }



        // --- КАНАЛ №1 ---
        public string? channel_type { get; set; }
        public string? MatKanala1 { get; set; }
        public string? SechenKanala1 { get; set; }
        public double? speed { get; set; }
        public double? pa { get; set; }

        // --- КАНАЛ №2 ---
        public string? ChannelType2 { get; set; }
        public string? MatKanala2 { get; set; }
        public string? SechenKanala2 { get; set; }
        public double? speed2 { get; set; }
        public double? pa2 { get; set; }

        // --- КАНАЛ №3 ---
        public string? ChannelType3 { get; set; }
        public string? MatKanala3 { get; set; }
        public string? SechenKanala3 { get; set; }
        public double? speed3 { get; set; }
        public double? pa3 { get; set; }

        // --- Приборы учета ---
        public string? Pribor { get; set; }
        public string? Nomer { get; set; }
        public DateTime? DataPoverki { get; set; }
    }
}