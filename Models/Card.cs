using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace KanbanApi.Models
{
    public class Card
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Идентификатор списка обязателен")]
        public int ListId { get; set; }

        [Required(ErrorMessage = "Название карточки обязательно")]
        [StringLength(150)]
        public string Title { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        public string Status { get; set; } = "Todo";

        [Required]
        public int Position { get; set; }

        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        [JsonIgnore]
        public List? List { get; set; }
    }
}