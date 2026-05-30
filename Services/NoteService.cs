using uchebka1.Models;
using uchebka1.Repositories;

namespace uchebka1.Services
{
    public interface INoteService
    {
        List<Note> GetActive();
        void AddNote(Note note);
        void ToArchive(Guid id);
    }

    public class NoteService : INoteService
    {
        private readonly INoteRepository _repo;

        public NoteService(INoteRepository repo)
        {
            _repo = repo;
        }

        public List<Note> GetActive()
        {
            return _repo.GetAll().Where(x => x.Status == NoteStatus.Active).ToList();
        }

        public void AddNote(Note note)
        {

            if (!string.IsNullOrWhiteSpace(note.Title))
            {
                _repo.Create(note);
            }
        }

        public void ToArchive(Guid id)
        {
            var item = _repo.GetById(id);
            if (item != null)
            {
                item.Status = NoteStatus.Archived;
                _repo.Update(item);
            }
        }
    }
}
