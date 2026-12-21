using HalloWinUI.Data;
using HalloWinUI.Data.Data;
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
    public sealed partial class BonbonsMaisonPage : Page
    {
        private readonly HalloWinUIDbContext _context;

        private int _maisonId;

        public BonbonsMaisonViewModel ViewModel { get; }

        public BonbonsMaisonPage()
        {
            _context = new HalloWinUIDbContext();
            ViewModel = new BonbonsMaisonViewModel(new BonbonDataProvider(_context));
            InitializeComponent();
        }

        protected override void OnNavigatedTo(NavigationEventArgs e)
        {
            base.OnNavigatedTo(e);

            if (e.Parameter is int maisonId)
            {
                _maisonId = maisonId;
                ViewModel.ChargerBonbons(maisonId);
            }
        }

        private void btnSupprimerBonbon_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button bouton && bouton.DataContext is BonbonViewModel bonbon)
            {
                ViewModel.SupprimerBonbon(bonbon);
            }
        }

        private void btnAjouterBonbon_Click(object sender, RoutedEventArgs e)
        {
            Frame.Navigate(typeof(FormulaireBonbonPage), _maisonId);
        }

        private void btnModifierBonbon_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button bouton && bouton.DataContext is BonbonViewModel bonbon)
            {
                Frame.Navigate(typeof(FormulaireBonbonPage), bonbon);
            }
        }
    }
}
