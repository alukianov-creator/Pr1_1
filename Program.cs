using System;

namespace StudentApp
{
    class Student
    {
        // Закриті поля
        private string name;
        private int age;
        private int course;
        private double rating;

        // Властивості
        public string Name
        {
            get { return name; }
            set { name = value; }
        }

        public int Age
        {
            get { return age; }
            set { age = value; }
        }

        public int Course
        {
            get { return course; }
            set { course = value; }
        }

        public double Rating
        {
            get { return rating; }
            set { rating = value; }
        }

        // Конструктор з параметрами
        public Student(string name, int age, int course, double rating)
        {
            this.name = name;
            this.age = age;
            this.course = course;
            this.rating = rating;
        }

        // Метод редагування даних студента
        public void EditStudent(string newName, int newAge, double newRating)
        {
            this.name = newName;
            this.age = newAge;
            this.rating = newRating;
        }

        // Метод для виводу рейтингу
        public void StudentRating(double rating)
        {
            Console.WriteLine($"Рейтинг студента {name}: {rating}");
        }

        // Метод для визначення ролі
        public string GetRole(int course)
        {
            if (course <= 4)
                return "Бакалавр";
            else
                return "Магістр";
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            // Створення студента
            Student student = new Student("Іван", 20, 3, 85.5);

            // Вивід інформації
            Console.WriteLine($"Ім'я: {student.Name}, Вік: {student.Age}, Курс: {student.Course}, Рейтинг: {student.Rating}");

            // Виклик методів
            student.StudentRating(student.Rating);
            Console.WriteLine($"Роль: {student.GetRole(student.Course)}");

            // Редагування даних
            student.EditStudent("Петро", 22, 90.0);
            Console.WriteLine($"Після редагування: Ім'я: {student.Name}, Вік: {student.Age}, Курс: {student.Course}, Рейтинг: {student.Rating}");
        }
    }
}
