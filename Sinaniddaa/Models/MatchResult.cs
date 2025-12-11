using BahisKaybettirir.Services;
using System.Text.RegularExpressions;

namespace BahisKaybettirir.Models
{
    public class MatchResult
    {
        public int Home { get; set; }
        public int Away { get; set; }
        public string ResultName { get; set; }
        public string GoalResultName { get; set; }
        public string KGGoalResultName { get; set; }
        public string SpesificResultName
        {
            get; set;
            //BetService.cs e  string SpesificResult = $"{home}-{away}"; komutunu verdim Play() metodu içinde.property yi de verdim.BetController.cs e  else if (SelectedResult == $"{match.Home}-{match.Away}")
            //{
            //    win = _service.DidUserWin(SelectedResult, match.KGGoalResultName);

            //}
            //bu komutu da yazdım diğerleri gibi.Ancak sayfada görünmüyor. Index e bi şey eklemem mi gerekiyor
        }
    }
}
