using NotesAPI.Models;

namespace NotesAPI.Data
{
    public static class NotesRepository
    {
        private static List<Note> notes = new List<Note>();
        private static int nextId = 1;

        public static List<Note> GetAll() => notes;

        public static Note? GetById(int id) => notes.FirstOrDefault(n => n.Id == id);

        public static Note Create(Note note)
        {
            note.Id = nextId++;
            notes.Add(note);
            return note;
        }

        public static bool Update(int id, Note updatedNote)
        {
            var note = GetById(id);
            if (note == null) return false;

            note.Title = updatedNote.Title;
            note.Content = updatedNote.Content;
            return true;
        }

        public static bool Delete(int id)
        {
            var note = GetById(id);
            if (note == null) return false;

            notes.Remove(note);
            return true;
        }
    }
}
