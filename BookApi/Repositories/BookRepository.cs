using BookApi.Data;
using BookApi.Models;
using Microsoft.EntityFrameworkCore;

namespace BookApi.Repositories;

public class BookRepository : IBookRepository
{
    private readonly AppDbContext _context;

    public BookRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Book>> GetAllAsync()
    {
        try
        {
            return await _context.Books.ToListAsync();
        }
        catch (Exception ex)
        {
            throw new Exception("An error occurred while retrieving books.", ex);
        }
    }

    public async Task<Book?> GetByIdAsync(int id)
    {
        try
        {
            return await _context.Books.FindAsync(id);
        }
        catch (Exception ex)
        {
            throw new Exception($"An error occurred while retrieving the book with id {id}.", ex);
        }
    }

    public async Task<Book> CreateAsync(Book book)
    {
        try
        {
            _context.Books.Add(book);
            await _context.SaveChangesAsync();
            return book;
        }
        catch (Exception ex)
        {
            throw new Exception("An error occurred while creating the book.", ex);
        }
    }

    public async Task<Book?> UpdateAsync(int id, Book book)
    {
        try
        {
            var existing = await _context.Books.FindAsync(id);
            if (existing is null)
                return null;

            existing.Title = book.Title;
            existing.Author = book.Author;
            existing.PublishedYear = book.PublishedYear;
            existing.Genre = book.Genre;

            await _context.SaveChangesAsync();
            return existing;
        }
        catch (Exception ex)
        {
            throw new Exception($"An error occurred while updating the book with id {id}.", ex);
        }
    }

    public async Task<bool> DeleteAsync(int id)
    {
        try
        {
            var book = await _context.Books.FindAsync(id);
            if (book is null)
                return false;

            _context.Books.Remove(book);
            await _context.SaveChangesAsync();
            return true;
        }
        catch (Exception ex)
        {
            throw new Exception($"An error occurred while deleting the book with id {id}.", ex);
        }
    }
}
