using System.Text.Json;
using uchebka1.Models;

namespace uchebka1.Repositories
{
    public class JsonNoteRepository : INoteRepository
    {
        private readonly string _path = "Data/notes.json";

        public List<Note> GetAll()
        {
            if (!File.Exists(_path)) return new List<Note>();
            var json = File.ReadAllText(_path);
            return JsonSerializer.Deserialize<List<Note>>(json) ?? new List<Note>();
        }

        private void Save(List<Note> notes)
        {
            var json = JsonSerializer.Serialize(notes, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(_path, json);
        }

        public void Create(Note item)
        {
            var list = GetAll();
            list.Add(item);
            Save(list);
        }

        public void Update(Note item)
        {
            var list = GetAll();
            var index = list.FindIndex(n => n.Id == item.Id);
            if (index != -1) { list[index] = item; Save(list); }
        }

        public void Remove(Guid id)
        {
            var list = GetAll();
            list.RemoveAll(n => n.Id == id);
            Save(list);
        }

        public Note GetById(Guid id) => GetAll().FirstOrDefault(n => n.Id == id);
    }
}
