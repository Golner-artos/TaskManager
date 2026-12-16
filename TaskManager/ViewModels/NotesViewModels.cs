
using System.ComponentModel.DataAnnotations;
using TaskManager.Models;


namespace TaskManager.ViewModels
{
    public class NoteCreateViewModel
    {
        [Required(ErrorMessage = "Введите заголовок")]
        [StringLength(200, ErrorMessage = "Заголовок не длиннее 200 символов")]
        [Display(Name = "Заголовок")]
        public string Title { get; set; } = string.Empty;

        [StringLength(2000, ErrorMessage = "Текст не длиннее 2000 символов")]
        [Display(Name = "Текст заметки")]
        public string? Content { get; set; }
    }
    public class NotesPageViewModel
    {
        public List<Note> Notes { get; set; } = new();

        public string? Search { get; set; }

        public NoteCreateViewModel NewNote { get; set; } = new();
    }
}
