using Entity;

namespace Repository
{
    public interface IEtudiantRepository
    {
        void Ajouter(Etudiant etudiant);
        List<Etudiant> Lister();
        Etudiant? GetById(int id);
        bool Supprimer(int id);
    }
}
