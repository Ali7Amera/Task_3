using System;
using System.Collections.Generic;
using System.Linq;

// ======================= Student =======================
class Student
{
    public int StudentId { get; set; }
    public string Name { get; set; }
    public int Age { get; set; }
    public List<Course> Courses { get; set; }

    public Student(int id, string name, int age)
    {
        StudentId = id;
        Name = name;
        Age = age;
        Courses = new List<Course>();
    }

    public bool Enroll(Course course)
    {
        if (Courses.Any(c => c.CourseId == course.CourseId))
            return false;

        Courses.Add(course);
        return true;
    }

    public string PrintDetails()
    {
        string courses = Courses.Count == 0
            ? "No Courses"
            : string.Join(", ", Courses.Select(c => c.Title));

        return $"ID: {StudentId}, Name: {Name}, Age: {Age}, Courses: {courses}";
    }
}

// ======================= Instructor =======================
class Instructor
{
    public int InstructorId { get; set; }
    public string Name { get; set; }
    public string Specialization { get; set; }

    public Instructor(int id, string name, string spec)
    {
        InstructorId = id;
        Name = name;
        Specialization = spec;
    }

    public string PrintDetails()
    {
        return $"ID: {InstructorId}, Name: {Name}, Specialization: {Specialization}";
    }
}

// ======================= Course =======================
class Course
{
    public int CourseId { get; set; }
    public string Title { get; set; }
    public Instructor Instructor { get; set; }

    public Course(int id, string title, Instructor instructor)
    {
        CourseId = id;
        Title = title;
        Instructor = instructor;
    }

    public string PrintDetails()
    {
        return $"ID: {CourseId}, Title: {Title}, Instructor: {Instructor.Name}";
    }
}

// ======================= Student Manager =======================
class SchoolStudentManager
{
    public List<Student> Students { get; set; } = new();
    public List<Course> Courses { get; set; } = new();
    public List<Instructor> Instructors { get; set; } = new();

    public bool AddStudent(Student student)
    {
        if (Students.Any(s => s.StudentId == student.StudentId))
            return false;

        Students.Add(student);
        return true;
    }

    public bool AddInstructor(Instructor instructor)
    {
        if (Instructors.Any(i => i.InstructorId == instructor.InstructorId))
            return false;

        Instructors.Add(instructor);
        return true;
    }

    public bool AddCourse(Course course)
    {
        if (Courses.Any(c => c.CourseId == course.CourseId))
            return false;

        Courses.Add(course);
        return true;
    }

    public Student FindStudent(int id)
        => Students.FirstOrDefault(s => s.StudentId == id);

    public Course FindCourse(int id)
        => Courses.FirstOrDefault(c => c.CourseId == id);

    public Instructor FindInstructor(int id)
        => Instructors.FirstOrDefault(i => i.InstructorId == id);

    public bool EnrollStudentInCourse(int studentId, int courseId)
    {
        Student student = FindStudent(studentId);
        Course course = FindCourse(courseId);

        if (student == null || course == null)
            return false;

        return student.Enroll(course);
    }
}

// ======================= Program =======================
class Program
{
    static void Main()
    {
        SchoolStudentManager manager = new();

        while (true)
        {
            Console.WriteLine("\n===== Student Management System =====");
            Console.WriteLine("1. Add Student");
            Console.WriteLine("2. Add Instructor");
            Console.WriteLine("3. Add Course");
            Console.WriteLine("4. Enroll Student in Course");
            Console.WriteLine("5. Show All Students");
            Console.WriteLine("6. Show All Courses");
            Console.WriteLine("7. Show All Instructors");
            Console.WriteLine("8. Find Student by ID");
            Console.WriteLine("9. Find Course by ID");
            Console.WriteLine("10. Exit");
            Console.Write("Choose: ");

            int choice = int.Parse(Console.ReadLine());

            switch (choice)
            {
                case 1:
                    Console.Write("Student ID: ");
                    int sid = int.Parse(Console.ReadLine());
                    Console.Write("Name: ");
                    string sname = Console.ReadLine();
                    Console.Write("Age: ");
                    int age = int.Parse(Console.ReadLine());
                    Console.WriteLine(manager.AddStudent(new Student(sid, sname, age))
                        ? "Student Added"
                        : "Student Already Exists");
                    break;

                case 2:
                    Console.Write("Instructor ID: ");
                    int iid = int.Parse(Console.ReadLine());
                    Console.Write("Name: ");
                    string iname = Console.ReadLine();
                    Console.Write("Specialization: ");
                    string spec = Console.ReadLine();
                    Console.WriteLine(manager.AddInstructor(new Instructor(iid, iname, spec))
                        ? "Instructor Added"
                        : "Instructor Already Exists");
                    break;

                case 3:
                    Console.Write("Course ID: ");
                    int cid = int.Parse(Console.ReadLine());
                    Console.Write("Title: ");
                    string title = Console.ReadLine();
                    Console.Write("Instructor ID: ");
                    int insId = int.Parse(Console.ReadLine());
                    Instructor inst = manager.FindInstructor(insId);

                    if (inst == null)
                        Console.WriteLine("Instructor Not Found");
                    else
                        Console.WriteLine(manager.AddCourse(new Course(cid, title, inst))
                            ? "Course Added"
                            : "Course Already Exists");
                    break;

                case 4:
                    Console.Write("Student ID: ");
                    int esid = int.Parse(Console.ReadLine());
                    Console.Write("Course ID: ");
                    int ecid = int.Parse(Console.ReadLine());
                    Console.WriteLine(manager.EnrollStudentInCourse(esid, ecid)
                        ? "Enrollment Successful"
                        : "Enrollment Failed");
                    break;

                case 5:
                    manager.Students.ForEach(s => Console.WriteLine(s.PrintDetails()));
                    break;

                case 6:
                    manager.Courses.ForEach(c => Console.WriteLine(c.PrintDetails()));
                    break;

                case 7:
                    manager.Instructors.ForEach(i => Console.WriteLine(i.PrintDetails()));
                    break;

                case 8:
                    Console.Write("Student ID: ");
                    int fsid = int.Parse(Console.ReadLine());
                    Student st = manager.FindStudent(fsid);
                    Console.WriteLine(st != null ? st.PrintDetails() : "Not Found");
                    break;

                case 9:
                    Console.Write("Course ID: ");
                    int fcid = int.Parse(Console.ReadLine());
                    Course co = manager.FindCourse(fcid);
                    Console.WriteLine(co != null ? co.PrintDetails() : "Not Found");
                    break;

                case 10:
                    return;
            }
        }
    }
}
