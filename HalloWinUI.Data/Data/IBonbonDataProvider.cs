using HalloWinUI.Data.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace HalloWinUI.Data.Data
{
    public interface IBonbonDataProvider
    {
        List<Bonbon> GetBonbons(int maisonId);
    

        int GetQuantiteTotaleBonbons(int maisonId);

        void SupprimerBonbon(int bonbonId);
    }
}
