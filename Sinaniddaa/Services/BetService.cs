using BahisKaybettirir.Models;

namespace BahisKaybettirir.Services
{
    public class BetService
    {
        Random _r = new Random();
        private double Factorial(int n)
        {
            if (n == 0 || n == 1) return 1;
            double result = 1;
            for (int i = 2; i <= n; i++)
                result *= i;
            return result;
        }

        private double Poisson(int k, double lambda)
        {
            return Math.Pow(lambda, k) * Math.Exp(-lambda) / Factorial(k);
        }

        private double ConvertProbabilityToOdds(double probability)
        {
            double margin = 1.15; // %15 bookmaker marjı (normal seviye)
            return Math.Round((1 / probability) * margin, 2);
        }
        public List<GameResult> GenerateBaseOdds()
        {
            return new List<GameResult>
    {
        new GameResult { Name = "Ev Sahibi Kazanır", Odds = 1.85 },
        new GameResult { Name = "Beraberlik", Odds = 2.46 },
        new GameResult { Name = "Deplasman Kazanır", Odds = 2.17 },
        new GameResult { Name = "Alt", Odds = 1.40 },
        new GameResult { Name = "Üst", Odds = 1.53 },
        new GameResult { Name = "Karşılıklı Gol Var", Odds = 1.34 },
        new GameResult { Name = "Karşılıklı Gol Yok", Odds = 1.61 }
    };
        }

        public List<GameResult> GenerateScoreOdds()
        {
            double homeAvg = 1.4;  // Ev gol ortalaması
            double awayAvg = 1.2;  // Dep gol ortalaması

            List<GameResult> results = new();

            for (int h = 0; h <= 6; h++)
            {
                for (int a = 0; a <= 6; a++)
                {
                    if (h + a > 6) continue; // oyun limiti

                    double probHome = Poisson(h, homeAvg);
                    double probAway = Poisson(a, awayAvg);
                    double probability = probHome * probAway;

                    double odds = ConvertProbabilityToOdds(probability);

                    results.Add(new GameResult
                    {
                        Name = $"{h}-{a}",
                        Odds = odds
                    });
                }
            }

            return results;
        }
        public List<GameResult> GenerateTotalGoalsOdds()
        {
            List<GameResult> list = new List<GameResult>();

            // Fotoğraftaki gerçek oran eğrisine uygun katsayılar
            double[] curve = { 7.3, 3.65, 3.2, 3.83, 6.1, 19.7, 23.2 };

            for (int total = 0; total <= 6; total++)
            {
                list.Add(new GameResult
                {
                    Name = $"{total} Gol",
                    Odds = curve[total]
                });
            }

            return list;
        }
        public MatchResult Play()
        {
            int home = _r.Next(0, 7);
            int away = _r.Next(0, 7);
            int totalGoals = home + away;
            string TotalGoalResult = $"Toplam Gol {totalGoals}";
            while (home + away > 6)
            {
                home = _r.Next(0, 7);
                away = _r.Next(0, 7);
            }
            string result = home > away ? "Ev Sahibi Kazanır"
                         : home < away ? "Deplasman Kazanır"
                         : "Beraberlik";

            string goalResult = home + away < 3 ? "Alt"
                        : "Üst";


            string KGgoalResult = home > 0 && away > 0 ? "Karşılıklı Gol Var"
                  : "Karşılıklı Gol Yok";

            string SpesificResult = $"{home}-{away}";



            return new MatchResult
            {
                Home = home,
                Away = away,
                ResultName = result,
                GoalResultName = goalResult,
                KGGoalResultName= KGgoalResult,
                SpesificResultName = SpesificResult
            };
        }

        public bool DidUserWin(string userPick, string matchResult)
        {
            return userPick == matchResult;
        }
    }

}

// -----------------------------------------------------
// (0-0'dan 6-6'ya kadar)
// -----------------------------------------------------
//for (int home = 0; home <= 6; home++)
//{
//    for (int away = 0; away <= 6; away++)
//    {
//        if (home + away <= 6)
//        {
//            string name = $"{home}-{away}";

//            // Ters orantılı gerçekçi skor oranı
//            double probability = 1.0 / ((home + away + 1) * 0.6 + 1.0);
//            double odds = Math.Round(1.5 / probability, 2);

//            results.Add(new GameResult
//            {
//                Name = name,
//                Odds = odds
//            });
//        }
//    }
//}


//public List<GameResult> GenerateScoreOdds()
//{
//    List<GameResult> list = new List<GameResult>();

//    double Base = 12.0;

//    for (int home = 0; home <= 6; home++)
//    {
//        for (int away = 0; away <= 6; away++)
//        {
//            if (home + away <= 6)
//            {
//                // Ağırlık hesapları (gol arttıkça oran artar)
//                double homeWeight = 1 + home * 1.4;
//                double awayWeight = 1 + away * 1.3;

//                // Nadir skor çarpanı (toplam gol kübü)
//                double rarityFactor = 1 + Math.Pow(home + away, 3) * 0.18;

//                // Uç skorlar için ekstra çarpan
//                double extremeMultiplier = 1+ Math.Pow(home + away, 2) * 0.12;

//                // Temel oran hesaplama
//                double raw = Base / (homeWeight * awayWeight * rarityFactor);

//                double odds = (1 / raw) * extremeMultiplier / 5;

//                odds = Math.Round(odds, 2);

//                list.Add(new GameResult
//                {
//                    Name = $"{home}-{away}",
//                    Odds = odds
//                });
//            }
//        }
//    }

//    return list;
//}
