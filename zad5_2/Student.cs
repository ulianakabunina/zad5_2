using System;
using System.Collections.Generic;
using System.Text;

namespace zad5_2
{
    public class Student
    {
        public string name;
        public int age;

        // 1. Без параметров
        public Student()
        {
            name = "Иван";
            age = 18;
        }

        // 2. С одним параметром (через this)
        public Student(string name) : this(name, 18)
        {
        }

        // 3. С двумя параметрами
        public Student(string name, int age)
        {
            this.name = name;
            this.age = age;
        }

        // Метод вывода
        public string PrintInfo()
        {
            return $"Имя: {name}, Возраст: {age}";
        }
    }
}
