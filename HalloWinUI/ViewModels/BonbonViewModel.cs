using HalloWinUI.Data.Models;
using HalloWinUI.Data.Models.EnumPersonnalises;
using System;
using System.Collections.Generic;
using System.Text;

namespace HalloWinUI.ViewModels
{
    public class BonbonViewModel : ValidableViewModel
    {
        private readonly Bonbon _bonbon;

        public BonbonViewModel(Bonbon bonbon)
        { 
            _bonbon = bonbon;
        }

        public int Id => _bonbon.Id;

        public int MaisonId => _bonbon.MaisonId;

        public string Nom
        { 
            get => _bonbon.Nom;
            set
            {
                if (_bonbon.Nom != value)
                { 
                    _bonbon.Nom = value;
                    Validate(value);
                    RaisePropertyChanged();
                }
            }
        }

        public int Quantite
        { 
            get => _bonbon.Quantite;
            set
            {
                if (_bonbon.Quantite != value)
                {
                    _bonbon.Quantite = value;
                    Validate(value);
                    RaisePropertyChanged();
                }
            }
        }


        public CategorieBonbon Categorie
        {
            get => _bonbon.Categorie;
            set
            {
                if (_bonbon.Categorie != value)
                {
                    _bonbon.Categorie = value;
                    Validate(value);
                    RaisePropertyChanged();
                }
            }
        }

    }
}
