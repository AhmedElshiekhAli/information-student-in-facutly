namespace ConsoleApp1
{
    abstract class Persone
    {
        public int ID;
        public string Name;
        public Persone(int ID, string name)
        {
          this.ID = ID;
          this.Name = name;
        }
        public abstract void DisplayInfo();
        public virtual void Role()
        {

        }
    }
    class Student:Persone
    {
        public string Major;
        public double GPA;
        private string[] Course = { "C# Programming" ,"Data Structures", "Algorithms" };
        public Student(int Id, string name, string Major, double GPA) : base(Id, name)
        {
            this.Major = Major;
            this. GPA = GPA;
        }
        public override void DisplayInfo()
        {
            Console.WriteLine($"Student : {base.Name}, ID {base.ID}, Major: {Major}, GPA:{GPA} ");
        }
        public override void Role() {
            Console.WriteLine("I am a student learning at the university.");
        }
        public void showCources()
        {
            Console.WriteLine($"Courses for {Name}: {Course[0]}, {Course[1]},{Course[2]}\n ");
        }

    }
   class Professor : Persone
    {
        public string Department;
        public double Sallary;
        public Professor(string name,int ID,string dep,double sallery):base(ID,name)
        {
            this.Department = dep;
            this.Sallary = sallery;
        }
        public override void DisplayInfo()
        {
            Console.WriteLine($"Dr. {base.Name}, ID: {base.ID}, Department: {Department}, Salary: ${Sallary}");
        }
        public override void Role()
        {
            Console.WriteLine("I am a professor teaching at the university.");
        }

        public  void showProf() {
            Console.WriteLine("Teaching Object - Oriented Programming");
            Console.WriteLine("Teaching Object - Oriented Programming in Room 101\n");
        }
    }


    internal class Program
    {

        static void Main(string[] args)
        {
            Console.WriteLine("=== University Management System ===");


            Student st = new Student(101, "Ahmed", "Computer Science", 3.5);
            st.DisplayInfo();
            st.Role();
            st.showCources();
            
            Professor pr = new Professor("Smith",101, "Computer Science",75000);
            pr.DisplayInfo();
            pr.Role();
            pr.showProf();

            Console.WriteLine("Course: COMBO - Introduction to Programming & Advanced Programming (7 credits)");
            Console.ReadKey();
        }
    }
}
