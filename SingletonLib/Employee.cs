namespace SingletonLib
{
    // Співробітник, що працює на ставку
    public class Employee
    {
        public string Name { get; set; }
        public decimal Salary { get; set; }      // посадовий оклад, грн
        public decimal Rate { get; set; }        // ставка (1; 0,5; 0,25 ...)
        public int NormDays { get; set; }        // норма робочих днів
        public int WorkedDays { get; set; }      // відпрацьовано днів

        // Нараховано = оклад * ставка * відпрацьовані дні / норма
        public decimal Accrued()
        {
            return Salary * Rate * WorkedDays / NormDays;
        }

        // До виплати = нараховано - ПДФО 18% - військовий збір 5%
        public decimal NetPay()
        {
            return Accrued() * (1 - 0.18m - 0.05m);
        }

        public override string ToString()
        {
            return string.Format("{0} | оклад {1} | ставка {2} | днів {3}/{4} | нараховано {5:N2} | до виплати {6:N2} грн",
                Name, Salary, Rate, WorkedDays, NormDays, Accrued(), NetPay());
        }
    }
}
