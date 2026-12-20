using HalloWinUI.Data.Models;
using System.Collections.ObjectModel;
using System.ComponentModel.DataAnnotations;

namespace HalloWinUI.ViewModels
{
    public class MaisonViewModel : ValidableViewModel
    {
        private readonly Maison _maison;

        public MaisonViewModel(Maison maison)
        {
            _maison = maison;


            _errors.Add(nameof(Adresse), new ObservableCollection<ValidationResult>());
            _errors.Add(nameof(CodePostal), new ObservableCollection<ValidationResult>());
            _errors.Add(nameof(Ville), new ObservableCollection<ValidationResult>());
            // TODO: Validations

            Validate(Adresse, nameof(Adresse));
            Validate(CodePostal, nameof(CodePostal));
            Validate(Ville, nameof(Ville));
        }

        public int Id => _maison.Id;


        [Required(ErrorMessage = "L'adresse est requise")]
        [StringLength(100, MinimumLength = 5, ErrorMessage = "L'adresse doit etre entre 5 et 100 caracteres")]
        public string Adresse
        {
            get => _maison.Adresse;
            set
            {
                if (_maison.Adresse != value)
                {
                    _maison.Adresse = value;
                    Validate(value);
                    RaisePropertyChanged();
                }
            }
        }

        [Required(ErrorMessage = "Le code postal est requis")]
        [RegularExpression(@"(?i)^[A-Z]\d[A-Z] ?\d[A-Z]\d$", ErrorMessage = "Le code postal doit respecter le format québécois")]
        public string CodePostal
        {
            get => _maison.CodePostal;
            set
            {
                if (_maison.CodePostal != value)
                {
                    _maison.CodePostal = value;
                    Validate(value);
                    RaisePropertyChanged();
                }
            }
        }

        [Required(ErrorMessage = "La ville est requise")]
        [StringLength(50, MinimumLength = 2, ErrorMessage = "La ville doit etre entre 2 et 50 caracteres")]
        public string Ville
        {
            get => _maison.Ville;
            set
            {
                if (_maison.Ville != value)
                {
                    _maison.Ville = value;
                    Validate(value);
                    RaisePropertyChanged();
                }
            }
        }

        public bool EstSignalee
        {
            get => _maison.EstSignalee;
            set
            {
                if (_maison.EstSignalee != value)
                {
                    _maison.EstSignalee = value;
                    RaisePropertyChanged();
                    RaisePropertyChanged(nameof(StatutTexte));
                    RaisePropertyChanged(nameof(StatutCouleur));
                }
            }
        }

        // Propriétés calculées

        public string StatutTexte => _maison.EstSignalee ? "Signalée" : "Sécuritaire";

        /// <summary>
        /// Couleurs foncées : contraste d'au moins 4,5:1 sur un fond clair
        /// </summary>
        public string StatutCouleur => _maison.EstSignalee ? "#C42B1C" : "#0F7B0F";

        // TODO: Quantité totale de bonbons de la maison (affichée sur la carte)
        private int _quantiteTotaleBonbons;

        public int QuantiteTotaleBonbons
        {
            get => _quantiteTotaleBonbons;
            set
            {
                if (_quantiteTotaleBonbons != value)
                {
                    _quantiteTotaleBonbons = value;
                    RaisePropertyChanged();
                }
            }
        }
    }
}
