using System;

namespace osn_weba_startpril_VkusnyPerekusSystem
{
    // Базовый класс (1-й уровень иерархии)
    public abstract class Tovar
    {
        public string Nazvanie { get; set; }
        public double Cena { get; set; }

        public Tovar(string nazvanie, double cena)
        {
            Nazvanie = nazvanie;
            Cena = cena;
        }

        // Виртуальный метод для переопределения в наследниках
        public virtual double RasschitatStoimost(int kolichestvo)
        {
            return Cena * kolichestvo;
        }
    }

    // Наследник 1 (2-й уровень иерархии)
    public class Eda : Tovar
    {
        public double Ves { get; set; }

        public Eda(string nazvanie, double cena, double ves)
            : base(nazvanie, cena)
        {
            Ves = ves;
        }

        public override double RasschitatStoimost(int kolichestvo)
        {
            double itogo = base.RasschitatStoimost(kolichestvo);

            // Если берут 3 и больше порций, даем скидку 10%
            if (kolichestvo >= 3)
            {
                itogo *= 0.9;
            }
            return itogo;
        }
    }

    // Наследник 2 (2-й уровень иерархии)
    public class Napitok : Tovar
    {
        public double Obyem { get; set; }
        public bool SoLdom { get; set; }

        public Napitok(string nazvanie, double cena, double obyem, bool soLdom)
            : base(nazvanie, cena)
        {
            Obyem = obyem;
            SoLdom = soLdom;
        }

        public override double RasschitatStoimost(int kolichestvo)
        {
            double itogo = base.RasschitatStoimost(kolichestvo);

            // Лед платный, накидываем 15 рублей за каждый стакан
            if (SoLdom)
            {
                itogo += 15 * kolichestvo;
            }
            return itogo;
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Система заказов 'Вкусный перекус' ===");

            Eda shaurma = new Eda("Шаурма классическая", 220.0, 400.0);
            Napitok kola = new Napitok("Кола", 90.0, 0.5, true);

            // Обработка заказа еды
            Console.WriteLine($"\nТовар: {shaurma.Nazvanie} (Цена: {shaurma.Cena} руб.)");
            Console.Write("Введите количество: ");

            if (int.TryParse(Console.ReadLine(), out int kolichestvoEdy) && kolichestvoEdy >= 0)
            {
                double stoimostEdy = shaurma.RasschitatStoimost(kolichestvoEdy);
                Console.WriteLine($"Итого за еду: {stoimostEdy} руб.");
                if (kolichestvoEdy >= 3) Console.WriteLine("(Применена скидка 10%!)");
            }
            else
            {
                Console.WriteLine("Ошибка ввода! Нужно ввести положительное целое число.");
            }

            // Обработка заказа напитков
            Console.WriteLine($"\nТовар: {kola.Nazvanie} со льдом (Цена: {kola.Cena} руб. + 15 руб. за лед)");
            Console.Write("Введите количество: ");

            if (int.TryParse(Console.ReadLine(), out int kolichestvoNapitkov) && kolichestvoNapitkov >= 0)
            {
                double stoimostNapitkov = kola.RasschitatStoimost(kolichestvoNapitkov);
                Console.WriteLine($"Итого за напитки: {stoimostNapitkov} руб.");
            }
            else
            {
                Console.WriteLine("Ошибка ввода! Нужно ввести положительное целое число.");
            }

            Console.WriteLine("\nНажмите любую клавишу для выхода...");
            Console.ReadKey();
        }
    }
}