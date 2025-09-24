using BookApi.Models;
namespace BookApi.Services

{
    public class BookService
{
    private readonly List<Book> _books = new()
    {
        new Book {Id=1, Title ="The Habbit", Author = "J.R.R", Year = 1937},
        new Book {Id=2, Title ="1984", Author = "George Orwell", Year = 1949},
        new Book {Id=3, Title ="To Kill a Mockingbird", Author = "Harper Lee", Year = 1960}

    };

    public List<Book> GetAll()
    {
        return _books;
    }

    public Book? GetById(int id)
    {
        foreach (var book in _books)
        {
            if (book.Id == id)
            {
                return book;
            }
            
        }
            return null;
        }

    public void Add(Book book)
    {
        int MaxId = 0;
        foreach (var b in _books)
        {
            if (b.Id > MaxId)
            {
                MaxId = b.Id;
            }
            book.Id = MaxId + 1;
            _books.Add(book);
        }

    }

    public bool Update(int id, Book UpdatedBook)
    {
        var book = GetById(id);
        if (book == null) return false;

        book.Title = UpdatedBook.Title;
        book.Author = UpdatedBook.Author;
        book.Year = UpdatedBook.Year;
        return true;

    }

    public bool Delete(int id)
    {
        var book = GetById(id);
        if (book == null) return false;
        _books.Remove(book);
            return true;
    }

} 
}
