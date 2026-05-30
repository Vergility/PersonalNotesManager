using uchebka1.Models;

namespace uchebka1.Repositories
{
    public interface INoteRepository
    {
        List<Note> GetAll();
        Note GetById(Guid id);
        void Create(Note item);
        void Update(Note item);
        void Remove(Guid id);
    }
}
