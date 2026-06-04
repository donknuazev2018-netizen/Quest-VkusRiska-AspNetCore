using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Collections.Generic;

namespace ВАШ_ПРОЕКТ.Pages
{
    // Модель одного отзыва
    public class Review
    {
        public string Name { get; set; }
        public int Rating { get; set; }
        public string Comment { get; set; }
        public string Date { get; set; }
    }

    public class IndexModel : PageModel
    {
        // Калькулятор стоимости
        [BindProperty(SupportsGet = true)]
        public int PlayersCount { get; set; } = 4;
        public int TotalPrice { get; set; }

        // Свойства для новой формы отзыва
        [BindProperty]
        public string NewName { get; set; }
        [BindProperty]
        public int NewRating { get; set; }
        [BindProperty]
        public string NewComment { get; set; }

        // Статический список отзывов, чтобы они сохранялись при перезагрузке страницы
        public static List<Review> ReviewsList { get; set; } = new List<Review>
        {
            new Review { Name = "Марк К.", Rating = 5, Comment = "Это было невероятно! Локация в 600 метров поражает. Актеры отыграли на 10/10, доктор Адам довел до мурашек.", Date = "25.05.2026" },
            new Review { Name = "Елена В.", Rating = 4, Comment = "Выбрали режим тактильного контакта. Было жутко, динамика сумасшедшая, еле выбрались из лабиринта!", Date = "18.05.2026" }
        };

        public void OnGet()
        {
            // Расчет стоимости квеста
            if (PlayersCount <= 4) TotalPrice = 11200;
            else TotalPrice = 11200 + (PlayersCount - 4) * 2800;
        }

        // Этот метод срабатывает, когда пользователь отправляет отзыв (POST-запрос)
        public IActionResult OnPostReview()
        {
            if (!string.IsNullOrEmpty(NewName) && !string.IsNullOrEmpty(NewComment))
            {
                // Добавляем новый отзыв в начало списка
                ReviewsList.Insert(0, new Review
                {
                    Name = NewName,
                    Rating = NewRating == 0 ? 5 : NewRating, // Если оценка не выбрана, ставим 5
                    Comment = NewComment,
                    Date = System.DateTime.Now.ToString("dd.MM.yyyy")
                });
            }

            // Перенаправляем пользователя на Get-метод, чтобы сбросить форму и избежать дублирования при обновлении F5
            return RedirectToPage(new { PlayersCount = this.PlayersCount });
        }
    }
}
[BindProperty] public string SelectedPhobia { get; set; }