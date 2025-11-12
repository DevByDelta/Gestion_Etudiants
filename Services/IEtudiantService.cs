using Entity;

namespace Services
{
    public interface IEtudiantService
    {
        void AjouterEtudiant(int id, string nom, string prenom);
        List<Etudiant> ListerEtudiants();
        Etudiant? GetEtudiantById(int id);
        bool SupprimerEtudiant(int id);
    }
}
