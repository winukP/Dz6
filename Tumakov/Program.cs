using System;
using Enums;

namespace Tumakov
{
    class ShetBank
    {
        private long nomer;
        private decimal balans;
        private Bank shet;
        public long Nomer
        {
            get { return nomer; }
            set { nomer = value; }
        }
        public decimal Balans
        {
            get { return balans; }
            set { balans = value; }
        }
        public Bank Shet
        {
            get { return shet; }
            set { shet = value; }
        }
    }
    class ShetBank1
    {
        private static long nomer1=10000000;
        private long nomerInd;
        private decimal balans1;
        private Bank shet1;
        public long NomerUnik()
        {
            nomerInd = nomer1;
            nomer1++;
            return nomerInd;
        }
        public long Nomer1
        {
            get { return nomerInd; }
        }
        public decimal Balans1
        {
            get { return balans1; }
            set { balans1 = value; }
        }
        public Bank Shet1
        {
            get { return shet1; }
            set { shet1 = value; }
        }
    }
    class ShetBank2
    {
        private static long nomer2 = 10000000;
        private long nomerInd;
        private decimal vziat;
        private decimal vnesti;
        private decimal balans2;
        private Bank shet2;
        
        public decimal Vlojenie()
        {
            Balans2 += vnesti;
            return Balans2;
        }
        public decimal Zabiranie()
        {
            if (vziat>balans2)
            {
                Console.WriteLine("Много хочешь, мало имеешь");
                return balans2;
            }
            else
            {
                Balans2 -= vziat;
                return Balans2;
            }
        }
        public long NomerUnik()
        {
            nomerInd = nomer2;
            nomer2++;
            return nomerInd;
        }
        public long Nomer2
        {
            get { return nomerInd; }
        }
        public decimal Balans2
        {
            get { return balans2; }
            set { balans2 = value; }
        }
        public Bank Shet2
        {
            get { return shet2; }
            set { shet2 = value; }
        }
        public decimal Vnesti
        {
            get { return vnesti; }
            set { vnesti = value; }
        }
        public decimal Vziat
        {
            get { return vziat; }
            set { vziat = value; }
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            //1
            ShetBank shet = new ShetBank
            {
                Nomer = 12345,
                Balans = 123456789,
                Shet = Bank.Tekushet,
            };
            Console.WriteLine(shet.Nomer);
            Console.WriteLine(shet.Balans);
            Console.WriteLine(shet.Shet);
            //2
            ShetBank1 shet1 = new ShetBank1
            {
                Balans1 = 1234567,
                Shet1= Bank.Sberegshet,
            };
            shet1.NomerUnik();
            ShetBank1 shet2 = new ShetBank1
            {
                Balans1 = 8988787,
                Shet1 = Bank.Sberegshet,
            };
            shet2.NomerUnik();
            //первый счет
            Console.WriteLine(shet1.Nomer1);
            Console.WriteLine(shet1.Balans1);
            Console.WriteLine(shet1.Shet1);
            //второй счет
            Console.WriteLine(shet2.Nomer1);
            Console.WriteLine(shet2.Balans1);
            Console.WriteLine(shet2.Shet1);
            //3
            ShetBank2 shet3 = new ShetBank2
            {
                Vziat = 100,
                Vnesti = 200,
                Balans2 = 100,
                Shet2 = Bank.Tekushet,
            };
            shet3.NomerUnik();
            shet3.Vlojenie();
            shet3.Zabiranie();
            Console.WriteLine(shet3.Nomer2);
            Console.WriteLine(shet3.Balans2);
            Console.WriteLine(shet3.Shet2);
        }
    }
}
