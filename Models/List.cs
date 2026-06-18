using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace KanbanApi.Models
{
    public class List
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Идентификатор доски обязателен")]
        public int BoardId { get; set; }

        [Required(ErrorMessage = "Название колонки обязательно")]
        [StringLength(100)]
        public string Title { get; set; } = string.Empty;

        [Required]
        public int Position { get; set; }

        [JsonIgnore]
        public Board? Board { get; set; }
        public List<Card>? Cards { get; set; }
    }
}