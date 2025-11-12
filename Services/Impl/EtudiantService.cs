using Entity;
using Repository;

namespace Services.Impl
{
    public class EtudiantService : IEtudiantService
    {
        private readonly IEtudiantRepository _etudiantRepo;
        private readonly INoteRepository _noteRepo;

        public EtudiantService(IEtudiantRepository etudiantRepo, INoteRepository noteRepo)
        {
            _etudiantRepo = etudiantRepo;
            _noteRepo = noteRepo;
        }

        public void AjouterEtudiant(int id, string nom, string prenom)
        {
            var e = new Etudiant { Id = id, Nom = nom, Prenom = prenom };
            _etudiantRepo.Ajouter(e);
        }

        public List<Etudiant> ListerEtudiants()
        {
            return _etudiantRepo.Lister();
        }

        public Etudiant? GetEtudiantById(int id)
        {
            return _etudiantRepo.GetById(id);
        }

        public bool SupprimerEtudiant(int id)
        {
            var ok = _etudiantRepo.Supprimer(id);
            if (ok) _noteRepo.SupprimerParEtudiant(id);
            return ok;
        }
    }
}
