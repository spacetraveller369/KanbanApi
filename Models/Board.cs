using System.ComponentModel.DataAnnotations;

namespace KanbanApi.Models
{
    public class Board
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Название доски обязательно")]
        [StringLength(100)]
        public string Title { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        public List<List>? Lists { get; set; }
    }
}