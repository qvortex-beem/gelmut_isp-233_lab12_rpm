class Program
{
    public delegate bool StudentPredicate(Student student);

    static Student[] FilterStudents(Student[] students, StudentPredicate predicate)
    {
        var result = new System.Collections.Generic.List<Student>();
        foreach (var student in students)
        {
            if (predicate(student))
            {
                result.Add(student);
            }
        }
        return result.ToArray();
    }

    static void Main(string[] args)
    {
        Student[] students =
        {
                new Student("Иван Иванов", "ФММ-123", "Физико-математический", "Математика", 4.5),
                new Student("Мария Петрова", "ФМФ-131", "Физико-математический", "Физика", 4.0),
                new Student("Алексей Смирнов", "Э-111", "Экономический", "Экономика", 3.8),
                new Student("Ольга Кузнецова", "ЭБ-131", "Экономический", "Бизнес", 4.7),
        };

        StudentPredicate predicate = student =>
            student.faculty == "Физико-математический" && student.averageGrade > 4.0;

        Student[] filteredStudents = FilterStudents(students, predicate);

        Console.WriteLine("Студенты физмат факультета со средним баллом выше 4.0:");
        foreach (var s in filteredStudents)
        {
            Console.WriteLine(s.getString());
        }
    }
}
