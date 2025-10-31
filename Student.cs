using Menu;
using System;
using System.Linq;


class Student
{
    public string FullName { get; set; }
    public int GroupNo { get; set; }
    public int AvgPoint { get; set; }

    public Student(string fullname, int groupNo, int AvgPoint)
    {
        if (fullname == null) this.FullName = "User.Fullname";
        this.GroupNo = groupNo;
        this.AvgPoint = AvgPoint;
    }
}

class Group
{
    private string _no;
    public string No
    {
        get
        {
            return _no;
        }
        set
        {
            if (value.Length == 5 && char.IsUpper(value[0]) && char.IsUpper(value[1]) && char.IsDigit(value[2]) && char.IsDigit(value[3]) && char.IsDigit(value[4]))
            {
                this._no = value;
            }
        }
    }
    public Student[] students = new Student[20];

    private int _studentLimit;
    public int StudentLimit
    {
        get
        {
            return _studentLimit;
        }
        set
        {
            if(value >= 0 && value <= 20)
            {
                this._studentLimit = value;
            }
        }
    }

    public int currentStudentCount = 0;

    public void AddStudent(Student student)
    {
        if(currentStudentCount <= StudentLimit)
        {
            students[currentStudentCount] = student;
            currentStudentCount++;
            return;
        }
    }

    public Group(string no, int studentLimit)
    {
        this.No = no;
        this.StudentLimit = studentLimit;
    }
}

class Program
{
    static void Start()
    {
        Console.WriteLine("0.Start");
        string choise = Console.ReadLine();
        if(choise == "0")
        {
            ShowMenu();
        }
    }

    static void ShowMenu()
    {
            Console.WriteLine("1. Tələbə əlavə et");
            Console.WriteLine("2. Bütün tələbələrə bax");
            Console.WriteLine("3. Axtarış et");
            Console.WriteLine("0. Çıxış");
        string choise = Console.ReadLine();
        ImplementMenu(choise);
        return;
    }

    static void ImplementMenu(string choise)
    {
        if(choise == "0")
        {
            Start();
            return;
        }
        if(choise == "1")
        {
            AddStudent();
            ShowMenu();
            return;
        }
        if (choise == "2")
        {
            ShowAllStudents();
            ShowMenu();
            return;
        }
        if (choise == "3")
        {
            SearchStudent();
            ShowMenu();
            return;
        }

    }

    static void AddStudent()
    {
        Console.WriteLine("Fullname daxil et:");
        string fullName = Console.ReadLine();
        Console.WriteLine("Group No daxil et:");
        string groupNo = Console.ReadLine();
        Console.WriteLine("avg Point daxil et:");
        int avgPoint = int.Parse(Console.ReadLine()); 

        Student student = new Student(fullName, groupNo, avgPoint);

        groupNo.AddStudent(student);
    }

    static void Main(string[] args)
    {
        
        Console.WriteLine("No daxil edin:");
        string No = Console.ReadLine();
        Console.WriteLine("Student limit daxil et:");
        int StudentLimit = int.Parse(Console.ReadLine());
        Group group = new Group(No, StudentLimit);

        Start();
    }
}
