using Entity;

namespace Repository
{
    public interface INoteRepository
    {
        void Ajouter(Note note);
        List<Note> Lister();
        List<Note> ListerParEtudiant(int etudiantId);
        bool SupprimerParEtudiant(int etudiantId);
    }
}
