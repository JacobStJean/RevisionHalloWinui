using HalloWinUI.Data.Models;
using System;
using System.Collections.Generic;
using System.Text;



namespace HalloWinUI.Data.Data
{
    public class BonbonDataProvider : IBonbonDataProvider
    {
        private readonly HalloWinUIDbContext _context;

        public BonbonDataProvider(HalloWinUIDbContext context)
        {
            _context = context;
        }

        public List<Bonbon> GetBonbons(int maisonId)
        {
            return _context.Bonbons
                .Where(b => b.MaisonId == maisonId)
                .ToList();
        }

        public int GetQuantiteTotaleBonbons(int maisonId)
        {
            return _context.Bonbons.Where(b => b.MaisonId == maisonId).Sum(b => b.Quantite);
        }

        public void SupprimerBonbon(int bonbonId)
        {
            Bonbon? bonbon = _context.Bonbons.Find(bonbonId);
            if (bonbon != null)
            {
                _context.Bonbons.Remove(bonbon);
                _context.SaveChanges();
            }
        }

        public void AjouterBonbon(Bonbon bonbon)
        {
            _context.Bonbons.Add(bonbon);
            _context.SaveChanges();
        }

        public void ModifierBonbon(Bonbon bonbon)
        {
            Bonbon? bonbonExistant = _context.Bonbons.Find(bonbon.Id);

            if (bonbonExistant != null)
            {
                bonbonExistant.Nom = bonbon.Nom;
                bonbonExistant.Quantite = bonbon.Quantite;
                bonbonExistant.Categorie = bonbon.Categorie;

                _context.SaveChanges();
            }
        }
    }
}
