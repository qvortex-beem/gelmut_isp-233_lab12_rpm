class Student
{
    public string fullName { get; set; }
    public string groupNumber { get; set; }
    public string faculty { get; set; }
    public string specialty { get; set; }
    public double averageGrade { get; set; }

    public Student(string fullName, string groupNumber, string faculty, string specialty, double averageGrade)
    {
        this.fullName = fullName;
        this.groupNumber = groupNumber;
        this.faculty = faculty;
        this.specialty = specialty;
        this.averageGrade = averageGrade;
    }

    public string getString()
    {
        return $"{fullName}, {groupNumber}, {faculty}, {specialty}, Средний балл: {averageGrade}";
    }
}
