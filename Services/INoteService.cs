using Entity;

namespace Services
{
    public interface INoteService
    {
        bool AjouterNote(int etudiantId, decimal valeur);
        List<Note> ListerNotesEtudiant(int etudiantId);
        List<(Note note, Appreciation appreciation)> ListerNotesAvecAppreciation(int etudiantId);
        (Etudiant? etudiant, decimal moyenne) MeilleurEtudiant();
        decimal MoyenneClasse();
        Appreciation CalculerAppreciation(decimal valeur);
    }
}
