namespace Homework_9
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Company localCompany = new Company(true);
            //Console.WriteLine($"Local company tax: {localCompany.CalculateTax(1000)}");

            //Company foreignCompany = new Company(false);
            //Console.WriteLine($"Foreign company tax: {foreignCompany.CalculateTax(1000)}");

            //Company unknownCompany = new Company();
            //Console.WriteLine($"Unknown company tax: {unknownCompany.CalculateTax(1000)}");

            //Employee withDefaultConstructor = new Employee();
            //Console.WriteLine($"{withDefaultConstructor.Name} {withDefaultConstructor.Surname} \n " +
            //    $"Age: {withDefaultConstructor.Age} \n " +
            //    $"Role: {withDefaultConstructor.Position} \n " +
            //    $"Weekly salary: {withDefaultConstructor.CalculateWeeklySalary()}");

            //int[] managerHours = { 8, 8, 8, 8, 8, 0, 0 };
            //Employee manager = new Employee("Alice", "Smith", 35, "manager", managerHours);
            //Console.WriteLine($"{manager.Name} {manager.Surname} \n " +
            //    $"Age: {manager.Age} \n " +
            //    $"Role: {manager.Position} \n " +
            //    $"Weekly salary: {manager.CalculateWeeklySalary()}");

            //int[] HRManagerHours = { 8, 8, 8, 8, 8, 8, 8 };
            //Employee HRManager = new Employee("Antony", "Smith", 40, "manager", HRManagerHours);
            //Console.WriteLine($"{HRManager.Name} {HRManager.Surname} \n " +
            //    $"Age: {HRManager.Age} \n " +
            //    $"Role: {HRManager.Position} \n " +
            //    $"Weekly salary: {HRManager.CalculateWeeklySalary()}");

            //int[] PMManagerHours = { 8, 8, 8, 8, 8, 10, 8 };
            //Employee PMManager = new Employee("Bob", "Smith", 30, "manager", PMManagerHours);
            //Console.WriteLine($"{PMManager.Name} {PMManager.Surname} \n " +
            //    $"Age: {PMManager.Age} \n " +
            //    $"Role: {PMManager.Position} \n " +
            //    $"Weekly salary: {PMManager.CalculateWeeklySalary()}");

            //int[] testerHours = { 8, 8, 8, 8, 8, 0, 0 };
            //Employee tester = new Employee("Bob", "Johnson", 28, "tester", testerHours);
            //Console.WriteLine($"{tester.Name} {tester.Surname} \n " +
            //    $"Age: {tester.Age} \n " +
            //    $"Role: {tester.Position} \n " +
            //    $"Weekly salary: {tester.CalculateWeeklySalary()}");

            //int[] otherEmployeeHours = { 8, 8, 8, 8, 8, 0, 0 };
            //Employee other = new Employee("Anna", "Johnson", 28, "other", otherEmployeeHours);
            //Console.WriteLine($"{other.Name} {other.Surname} \n " +
            //    $"Age: {other.Age} \n " +
            //    $"Role: {other.Position} \n " +
            //    $"Weekly salary: {other.CalculateWeeklySalary()}");
          
            //    var student = new Student("Giorgi", 20, 2023);
            //    var teacher = new Teacher("Medea", true);

            //    var selectedSubject = student.GetRandomSubject();
            //    Console.WriteLine($"Teacher check subject {selectedSubject}");

            //    teacher.ProcessSubject(selectedSubject);

            List<Students> studentsGroup = new List<Students>();
            studentsGroup.Add(new GoodStudent("Mariam"));
            studentsGroup.Add(new LazyStudent("Luka"));
            studentsGroup.Add(new GoodStudent("Nino"));

            var classRoom = new ClassRoom(studentsGroup);
            classRoom.PerformAllMethods();
            

        }
    }
}
