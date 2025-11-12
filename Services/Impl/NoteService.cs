using System.Linq;
using Entity;
using Repository;

namespace Services.Impl
{
    public class NoteService : INoteService
    {
        private readonly INoteRepository _noteRepo;
        private readonly IEtudiantRepository _etudiantRepo;

        public NoteService(INoteRepository noteRepo, IEtudiantRepository etudiantRepo)
        {
            _noteRepo = noteRepo;
            _etudiantRepo = etudiantRepo;
        }

        public bool AjouterNote(int etudiantId, decimal valeur)
        {
            var e = _etudiantRepo.GetById(etudiantId);
            if (e == null) return false;
            var nextId = _noteRepo.Lister().Select(n => n.Id).DefaultIfEmpty(0).Max() + 1;
            var note = new Note { Id = nextId, EtudiantId = etudiantId, Valeur = valeur };
            _noteRepo.Ajouter(note);
            return true;
        }

        public List<Note> ListerNotesEtudiant(int etudiantId)
        {
            return _noteRepo.ListerParEtudiant(etudiantId);
        }

        public List<(Note note, Appreciation appreciation)> ListerNotesAvecAppreciation(int etudiantId)
        {
            var notes = _noteRepo.ListerParEtudiant(etudiantId);
            return notes.Select(n => (n, CalculerAppreciation(n.Valeur))).ToList();
        }

        public (Etudiant? etudiant, decimal moyenne) MeilleurEtudiant()
        {
            var best = _noteRepo.Lister()
                .GroupBy(n => n.EtudiantId)
                .Select(g => new { EtudiantId = g.Key, Moyenne = g.Average(n => n.Valeur), Count = g.Count() })
                .Where(x => x.Count > 0)
                .OrderByDescending(x => x.Moyenne)
                .FirstOrDefault();
            if (best == null) return (null, 0m);
            var e = _etudiantRepo.GetById(best.EtudiantId);
            return (e, best.Moyenne);
        }

        public decimal MoyenneClasse()
        {
            var all = _noteRepo.Lister();
            if (all.Count == 0) return 0m;
            return all.Average(n => n.Valeur);
        }

        public Appreciation CalculerAppreciation(decimal valeur)
        {
            if (valeur < 10m) return Appreciation.INSUFFISANT;
            if (valeur < 12m) return Appreciation.PASSABLE;
            if (valeur < 14m) return Appreciation.ASSEZ_BIEN;
            if (valeur < 16m) return Appreciation.BIEN;
            if (valeur < 18m) return Appreciation.TRES_BIEN;
            return Appreciation.EXCELLENT;
        }
    }
}
