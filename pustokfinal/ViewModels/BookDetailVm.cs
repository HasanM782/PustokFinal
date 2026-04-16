using WebAppPustok.Models;

namespace WebAppPustok.ViewModels
{
    public class BookDetailVm
    {
        public Book Book { get; set; }
        public List<Book> RelatedBooks { get; set; }
    }
}
