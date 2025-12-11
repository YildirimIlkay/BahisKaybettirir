namespace BahisKaybettirir.Models
{
    public class GameResult
    {
        public string Name {  get; set; }// kazanan taraf
        public double Odds {  get; set; } // Oran
        public string HomeTeam { get; set; } //Ev 
        public string AwayTeam { get; set; } //Dep
        public Dictionary<string, decimal> ScoreOdds { get; set; } 
        public decimal BTTS_Odds { get; set; }
        public decimal HomeWin_Odds { get; set; }

    }
}
