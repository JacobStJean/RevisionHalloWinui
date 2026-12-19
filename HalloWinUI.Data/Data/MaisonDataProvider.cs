using HalloWinUI.Data.Models;
using HalloWinUI.Data.Models.EnumPersonnalises;


namespace HalloWinUI.Data.Data
{
    public class MaisonDataProvider : IMaisonDataProvider
    {
        private readonly HalloWinUIDbContext _context;


        public MaisonDataProvider(HalloWinUIDbContext context)
        {
            _context = context;
        }

        public Maison? GetMaisonParId(int id)
        {
            return _context.Maisons.Find(id);
        }

        public List<Maison> GetMaisons(FiltreMaisonStatut filtre)
        {
            // TODO: Filtre de maisons fonctionnel

            if (filtre == FiltreMaisonStatut.Signalees)
            {
                return _context.Maisons.Where(m => m.EstSignalee).ToList();
            }
            else if (filtre == FiltreMaisonStatut.NonSignalees)
            {
                return _context.Maisons.Where(m => !m.EstSignalee).ToList();
            }
            else
            {
                return _context.Maisons.ToList();
            }
        }

        public void AjouterMaison(Maison maison)
        {
            _context.Maisons.Add(maison);
            _context.SaveChanges();
        }

        public void ModifierMaison(Maison maison)
        {
            // TODO: Modification d'une maison
            Maison? existante = GetMaisonParId(maison.Id);

            if (existante != null)
            {
                existante.Adresse = maison.Adresse;
                existante.CodePostal = maison.CodePostal;
                existante.Ville = maison.Ville;


                _context.SaveChanges();
            }

        }

        public void SupprimerMaison(int maisonId)
        {
            // TODO: Suppression d'une maison
            Maison? maison = _context.Maisons.Find(maisonId);
            if (maison != null)
            { 
                _context.Maisons.Remove(maison);
                _context.SaveChanges();
            }
        }

        public void MettreAJourSignalement(int maisonId, bool estSignalee)
        {
            // TODO: Mise à jour de EstSignalee dans la base de données
            Maison? maison = _context.Maisons.Find(maisonId);

            if (maison != null)
            {
                maison.EstSignalee = estSignalee;
                _context.SaveChanges();
            }
        }
    }
}
