using HalloWinUI.Data;
using HalloWinUI.Data.Data;
using HalloWinUI.Data.Models;
using HalloWinUI.ViewModels;
using HalloWinUI.ViewModels.Pages;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Data;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Navigation;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices.WindowsRuntime;
using Windows.Foundation;
using Windows.Foundation.Collections;

// To learn more about WinUI, the WinUI project structure,
// and more about our project templates, see: http://aka.ms/winui-project-info.

namespace HalloWinUI.Views
{
    /// <summary>
    /// An empty page that can be used on its own or navigated to within a Frame.
    /// </summary>
    public sealed partial class FormulaireBonbonPage : Page
    {

        private readonly HalloWinUIDbContext _context;
        public FormulaireBonbonViewModel ViewModel { get; }

        public FormulaireBonbonPage()
        {
            _context = new HalloWinUIDbContext();
            ViewModel = new FormulaireBonbonViewModel(new BonbonDataProvider(_context));
            InitializeComponent();
        }

        protected override void OnNavigatedTo(NavigationEventArgs e)
        {
            base.OnNavigatedTo(e);

            if (e.Parameter is int maisonId)
            {
                // Ajout
                ViewModel.BonbonEdit = new BonbonViewModel(new Bonbon
                {
                    MaisonId = maisonId
                });
            }
            else if (e.Parameter is BonbonViewModel bonbon)
            {
                // Modification
                ViewModel.BonbonEdit = new BonbonViewModel(new Bonbon
                {
                    Id = bonbon.Id,
                    Nom = bonbon.Nom,
                    Quantite = bonbon.Quantite,
                    Categorie = bonbon.Categorie,
                    MaisonId = bonbon.MaisonId
                });
            }
        }

        private void btnEnregistrer_Click(object sender, RoutedEventArgs e)
        {
            if (ViewModel.Enregistrer())
            {
                Frame.GoBack();
            }
        }


        private void btnAnnuler_Click(object sender, RoutedEventArgs e)
        {
            Frame.GoBack();
        }
    }
}
