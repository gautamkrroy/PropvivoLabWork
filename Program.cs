
using System;
using System.Collections.Generic;
using System.Linq;

// Global record for Query 5 - Inner Join
public record StudentCourse(string StudentName, string CourseName);

public class StudentServiceApp
{
    static void Main()
    {
        var studentService = new StudentService();

        // Query 1 - Select
        studentService.Names();

        // Query 2 - Where
        studentService.FilterData();

        // Query 3 - OrderByDescending
        studentService.SortByGpa();

        // Query 4 - OrderBy and ThenByDescending
        studentService.SortByDept();

        // Query 5 - Inner Join
        studentService.InnerJoin();

        // Query 6 - SingleOrDefault
        studentService.UniqueIdLookUp();

        // Query 8 - FirstOrDefault
        studentService.SafeSingleTimeRetrival();

        // Query 9 - Pagination
        studentService.Pagination();

        // Query 10 - Any and All
        studentService.CheckingConditions();

        // Query 11 - Aggregations
        studentService.BasicAggrigations();

        // Query 12 - Distinct
        studentService.RemoveDuplicates();

        // Query 13 - GroupBy
        studentService.GroupingData();
    }
}

public class StudentService
{
    // Record for storing student details
    public record Student(
        int Id,
        string Name,
        string Department,
        int Age,
        double GPA
    );

    // Record for storing course enrollment details
    public record CourseEnrollment(int StudentId, string CourseName);

    // Record for storing student summary
    public record StudentSummary(string FullName, bool IsHonors);

    // Record for storing department-wise grouped data
    public record StudentGroupingData(
        string Department,
        int TotalStudents,
        decimal AverageGPA
    );

    // Returns the complete list of students
    public List<Student> GetStudents()
    {
        return new List<Student>
        {
            new(1, "Aarav",  "CS",   20, 8.9),
            new(2, "Priya",  "CS",   21, 9.4),
            new(3, "Rohan",  "ECE",  22, 7.2),
            new(4, "Ananya", "MECH", 20, 8.1),
            new(5, "Vikram", "CS",   23, 6.5),
            new(6, "Neha",   "ECE",  21, 8.9),
            new(7, "Kabir",  "MECH", 22, 7.8)
        };
    }

    // Returns the course enrollment records
    public List<CourseEnrollment> GetCourseEnrollments()
    {
        return new List<CourseEnrollment>
        {
            new(1, "Data Structures"),
            new(1, "Operating Systems"),
            new(2, "AI & ML"),
            new(3, "Digital Circuits"),
            new(6, "Embedded Systems")
        };
    }

    // --------------------------------------------------
    // QUERY 1 - SELECT
    // Goal: Select student names and check honors status.
    // --------------------------------------------------
    public List<StudentSummary> Names()
    {
        var students = GetStudents();

        // Select required information from each student.
        // IsHonors is true if GPA >= 8.5.
        var summaries = students
            .Select(s => new StudentSummary(
                s.Name.ToUpper(),
                s.GPA >= 8.5
            ))
            .ToList();

        Console.WriteLine("\nStudent Names and Honors Status:");

        foreach (var summary in summaries)
        {
            Console.WriteLine(
                $"Full Name: {summary.FullName}, Is Honors: {summary.IsHonors}"
            );
        }

        return summaries;
    }

    // --------------------------------------------------
    // QUERY 2 - WHERE
    // Goal: Filter students belonging to CS department.
    // --------------------------------------------------
    public List<Student> FilterData()
    {
        var students = GetStudents();

        // Where filters students whose department is CS.
        var csStudents = students
            .Where(s => s.Department == "CS")
            .ToList();

        Console.WriteLine("\nFiltered CS Students:");

        foreach (var student in csStudents)
        {
            Console.WriteLine(
                $"Id: {student.Id}, Name: {student.Name}, " +
                $"Department: {student.Department}, Age: {student.Age}, GPA: {student.GPA}"
            );
        }

        return csStudents;
    }

    // --------------------------------------------------
    // QUERY 3 - ORDERBYDESCENDING
    // Goal: Sort students by GPA in descending order.
    // --------------------------------------------------
    public List<Student> SortByGpa()
    {
        var students = GetStudents();

        // Highest GPA appears first.
        var sortedByGPA = students
            .OrderByDescending(s => s.GPA)
            .ToList();

        Console.WriteLine("\nStudents Sorted by GPA (Descending):");

        foreach (var student in sortedByGPA)
        {
            Console.WriteLine(
                $"Id: {student.Id}, Name: {student.Name}, " +
                $"Department: {student.Department}, Age: {student.Age}, GPA: {student.GPA}"
            );
        }

        return sortedByGPA;
    }

    // --------------------------------------------------
    // QUERY 4 - ORDERBY AND THENBYDESCENDING
    // Goal: Sort by department ascending and GPA descending.
    // --------------------------------------------------
    public List<Student> SortByDept()
    {
        var students = GetStudents();

        // First sort departments alphabetically.
        // Within each department, sort GPA from highest to lowest.
        var sortedByDept = students
            .OrderBy(s => s.Department)
            .ThenByDescending(s => s.GPA)
            .ToList();

        Console.WriteLine("\nStudents Sorted by Department and GPA:");

        foreach (var student in sortedByDept)
        {
            Console.WriteLine(
                $"Id: {student.Id}, Name: {student.Name}, " +
                $"Department: {student.Department}, Age: {student.Age}, GPA: {student.GPA}"
            );
        }

        return sortedByDept;
    }

    // --------------------------------------------------
    // QUERY 5 - INNER JOIN
    // Goal: Join students with course enrollments
    // using Student Id and StudentId.
    // --------------------------------------------------
    public List<StudentCourse> InnerJoin()
    {
        var students = GetStudents();
        var enrollments = GetCourseEnrollments();

        // Join matches records where Student.Id equals Enrollment.StudentId.
        // Only matching records from both collections are returned.
        var joinedData = students.Join(
            enrollments,
            student => student.Id,               // Outer key
            enrollment => enrollment.StudentId, // Inner key
            (student, enrollment) => new StudentCourse(
                student.Name,
                enrollment.CourseName
            )
        ).ToList();

        Console.WriteLine("\nStudent Course Details (Inner Join):");

        foreach (var item in joinedData)
        {
            Console.WriteLine(
                $"Student: {item.StudentName}, Course: {item.CourseName}"
            );
        }

        return joinedData;
    }

    // --------------------------------------------------
    // QUERY 6 - SINGLEORDEFAULT
    // Goal: Find a student whose Id is 2.
    // --------------------------------------------------
    public Student? UniqueIdLookUp()
    {
        var students = GetStudents();

        // Returns the matching student if exactly one match exists.
        // Returns null if no matching student exists.
        // Throws InvalidOperationException if multiple matches exist.
        var student = students.SingleOrDefault(s => s.Id == 2);

        Console.WriteLine("\nStudent Lookup by Unique ID:");

        if (student != null)
        {
            Console.WriteLine(
                $"Id: {student.Id}, Name: {student.Name}, " +
                $"Department: {student.Department}, Age: {student.Age}, GPA: {student.GPA}"
            );
        }
        else
        {
            Console.WriteLine("Student not found.");
        }

        return student;
    }


    // --------------------------------------------------
    // QUERY 8 - FIRSTORDEFAULT
    // Goal: Find the first student in CIVIL department safely.
    // --------------------------------------------------
    public Student? SafeSingleTimeRetrival()
    {
        var students = GetStudents();

        // Returns null if no matching student exists.
        // Unlike First(), FirstOrDefault() does not throw
        // an exception when no matching element is found.
        var student = students
            .FirstOrDefault(s => s.Department == "CIVIL");

        Console.WriteLine("\nFirst Student in CIVIL Department:");

        if (student != null)
        {
            Console.WriteLine(
                $"Id: {student.Id}, Name: {student.Name}, " +
                $"Department: {student.Department}, Age: {student.Age}, GPA: {student.GPA}"
            );
        }
        else
        {
            Console.WriteLine("No student found in CIVIL Department.");
        }

        return student;
    }

    // --------------------------------------------------
    // QUERY 9 - PAGINATION (SKIP AND TAKE)
    // Goal: Sort by GPA, skip first student and take next two.
    // --------------------------------------------------
    public List<Student> Pagination()
    {
        var students = GetStudents();

        // Skip(1) skips the first student.
        // Take(2) selects the next two students.
        var paged = students
            .OrderByDescending(s => s.GPA)
            .Skip(1)
            .Take(2)
            .ToList();

        Console.WriteLine("\nStudents After Pagination:");

        foreach (var student in paged)
        {
            Console.WriteLine(
                $"Id: {student.Id}, Name: {student.Name}, " +
                $"Department: {student.Department}, Age: {student.Age}, GPA: {student.GPA}"
            );
        }

        return paged;
    }

    // --------------------------------------------------
    // QUERY 10 - ANY AND ALL
    // Goal: Check whether any student has GPA below 7
    // and whether all students are adults.
    // --------------------------------------------------
    public (bool hasLowGpa, bool isAllAreAdults) CheckingConditions()
    {
        var students = GetStudents();

        // Any returns true if at least one student satisfies the condition.
        bool hasLowGpa = students.Any(s => s.GPA < 7.0);

        // All returns true only if every student satisfies the condition.
        bool isAllAreAdults = students.All(s => s.Age >= 18);

        Console.WriteLine("\nChecking Student Conditions:");

        Console.WriteLine($"Any student has GPA below 7.0: {hasLowGpa}");
        Console.WriteLine($"Are all students adults: {isAllAreAdults}");

        return (hasLowGpa, isAllAreAdults);
    }

    // --------------------------------------------------
    // QUERY 11 - AGGREGATION
    // Goal: Calculate count, average, maximum and minimum GPA.
    // --------------------------------------------------
    public (
        int totalCsStudents,
        double averageGpa,
        double highestGpa,
        double lowestGpa
    ) BasicAggrigations()
    {
        var students = GetStudents();

        // Count students belonging to CS department.
        int csCount = students.Count(s => s.Department == "CS");

        // Calculate average GPA of all students.
        double avgGpa = students.Average(s => s.GPA);

        // Find the highest GPA.
        double highestGpa = students.Max(s => s.GPA);

        // Find the lowest GPA.
        double lowestGpa = students.Min(s => s.GPA);

        Console.WriteLine("\nBasic Student Aggregations:");

        Console.WriteLine($"Total CS Students: {csCount}");
        Console.WriteLine($"Average GPA: {avgGpa:F2}");
        Console.WriteLine($"Highest GPA: {highestGpa}");
        Console.WriteLine($"Lowest GPA: {lowestGpa}");

        return (csCount, avgGpa, highestGpa, lowestGpa);
    }

    // --------------------------------------------------
    // QUERY 12 - DISTINCT
    // Goal: Find all unique departments.
    // --------------------------------------------------
    public List<string> RemoveDuplicates()
    {
        var students = GetStudents();

        // Select department names and remove duplicate values.
        var departments = students
            .Select(s => s.Department)
            .Distinct()
            .ToList();

        Console.WriteLine("\nUnique Departments:");

        foreach (var department in departments)
        {
            Console.WriteLine(department);
        }

        return departments;
    }

    // --------------------------------------------------
    // QUERY 13 - GROUPBY
    // Goal: Group students by department and calculate
    // total students and average GPA in each department.
    // --------------------------------------------------
    public List<StudentGroupingData> GroupingData()
    {
        var students = GetStudents();

        // GroupBy creates separate groups for each department.
        var groupedData = students
            .GroupBy(s => s.Department)

            // Select converts each group into StudentGroupingData.
            .Select(group => new StudentGroupingData(
                group.Key, // Department name
                group.Count(), // Total students in department
                Convert.ToDecimal(
                    Math.Round(group.Average(s => s.GPA), 2)
                ) // Average GPA rounded to 2 decimal places
            ))
            .ToList();

        Console.WriteLine("\nStudents Grouped By Department:");

        foreach (var group in groupedData)
        {
            Console.WriteLine(
                $"Department: {group.Department}, " +
                $"Total Students: {group.TotalStudents}, " +
                $"Average GPA: {group.AverageGPA}"
            );
        }

        return groupedData;
    }
}

