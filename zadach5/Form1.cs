using System;
using System.Windows.Forms;

namespace zadach5
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void ButtonRunTasks_Click(object sender, EventArgs e)
        {
            textBoxOutput.Clear();

            // Перенаправляем вывод консоли в TextBox
            Console.SetOut(new TextBoxWriter(textBoxOutput));

            try
            {
                Console.WriteLine("╔════════════════════════════════════════════════════════════╗");
                Console.WriteLine("║                    ЗАДАЧА 1: КНИГА                         ║");
                Console.WriteLine("╚════════════════════════════════════════════════════════════╝");
                Task1();

                Console.WriteLine("\n╔════════════════════════════════════════════════════════════╗");
                Console.WriteLine("║                   ЗАДАЧА 2: СТУДЕНТ                        ║");
                Console.WriteLine("╚════════════════════════════════════════════════════════════╝");
                Task2();

                Console.WriteLine("\n╔════════════════════════════════════════════════════════════╗");
                Console.WriteLine("║                  ЗАДАЧА 3: АВТОМОБИЛЬ                      ║");
                Console.WriteLine("╚════════════════════════════════════════════════════════════╝");
                Task3();

                Console.WriteLine("\n╔════════════════════════════════════════════════════════════╗");
                Console.WriteLine("║                 ЗАДАЧА 4: ТРЕУГОЛЬНИК                      ║");
                Console.WriteLine("╚════════════════════════════════════════════════════════════╝");
                Task4();

                Console.WriteLine("\n╔════════════════════════════════════════════════════════════╗");
                Console.WriteLine("║                    ЗАДАЧА 5: ТОЧКА                         ║");
                Console.WriteLine("╚════════════════════════════════════════════════════════════╝");
                Task5();

                Console.WriteLine("\n═══════════════════════════════════════════════════════════════");
                Console.WriteLine("Все задачи успешно выполнены!");
                Console.WriteLine("═══════════════════════════════════════════════════════════════");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка: {ex.Message}");
            }
        }

        static void Task1()
        {
            // Создаем три объекта Book
            Book book1 = new Book();
            book1.title = "Война и мир";
            book1.pages = 1200;

            Book book2 = new Book();
            book2.title = "1984";
            book2.pages = 300;

            Book book3 = new Book();
            book3.pages = 500;

            // Выводим информацию о каждой книге
            book1.GetInfo();
            book2.GetInfo();
            book3.GetInfo();
        }

        static void Task2()
        {
            // Создаем студентов с использованием разных конструкторов
            Student student1 = new Student();                    // Конструктор без параметров
            Student student2 = new Student("Мария");            // Конструктор с одним параметром
            Student student3 = new Student("Петр", 20);         // Конструктор с двумя параметрами

            // Выводим информацию о студентах
            student1.PrintInfo();
            student2.PrintInfo();
            student3.PrintInfo();
        }

        static void Task3()
        {
            // Создаем автомобили с помощью инициализаторов объектов
            Car car1 = new Car
            {
                brand = "Toyota",
                model = "Camry",
                year = 2020
            };

            Car car2 = new Car
            {
                brand = "BMW",
                model = "X5",
                year = 2022
            };

            Car car3 = new Car
            {
                brand = "Lada",
                model = "Vesta"
                // Год не указываем, остается значение по умолчанию 2000
            };

            // Выводим информацию об автомобилях
            car1.PrintInfo();
            car2.PrintInfo();
            car3.PrintInfo();
        }

        static void Task4()
        {
            // Создаем два треугольника
            Triangle triangle1 = new Triangle(3, 4, 5);    // Валидный треугольник
            Triangle triangle2 = new Triangle(1, 2, 4);    // Невалидный треугольник

            // Проверяем первый треугольник
            triangle1.PrintSides();
            Console.WriteLine($"Треугольник валидный: {triangle1.IsValid()}");
            Console.WriteLine();

            // Проверяем второй треугольник
            triangle2.PrintSides();
            Console.WriteLine($"Треугольник валидный: {triangle2.IsValid()}");
        }

        static void Task5()
        {
            // Создаем первую точку
            Point point1 = new Point(10, 20);
            Console.WriteLine("Первая точка:");
            point1.PrintInfo();

            // Используем деконструкцию для получения координат
            (int x, int y) = point1;
            Console.WriteLine($"Деконструкция: x = {x}, y = {y}");

            Console.WriteLine();

            // Создаем вторую точку
            Point point2 = new Point(5, 7);
            Console.WriteLine("Вторая точка:");
            point2.PrintInfo();

            // Деконструкция с игнорированием координаты X
            (int _, int y2) = point2;
            Console.WriteLine($"Деконструкция с игнорированием X: Y = {y2}");
        }
    }

    // Вспомогательный класс для перенаправления вывода консоли в TextBox
    public class TextBoxWriter : System.IO.TextWriter
    {
        private TextBox textBox;

        public TextBoxWriter(TextBox textBox)
        {
            this.textBox = textBox;
        }

        public override void Write(char value)
        {
            if (textBox.InvokeRequired)
            {
                textBox.Invoke(new Action(() => textBox.AppendText(value.ToString())));
            }
            else
            {
                textBox.AppendText(value.ToString());
            }
        }

        public override void Write(string value)
        {
            if (textBox.InvokeRequired)
            {
                textBox.Invoke(new Action(() => textBox.AppendText(value)));
            }
            else
            {
                textBox.AppendText(value);
            }
        }

        public override void WriteLine(string value)
        {
            Write(value + Environment.NewLine);
        }

        public override System.Text.Encoding Encoding
        {
            get { return System.Text.Encoding.UTF8; }
        }
    }
}
