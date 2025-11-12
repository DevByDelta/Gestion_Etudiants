using System.Linq;
using Entity;

namespace Repository.Impl
{
    public class EtudiantRepository : IEtudiantRepository
    {
        private readonly List<Etudiant> etudiants = new();

        public void Ajouter(Etudiant etudiant)
        {
            etudiants.Add(etudiant);
        }

        public List<Etudiant> Lister()
        {
            return etudiants;
        }

        public Etudiant? GetById(int id)
        {
            return etudiants.FirstOrDefault(e => e.Id == id);
        }

        public bool Supprimer(int id)
        {
            var e = GetById(id);
            if (e == null) return false;
            etudiants.Remove(e);
            return true;
        }
    }
}
