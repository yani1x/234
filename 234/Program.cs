using System;

class Student
{
    public string Name { get; set; }
    public int Age { get; set; }
    public double Grade { get; set; }

    public Student(string name, int age, double grade)
    {
        if (age < 0)
            throw new ArgumentException("Age cannot be negative.");
        if (grade < 0 || grade > 100)
            throw new ArgumentException("Grade must be between 0 and 100.");

        Name = name;
        Age = age;
        Grade = grade;
    }

    public override string ToString()
    {
        return $"Student: {Name}, Age: {Age}, Grade: {Grade}";
    }
}

class Teacher
{
    public string Name { get; set; }
    public string Subject { get; set; }
    public int Experience { get; set; }

    public Teacher(string name, string subject, int experience)
    {
        if (experience < 0)
            throw new ArgumentException("Experience cannot be negative.");

        Name = name;
        Subject = subject;
        Experience = experience;
    }

    public override string ToString()
    {
        return $"Teacher: {Name}, Subject: {Subject}, Experience: {Experience} years";
    }
}