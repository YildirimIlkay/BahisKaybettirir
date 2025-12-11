using Microsoft.AspNetCore.Mvc;
using BahisKaybettirir.Models;
using BahisKaybettirir.Services;

namespace BahisKaybettirir.Controllers
{
    public class BetController : Controller
    {
        BetService _service = new BetService();
        static double Balance = 0;

        public ActionResult Index()
        {
            BetService service = new BetService();

            var mainBets = new List<GameResult>
    {
        new GameResult { Name = "Ev Sahibi Kazanır", Odds = 1.85 },
        new GameResult { Name = "Beraberlik", Odds = 2.46 },
        new GameResult { Name = "Deplasman Kazanır", Odds = 2.17 }
    };

            var goalBets = new List<GameResult>
    {
        new GameResult { Name = "Alt", Odds = 1.50 },
        new GameResult { Name = "Üst", Odds = 1.63 },
        new GameResult { Name = "Karşılıklı Gol Var", Odds = 1.43 },
        new GameResult { Name = "Karşılıklı Gol Yok", Odds = 1.47 }
    };

            var totalGoals = new List<GameResult>
    {
        new GameResult { Name = "Toplam Gol 0", Odds = 7.32 },
        new GameResult { Name = "Toplam Gol 1", Odds = 3.65 },
        new GameResult { Name = "Toplam Gol 2", Odds = 2.90 },
        new GameResult { Name = "Toplam Gol 3", Odds = 3.38 },
        new GameResult { Name = "Toplam Gol 4", Odds = 4.41 },
        new GameResult { Name = "Toplam Gol 5", Odds = 9.10 },
        new GameResult { Name = "Toplam Gol 6", Odds = 19.74 }
    };

            var scoreBets = service.GenerateScoreOdds(); // 0-0, 1-0, 0-1...

            ViewBag.MainBets = mainBets;
            ViewBag.GoalBets = goalBets;
            ViewBag.TotalGoals = totalGoals;
            ViewBag.ScoreBets = scoreBets;

            ViewBag.Balance = Balance;
            return View();
        }

        // -----------------------------------------
        // PLAY (Form post)
        // -----------------------------------------
        [HttpPost]
        public ActionResult ResetBalance()
        {
            Balance = 0;
            return RedirectToAction("Index");
        }

       
        [HttpPost]
        public ActionResult Play(string SelectedResult, double Odds, int Multiplier)
        {
            if (SelectedResult == null)
            {
                return View("Error");
                //return Content("Lütfen bir seçenek seç.");
            }

            var betAmount = Multiplier;
            Balance -= betAmount;

            var match = _service.Play();
            bool win = false;

            // Maç Sonucu
            if (SelectedResult == "Ev Sahibi Kazanır" ||
                SelectedResult == "Beraberlik" ||
                SelectedResult == "Deplasman Kazanır")
            {
                win = _service.DidUserWin(SelectedResult, match.ResultName);
            }

            // Alt / Üst
            else if (SelectedResult == "Alt" || SelectedResult == "Üst")
            {
                win = _service.DidUserWin(SelectedResult, match.GoalResultName);
            }

            // Karşılıklı Gol
            else if (SelectedResult == "Karşılıklı Gol Var" ||
                     SelectedResult == "Karşılıklı Gol Yok")
            {
                win = _service.DidUserWin(SelectedResult, match.KGGoalResultName);
            }

            // Skor
            else if (SelectedResult == $"{match.Home}-{match.Away}")
            {
                win = true;
            }
            else if (SelectedResult == $"Toplam Gol {match.Home+match.Away}")
            {
                win = true;
            }

            if (win)
                Balance += Math.Round( betAmount * Odds);

            ViewBag.Match = match;
            ViewBag.Win = win;
            ViewBag.Balance = Balance;

            return View("Result");
        }

        [HttpPost]
        public ActionResult Play100Times()
        {

            var service = new BetService();

            // Index'teki tüm seçenekleri yeniden üret
            var results = new List<GameResult>();
            results.AddRange(service.GenerateBaseOdds());
            results.AddRange(service.GenerateScoreOdds());
            results.AddRange(service.GenerateTotalGoalsOdds());

            Random rng = new Random();

            for (int i = 0; i < 100; i++)
            {
                // Rastgele bir bahis seç
                var randomPick = results[rng.Next(results.Count)];
                //var randomPick = results.FirstOrDefault(r => r.Name == "6-0");

                // Sonucu üret
                var match = service.Play();

                // Kullanıcı bahsi kazandı mı?
                bool win = service.DidUserWin(randomPick.Name, match.ResultName)
                           || service.DidUserWin(randomPick.Name, match.KGGoalResultName)
                           || service.DidUserWin(randomPick.Name, match.GoalResultName)
                           || service.DidUserWin(randomPick.Name, match.SpesificResultName);

                // Misli sabit 10 TL diyelim
                double stake = 10;

                if (win)
                    Balance += randomPick.Odds * stake;
                else
                    Balance -= stake;
            }

            TempData["Message"] = "100 oyun otomatik oynandı!";
            return RedirectToAction("Index");
        }

    }
}


//public ActionResult Index()
//{
//    List<GameResult> results = new List<GameResult>
//            {
//                new GameResult { Name = "Ev Sahibi Kazanır", Odds = 1.85 },
//                new GameResult { Name = "Beraberlik",     Odds = 2.46 },
//                new GameResult { Name = "Deplasman Kazanır", Odds = 2.17 },
//                new GameResult { Name = "Alt",Odds =1.40},
//                new GameResult { Name = "Üst",Odds =1.53},
//                new GameResult { Name = "Karşılıklı Gol Var",Odds =1.34},
//                new GameResult { Name = "Karşılıklı Gol Yok",Odds =1.61}
//            };

//    ViewBag.Balance = Balance;
//    return View(results);
//}

//[HttpPost]
//public ActionResult Play(string SelectedResult, double Odds, int Multiplier)
//{
//    var betAmount = Multiplier;
//    Balance -= betAmount;

//    var match = _service.Play();
//    bool win = false; // Başlangıçta kayıp olarak varsayılır

//    // Maç Sonucu Bahisleri
//    if (SelectedResult == "Ev Sahibi Kazanır" || SelectedResult == "Beraberlik" || SelectedResult == "Deplasman Kazanır")
//    {
//        // Kullanıcının bahsi (SelectedResult) ile maçın gerçek sonucu (match.ResultName) karşılaştırılır.
//        win = _service.DidUserWin(SelectedResult, match.ResultName);
//    }
//    // Gol/Karşılıklı Gol Bahisleri
//    else if (SelectedResult == "Alt" || SelectedResult == "Üst")
//    {
//        // Kullanıcının bahsi (SelectedResult) ile maçın gerçek gol sonucu (match.GoalResultName) karşılaştırılır.
//        win = _service.DidUserWin(SelectedResult, match.GoalResultName);
//    }
//    else if (SelectedResult == "Karşılıklı Gol Var" || SelectedResult == "Karşılıklı Gol Yok")
//    {
//        win = _service.DidUserWin(SelectedResult, match.KGGoalResultName);

//    }
//    else if (SelectedResult == $"{match.Home}-{match.Away}")
//    {
//        win = _service.DidUserWin(SelectedResult, match.KGGoalResultName);

//    }
//    // Not: Tüm sonuçların listesi GameResult'ta olduğu için, daha gelişmiş
//    // bir çözümde bu ayrımı BetService'e taşımak daha iyi olabilir.
//    // Ancak bu, mevcut kod yapınıza uyarlanmış bir çözümdür.

//    if (win)
//        Balance += betAmount * Odds;

//    ViewBag.Match = match;
//    ViewBag.Win = win;
//    ViewBag.Balance = Balance;

//    return View("Result");
//}
//    }
//}