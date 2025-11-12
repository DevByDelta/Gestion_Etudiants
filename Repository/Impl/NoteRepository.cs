using System.Linq;
using Entity;

namespace Repository.Impl
{
    public class NoteRepository : INoteRepository
    {
        private readonly List<Note> notes = new();

        public void Ajouter(Note note)
        {
            notes.Add(note);
        }

        public List<Note> Lister()
        {
            return notes;
        }

        public List<Note> ListerParEtudiant(int etudiantId)
        {
            return notes.Where(n => n.EtudiantId == etudiantId).ToList();
        }

        public bool SupprimerParEtudiant(int etudiantId)
        {
            var count = notes.RemoveAll(n => n.EtudiantId == etudiantId);
            return count > 0;
        }
    }
}
