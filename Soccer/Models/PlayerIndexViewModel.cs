using Microsoft.AspNetCore.Mvc.Rendering;

namespace Soccer.Models
{
    public class IndexViewModel
    {
        public List<Player> Players { get; set; } = new();

        // параметри фільтрації
        public string? Position { get; set; }
        public int? TeamId { get; set; }

        // для випадаючого списку команд
        public SelectList? TeamList { get; set; } // селектед-ліст - це спеціальний клас, який полегшує роботу з випадаючими списками
        // на відміну від звичайної колекції, він містить додаткову логіку для відстеження вибраного значення, та чудово інтегрується з тег-хелперами
    }
}