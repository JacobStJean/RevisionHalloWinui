using HalloWinUI.Data.Data;
using HalloWinUI.Data.Models;
using HalloWinUI.Data.Models.EnumPersonnalises;
using System;
using System.Collections.Generic;
using System.Text;
using System.Linq;

namespace HalloWinUI.ViewModels.Pages
{
    public class FormulaireBonbonViewModel : BaseViewModel
    {
        private readonly IBonbonDataProvider _bonbonDataProvider;

        private BonbonViewModel _bonbonEdit;

        public BonbonViewModel BonbonEdit
        {
            get => _bonbonEdit;
            set
            {
                if (_bonbonEdit != value)
                {
                    _bonbonEdit = value;
                    RaisePropertyChanged();
                }
            }
        }

        public FormulaireBonbonViewModel(IBonbonDataProvider bonbonDataProvider)
        {
            _bonbonDataProvider = bonbonDataProvider;
            _bonbonEdit = new BonbonViewModel(new Bonbon());
        }

        public List<CategorieBonbon> CategoriesDisponibles { get; } =
        Enum.GetValues(typeof(CategorieBonbon)).Cast<CategorieBonbon>().ToList();

        public bool Enregistrer()
        {
            if (!BonbonEdit.EstValide)
            { 
                return false;
            }
            
            Bonbon bonbon = new Bonbon
            {
                Id = BonbonEdit.Id,
                Nom = BonbonEdit.Nom,
                Quantite = BonbonEdit.Quantite,
                Categorie = BonbonEdit.Categorie,
                MaisonId = BonbonEdit.MaisonId
            };

            if (bonbon.Id == 0)
            {
                _bonbonDataProvider.AjouterBonbon(bonbon);
            }
            else
            {
                _bonbonDataProvider.ModifierBonbon(bonbon);
            }



            return true;    
        }

    }
}
