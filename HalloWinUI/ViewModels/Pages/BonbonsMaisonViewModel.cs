using HalloWinUI.Data.Data;
using HalloWinUI.Data.Models;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;

namespace HalloWinUI.ViewModels.Pages
{
    public class BonbonsMaisonViewModel : BaseViewModel
    {
        private readonly IBonbonDataProvider _bonbonDataProvider;


        public ObservableCollection<BonbonViewModel> Bonbons { get; } = new ObservableCollection<BonbonViewModel>();

        public BonbonsMaisonViewModel(IBonbonDataProvider bonbonDataProvider)
        {
            _bonbonDataProvider = bonbonDataProvider;
        }

        public void ChargerBonbons(int maisonId)
        {
            Bonbons.Clear();
            List<Bonbon> bonbons = _bonbonDataProvider.GetBonbons(maisonId);

            foreach (Bonbon bonbon in bonbons)
            {
                Bonbons.Add(new BonbonViewModel(bonbon));
            }
        }

        public void SupprimerBonbon(BonbonViewModel bonbon)
        {
            _bonbonDataProvider.SupprimerBonbon(bonbon.Id);
            ChargerBonbons(bonbon.MaisonId);
        }

    }
}
