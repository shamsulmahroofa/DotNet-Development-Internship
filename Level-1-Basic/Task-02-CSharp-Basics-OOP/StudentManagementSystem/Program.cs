using StudentManagementSystem.Services;

StudentService service = new StudentService();

while (true)
{
    Console.Clear();

    Console.ForegroundColor = ConsoleColor.Cyan;

    Console.WriteLine("====================================");
    Console.WriteLine("      STUDENT MANAGEMENT SYSTEM");
    Console.WriteLine("====================================");

    Console.ResetColor();

    Console.WriteLine("1. Register Student");
    Console.WriteLine("2. View All Students");
    Console.WriteLine("3. Search Student");
    Console.WriteLine("4. Add Student Marks");
    Console.WriteLine("5. Calculate Average Marks");
    Console.WriteLine("6. Exit");

    Console.Write("\nEnter your choice: ");

    string choice = Console.ReadLine() ?? "";

    switch (choice)
    {
        case "1":
            Console.Write("Student ID: ");
            string id = Console.ReadLine() ?? "";

            Console.Write("Student Name: ");
            string name = Console.ReadLine() ?? "";

            Console.Write("Email: ");
            string email = Console.ReadLine() ?? "";

            Console.Write("Degree Program: ");
            string degree = Console.ReadLine() ?? "";

            if (service.RegisterStudent(
                id, name, email, degree))
            {
                Console.WriteLine("\nStudent registered successfully!");
            }
            else
            {
                Console.WriteLine("\nStudent ID already exists!");
            }
            break;

        case "2":
            var students = service.GetAllStudents();

            if (students.Count == 0)
            {
                Console.WriteLine("\nNo students registered.");
            }

            foreach (var student in students)
            {
                Console.WriteLine("\n-------------------------");
                Console.WriteLine(student.GetDetails());
            }
            break;

        case "3":
            Console.Write("Enter Student ID: ");
            string searchId = Console.ReadLine() ?? "";

            var found = service.FindStudent(searchId);

            Console.WriteLine(found == null
                ? "Student not found."
                : found.GetDetails());
            break;

        case "4":
            Console.Write("Enter Student ID: ");
            string markId = Console.ReadLine() ?? "";

            Console.Write("Enter Marks (0-100): ");

            if (double.TryParse(Console.ReadLine(), out double mark)
                && mark >= 0 && mark <= 100)
            {
                Console.WriteLine(
                    service.AddStudentMark(markId, mark)
                    ? "Marks added successfully!"
                    : "Student not found.");
            }
            else
            {
                Console.WriteLine("Invalid marks.");
            }
            break;

        case "5":
            Console.Write("Enter Student ID: ");
            string averageId = Console.ReadLine() ?? "";

            var studentToCalculate =
                service.FindStudent(averageId);

            if (studentToCalculate != null)
            {
                Console.WriteLine(
                    $"Average: {studentToCalculate.CalculateAverage():F2}");
            }
            else
            {
                Console.WriteLine("Student not found.");
            }
            break;

        case "6":
            Console.WriteLine("Thank you for using the system!");
            return;

        default:
            Console.WriteLine("Invalid choice. Try again.");
            break;
    }

    Console.WriteLine("\nPress any key to continue...");
    Console.ReadKey();
}