using HalloWinUI.Data.Models;
using HalloWinUI.Data.Models.EnumPersonnalises;

namespace HalloWinUI.Data
{
    public class DataSeeder
    {
        private readonly HalloWinUIDbContext _context;

        public DataSeeder(HalloWinUIDbContext context)
        {
            _context = context;
        }

        public void Seed()
        {
            // Seulement si les tables sont vides
            if (_context.Enfants.Any() || _context.Maisons.Any() || _context.Bonbons.Any())
            {
                return;
            }

            List<Maison> maisons = new List<Maison>
            {
                new Maison
                {
                    Adresse = "123 Rue des Fantômes",
                    CodePostal = "H2X 1Y7",
                    Ville = "Montréal",
                    EstSignalee = true
                },
                new Maison
                {
                    Adresse = "456 Avenue des Citrouilles",
                    CodePostal = "G1R 2B5",
                    Ville = "Québec",
                    EstSignalee = false
                },
                new Maison
                {
                    Adresse = "789 Boulevard Hanté",
                    CodePostal = "J4H 3M2",
                    Ville = "Longueuil",
                    EstSignalee = false
                },
                new Maison
                {
                    Adresse = "321 Chemin des Sorcières",
                    CodePostal = "H3Z 2Y7",
                    Ville = "Montréal",
                    EstSignalee = false
                }
            };

            _context.Maisons.AddRange(maisons);
            _context.SaveChanges();   // Les maisons ont maintenant leur Id

            List<Enfant> enfants = new List<Enfant>
            {
                new Enfant{ Nom = "Sophie" },
                new Enfant{ Nom = "Lucas" },
                new Enfant{ Nom = "Emma" }
            };

            _context.Enfants.AddRange(enfants);
            _context.SaveChanges();

            // TODO: Seeding des bonbons (au moins 11 bonbons répartis sur 3 maisons, catégories variées)

            List<Bonbon> bonbons = new List<Bonbon>
            {
                new Bonbon { Nom = "KitKat", Quantite = 50, Categorie = CategorieBonbon.Chocolat, MaisonId = maisons[0].Id },
                new Bonbon { Nom = "Skittles", Quantite = 30, Categorie = CategorieBonbon.Sucreries, MaisonId = maisons[0].Id },
                new Bonbon { Nom = "Jolly Rancher", Quantite = 40, Categorie = CategorieBonbon.BonbonsDurs, MaisonId = maisons[0].Id },

                new Bonbon { Nom = "Reese's", Quantite = 25, Categorie = CategorieBonbon.Chocolat, MaisonId = maisons[1].Id },
                new Bonbon { Nom = "Haribo", Quantite = 35, Categorie = CategorieBonbon.Gommes, MaisonId = maisons[1].Id },
                new Bonbon { Nom = "Doritos", Quantite = 15, Categorie = CategorieBonbon.Chips, MaisonId = maisons[1].Id },

                new Bonbon { Nom = "Smarties", Quantite = 45, Categorie = CategorieBonbon.Chocolat, MaisonId = maisons[2].Id },
                new Bonbon { Nom = "Maynards", Quantite = 60, Categorie = CategorieBonbon.Gommes, MaisonId = maisons[2].Id },
                new Bonbon { Nom = "Lays", Quantite = 20, Categorie = CategorieBonbon.Chips, MaisonId = maisons[2].Id },

                new Bonbon { Nom = "Aero", Quantite = 30, Categorie = CategorieBonbon.Chocolat, MaisonId = maisons[3].Id },
                new Bonbon { Nom = "Tic Tac", Quantite = 25, Categorie = CategorieBonbon.BonbonsDurs, MaisonId = maisons[3].Id },
                new Bonbon { Nom = "Starburst", Quantite = 40, Categorie = CategorieBonbon.Sucreries, MaisonId = maisons[3].Id }
            };

            _context.Bonbons.AddRange(bonbons);
            _context.SaveChanges();

            List<Visite> visites = new List<Visite>
            {
                new Visite { Enfant = enfants[0], Maison = maisons[0], DateVisite = DateTime.Now.AddMinutes(-30) },
                new Visite { Enfant = enfants[0], Maison = maisons[1], DateVisite = DateTime.Now.AddMinutes(-20) },
                new Visite { Enfant = enfants[0], Maison = maisons[3], DateVisite = DateTime.Now.AddMinutes(-10) },

                new Visite { Enfant = enfants[1], Maison = maisons[1], DateVisite = DateTime.Now.AddMinutes(-25) },
                new Visite { Enfant = enfants[1], Maison = maisons[2], DateVisite = DateTime.Now.AddMinutes(-5) },

                new Visite { Enfant = enfants[2], Maison = maisons[0], DateVisite = DateTime.Now.AddMinutes(-50) },
                new Visite { Enfant = enfants[2], Maison = maisons[1], DateVisite = DateTime.Now.AddMinutes(-40) },
                new Visite { Enfant = enfants[2], Maison = maisons[2], DateVisite = DateTime.Now.AddMinutes(-30) },
                new Visite { Enfant = enfants[2], Maison = maisons[3], DateVisite = DateTime.Now.AddMinutes(-15) }
            };

            _context.Visites.AddRange(visites);
            _context.SaveChanges();
        }
    }
}
