using System;
using System.Linq;
using Entity;
using Services;

namespace Views
{
    public class ConsoleView
    {
        private readonly IEtudiantService etudiantService;
        private readonly INoteService noteService;

        public ConsoleView(IEtudiantService etudiantService, INoteService noteService)
        {
            this.etudiantService = etudiantService;
            this.noteService = noteService;
        }

        public void Run()
        {
            while (true)
            {
                Console.WriteLine();
                Console.WriteLine("Que souhaitez-vous faire ?");
                Console.WriteLine("1. Ajouter un étudiant");
                Console.WriteLine("2. Afficher les étudiants");
                Console.WriteLine("3. Ajouter une note à un étudiant");
                Console.WriteLine("4. Afficher les notes d’un étudiant avec l’appréciation");
                Console.WriteLine("5. Supprimer un étudiant");
                Console.WriteLine("6. Afficher le meilleur étudiant");
                Console.WriteLine("7. Afficher la moyenne de la classe");
                Console.WriteLine("8. Quitter");
                Console.Write("Choix: ");

                var choix = Console.ReadLine();
                if (choix == "1")
                {
                    var e = CreateEtudiant();
                    etudiantService.AjouterEtudiant(e.Id, e.Nom, e.Prenom);
                    Console.WriteLine("Étudiant ajouté.");
                }
                else if (choix == "2")
                {
                    var liste = etudiantService.ListerEtudiants();
                    if (liste.Count == 0) Console.WriteLine("Aucun étudiant.");
                    foreach (var e in liste) Console.WriteLine(e.ToString());
                }
                else if (choix == "3")
                {
                    var input = CreateNote();
                    var ok = noteService.AjouterNote(input.etudiantId, input.valeur);
                    Console.WriteLine(ok ? "Note ajoutée." : "Étudiant introuvable.");
                }
                else if (choix == "4")
                {
                    Console.Write("Id de l’étudiant: ");
                    var idStr = Console.ReadLine();
                    if (!int.TryParse(idStr, out var id))
                    {
                        Console.WriteLine("Id invalide.");
                    }
                    else
                    {
                        var etu = etudiantService.GetEtudiantById(id);
                        if (etu == null)
                        {
                            Console.WriteLine("Étudiant introuvable.");
                        }
                        else
                        {
                            var notes = noteService.ListerNotesAvecAppreciation(id);
                            if (notes.Count == 0) Console.WriteLine("Aucune note.");
                            foreach (var item in notes)
                            {
                                Console.WriteLine($"{item.note.Valeur:0.##} - {item.appreciation}");
                            }
                        }
                    }
                }
                else if (choix == "5")
                {
                    Console.Write("Id de l’étudiant à supprimer: ");
                    var idStr = Console.ReadLine();
                    if (!int.TryParse(idStr, out var id))
                    {
                        Console.WriteLine("Id invalide.");
                    }
                    else
                    {
                        var ok = etudiantService.SupprimerEtudiant(id);
                        Console.WriteLine(ok ? "Étudiant supprimé." : "Étudiant introuvable.");
                    }
                }
                else if (choix == "6")
                {
                    var res = noteService.MeilleurEtudiant();
                    if (res.etudiant == null) Console.WriteLine("Aucun résultat.");
                    else Console.WriteLine($"{res.etudiant.Id} - {res.etudiant.Nom} {res.etudiant.Prenom} : {res.moyenne:0.##}");
                }
                else if (choix == "7")
                {
                    var m = noteService.MoyenneClasse();
                    Console.WriteLine($"Moyenne de la classe: {m:0.##}");
                }
                else if (choix == "8")
                {
                    return;
                }
                else
                {
                    Console.WriteLine("Choix invalide.");
                }
            }
        }

        public Etudiant CreateEtudiant()
        {
            Console.Write("Id: ");
            var idStr = Console.ReadLine();
            while (!int.TryParse(idStr, out _))
            {
                Console.Write("Id invalide. Reprendre: ");
                idStr = Console.ReadLine();
            }
            var id = int.Parse(idStr);

            Console.Write("Nom: ");
            var nom = Console.ReadLine() ?? string.Empty;
            while (string.IsNullOrWhiteSpace(nom))
            {
                Console.Write("Nom requis. Reprendre: ");
                nom = Console.ReadLine() ?? string.Empty;
            }

            Console.Write("Prénom: ");
            var prenom = Console.ReadLine() ?? string.Empty;
            while (string.IsNullOrWhiteSpace(prenom))
            {
                Console.Write("Prénom requis. Reprendre: ");
                prenom = Console.ReadLine() ?? string.Empty;
            }

            return new Etudiant { Id = id, Nom = nom, Prenom = prenom };
        }

        public (int etudiantId, decimal valeur) CreateNote()
        {
            Console.Write("Id de l’étudiant: ");
            var idStr = Console.ReadLine();
            while (!int.TryParse(idStr, out _))
            {
                Console.Write("Id invalide. Reprendre: ");
                idStr = Console.ReadLine();
            }
            var etudiantId = int.Parse(idStr);

            Console.Write("Valeur de la note: ");
            var valStr = Console.ReadLine();
            while (!decimal.TryParse(valStr, out _))
            {
                Console.Write("Valeur invalide. Reprendre: ");
                valStr = Console.ReadLine();
            }
            var valeur = decimal.Parse(valStr);

            return (etudiantId, valeur);
        }
    }
}
