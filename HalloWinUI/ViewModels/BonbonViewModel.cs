using HalloWinUI.Data.Models;
using HalloWinUI.Data.Models.EnumPersonnalises;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;
using System.Collections.ObjectModel;



namespace HalloWinUI.ViewModels
{
    public class BonbonViewModel : ValidableViewModel
    {
        private readonly Bonbon _bonbon;


        public BonbonViewModel(Bonbon bonbon)
        { 
            _bonbon = bonbon;

            _errors.Add(nameof(Nom), new ObservableCollection<ValidationResult>());
            _errors.Add(nameof(Quantite), new ObservableCollection<ValidationResult>());

            Validate(Nom, nameof(Nom));
            Validate(Quantite, nameof(Quantite));
        }

        public int Id => _bonbon.Id;

        public int MaisonId => _bonbon.MaisonId;


        [Required(ErrorMessage = "Le nom est requis")]
        [StringLength(50, MinimumLength = 3, ErrorMessage = "Le nom doit etre entre 3 et 50 caracteres")]
        [RegularExpression(@"^[^{}<>\[\]#*@]+$",
            ErrorMessage = "Le nom contient des caractères interdits.")]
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

        [Range(1, 500, ErrorMessage = "La quantite doit etre entre 1 et 500.")]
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
