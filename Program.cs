using System;

namespace ConsoleApp1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== BAI TAP LTUDBIM - Nguyen Quoc An (0297668) ===\n");

            // 1. Lop Person
            Console.WriteLine("--- 1. Thong tin mot nguoi ---");
            PrintHeader();
            Person person = new Person("Quoc An", 172, 63, true);
            Console.WriteLine(person);

            // 2. Mang doi tuong Person
            Console.WriteLine("\n--- 2. Danh sach 5 nguoi ---");
            PrintHeader();
            Person[] people =
            {
                new Person("Quoc An", 172, 63, true),
                new Person("Minh Tri", 168, 58, true),
                new Person("Hoang Linh", 158, 50, false),
                new Person("Gia Bao", 176, 70, true),
                new Person("My Duyen", 162, 52, false)
            };
            foreach (Person p in people)
            {
                Console.WriteLine(p);
            }

            // 3. Property Health co kiem tra gia tri
            Console.WriteLine("\n--- 3. Character (MaxHealth = 100) ---");
            Character hero = new Character(100);
            Console.WriteLine("Ban dau: " + hero.Health);
            hero.Health = 200;
            Console.WriteLine("Sau khi gan 200: " + hero.Health);
            hero.Health = -15;
            Console.WriteLine("Sau khi gan -15: " + hero.Health);
            hero.Health = 75;
            Console.WriteLine("Sau khi gan 75: " + hero.Health);

            // 4. Tim so nho nhat trong 3 so
            Console.WriteLine("\n--- 4. Tim so nho nhat trong 3 so ---");
            int a = ReadInt("Nhap a: ");
            int b = ReadInt("Nhap b: ");
            int c = ReadInt("Nhap c: ");
            int min = Math.Min(a, Math.Min(b, c));
            Console.WriteLine("So nho nhat: " + min);
        }

        static void PrintHeader()
        {
            Console.WriteLine(string.Format("{0,-12}{1,-12}{2,-12}{3,-10}",
                "Ho ten", "Chieu cao", "Can nang", "Gioi tinh"));
        }

        static int ReadInt(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                int value;
                if (int.TryParse(Console.ReadLine(), out value))
                {
                    return value;
                }
                Console.WriteLine("Vui long nhap mot so nguyen.");
            }
        }
    }
}
