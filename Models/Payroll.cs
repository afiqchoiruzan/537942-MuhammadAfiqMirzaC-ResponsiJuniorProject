namespace ResponsiJunproApp.Models
{
    public abstract class DeveloperPayroll
    {
        public decimal Fitur { get; set; }
        public decimal Bug { get; set; }

        protected DeveloperPayroll(decimal fitur, decimal bug)
        {
            if (fitur < 0 || bug < 0)
                throw new ArgumentException("Fitur dan Bug tidak boleh negatif.");

            Fitur = fitur;
            Bug = bug;
        }

        public abstract decimal HitungSkor();
        public abstract decimal HitungGaji();
    }

    public class FreelancerPayroll : DeveloperPayroll
    {
        public FreelancerPayroll(decimal fitur, decimal bug) : base(fitur, bug) { }

        public override decimal HitungSkor()
        {
            if (Fitur == 0)
                return 0;

            decimal skor = 100m * (1m - ((2m * Bug) / (3m * Fitur)));
            if (skor < 0) skor = 0;
            return Math.Round(skor, 2);
        }

        public override decimal HitungGaji()
        {
            decimal skor = HitungSkor();

            if (skor >= 80)
                return Fitur * 500000m;
            else if (skor >= 50)
                return Fitur * 400000m;
            else
                return Fitur * 250000m;
        }
    }

    public class FulltimePayroll : DeveloperPayroll
    {
        private const decimal GajiPokok = 5000000m;

        public FulltimePayroll(decimal fitur, decimal bug) : base(fitur, bug) { }

        public override decimal HitungSkor()
        {
            return Math.Round((10m * Fitur) - (5m * Bug), 2);
        }

        public override decimal HitungGaji()
        {
            decimal bonus = HitungSkor() * 20000m;
            decimal total = GajiPokok + bonus;
            return total < 0 ? 0 : total;
        }
    }
}
