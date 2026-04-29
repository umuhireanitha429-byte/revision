using System;
using System.Collections.Generic;

// Base class
class Person
{
    public int Id { get; set; }
    public string Name { get; set; } = "";

}

// Student class
class Student : Person
{
    public int Age { get; set; }
  
}

// Teacher class
class Teacher : Person
{
    public string Subject { get; set; } = "";
}

// Course class
class Course
{
    public int Id { get; set; }
    public string CourseName { get; set; } = "";
}

class SchoolSystem
{
    private List<Student> students = new();
    private List<Teacher> teachers = new();
    private List<Course> courses = new();

    // ---------- STUDENT CRUD ----------

    public void AddStudent()
    {
        Student s = new();

        Console.Write("Student ID: ");
        int.TryParse(Console.ReadLine(), out int id);
        s.Id = id;

        Console.Write("Student Name: ");
        string? name = Console.ReadLine();
        s.Name = name ?? "";

        Console.Write("Student Age: ");
        int.TryParse(Console.ReadLine(), out int age);
        s.Age = age;

        students.Add(s);
        Console.WriteLine("Student Added Successfully\n");
    }

    public void ViewStudents()
    {
        if (students.Count == 0)
        {
            Console.WriteLine("No students found.");
            return;
        }

        foreach (Student s in students)
        {
            Console.WriteLine($"ID:{s.Id} Name:{s.Name} Age:{s.Age} ");
        }
    }

    public void UpdateStudent()
    {
        Console.Write("Enter Student ID: ");
        int.TryParse(Console.ReadLine(), out int id);

        foreach (Student s in students)
        {
            if (s.Id == id)
            {
                Console.Write("New Name: ");
                s.Name = Console.ReadLine() ?? "";

                Console.Write("New Age: ");
                int.TryParse(Console.ReadLine(), out int age);
                s.Age = age;

                Console.WriteLine("Student Updated Successfully");
                return;
            }
        }

        Console.WriteLine("Student not found.");
    }

    public void DeleteStudent()
    {
        Console.Write("Enter Student ID: ");
        int.TryParse(Console.ReadLine(), out int id);

        students.RemoveAll(s => s.Id == id);
        Console.WriteLine("Student Deleted");
    }

    // ---------- TEACHER CRUD ----------

    public void AddTeacher()
    {
        Teacher t = new();

        Console.Write("Teacher ID: ");
        int.TryParse(Console.ReadLine(), out int id);
        t.Id = id;

        Console.Write("Teacher Name: ");
        t.Name = Console.ReadLine() ?? "";

        Console.Write("Subject: ");
        t.Subject = Console.ReadLine() ?? "";

        teachers.Add(t);
        Console.WriteLine("Teacher Added Successfully\n");
    }

    public void ViewTeachers()
    {
        if (teachers.Count == 0)
        {
            Console.WriteLine("No teachers found.");
            return;
        }

        foreach (Teacher t in teachers)
        {
            Console.WriteLine($"ID:{t.Id} Name:{t.Name} Subject:{t.Subject}");
        }
    }

    public void UpdateTeacher()
    {
        Console.Write("Enter Teacher ID: ");
        int.TryParse(Console.ReadLine(), out int id);

        foreach (Teacher t in teachers)
        {
            if (t.Id == id)
            {
                Console.Write("New Name: ");
                t.Name = Console.ReadLine() ?? "";

                Console.Write("New Subject: ");
                t.Subject = Console.ReadLine() ?? "";

                Console.WriteLine("Teacher Updated Successfully");
                return;
            }
        }

        Console.WriteLine("Teacher not found.");
    }

    public void DeleteTeacher()
    {
        Console.Write("Enter Teacher ID: ");
        int.TryParse(Console.ReadLine(), out int id);

        teachers.RemoveAll(t => t.Id == id);
        Console.WriteLine("Teacher Deleted");
    }

    // ---------- COURSE CRUD ----------

    public void AddCourse()
    {
        Course c = new();

        Console.Write("Course ID: ");
        int.TryParse(Console.ReadLine(), out int id);
        c.Id = id;

        Console.Write("Course Name: ");
        c.CourseName = Console.ReadLine() ?? "";

        courses.Add(c);
        Console.WriteLine("Course Added Successfully\n");
    }

    public void ViewCourses()
    {
        if (courses.Count == 0)
        {
            Console.WriteLine("No courses found.");
            return;
        }

        foreach (Course c in courses)
        {
            Console.WriteLine($"ID:{c.Id} Course:{c.CourseName}");
        }
    }

    public void UpdateCourse()
    {
        Console.Write("Enter Course ID: ");
        int.TryParse(Console.ReadLine(), out int id);

        foreach (Course c in courses)
        {
            if (c.Id == id)
            {
                Console.Write("New Course Name: ");
                c.CourseName = Console.ReadLine() ?? "";

                Console.WriteLine("Course Updated Successfully");
                return;
            }
        }

        Console.WriteLine("Course not found.");
    }

    public void DeleteCourse()
    {
        Console.Write("Enter Course ID: ");
        int.TryParse(Console.ReadLine(), out int id);

        courses.RemoveAll(c => c.Id == id);
        Console.WriteLine("Course Deleted");
    }
}

class Program
{
    static void Main()
    {
        SchoolSystem system = new();
        int choice = -1;

        while (choice != 0)
        {
            Console.WriteLine("\n===== SCHOOL MANAGEMENT SYSTEM =====");
            Console.WriteLine("1. Add Student");
            Console.WriteLine("2. View Students");
            Console.WriteLine("3. Update Student");
            Console.WriteLine("4. Delete Student");
            Console.WriteLine("5. Add Teacher");
            Console.WriteLine("6. View Teachers");
            Console.WriteLine("7. Update Teacher");
            Console.WriteLine("8. Delete Teacher");
            Console.WriteLine("9. Add Course");
            Console.WriteLine("10. View Courses");
            Console.WriteLine("11. Update Course");
            Console.WriteLine("12. Delete Course");
            Console.WriteLine("0. Exit");

            Console.Write("Select Option: ");
            int.TryParse(Console.ReadLine(), out choice);

            switch (choice)
            {
                case 1: system.AddStudent(); break;
                case 2: system.ViewStudents(); break;
                case 3: system.UpdateStudent(); break;
                case 4: system.DeleteStudent(); break;
                case 5: system.AddTeacher(); break;
                case 6: system.ViewTeachers(); break;
                case 7: system.UpdateTeacher(); break;
                case 8: system.DeleteTeacher(); break;
                case 9: system.AddCourse(); break;
                case 10: system.ViewCourses(); break;
                case 11: system.UpdateCourse(); break;
                case 12: system.DeleteCourse(); break;
            }
        }
    }
}