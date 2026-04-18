using System.Data.OleDb;

abstract class Assignment
{
    private string name;
    private DateOnly releaseDate;
    private DateOnly submissionDate;
    private float overallGrade;


    public Assignment()
    {
        name = "Assignment";
        releaseDate = new DateOnly(2025, 2, 24);
        submissionDate = new DateOnly(2025, 04, 11);
        overallGrade = 50.0f;

    }

    public Assignment(string name, DateOnly releaseDate, DateOnly submissionDate, float overallGrade)
    {
        Name = name;
        ReleaseDate = releaseDate;
        SubmissionDate = submissionDate;
        OverallGrade = overallGrade;

    }

    public string Name
    {
        get { return name; }
        set
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                name = "Assignment";
            }
            else
            {
                name = value;
            };
        }
        
    }

    public DateOnly ReleaseDate
    {
        get { return releaseDate; }
        set {
            if (value < new DateOnly(2025, 1, 1))
            {
                releaseDate = new DateOnly(2025, 1, 1);
         
            }
            else
            {
                releaseDate = value;
            }
            ;
        }

    }

    public DateOnly SubmissionDate
    {
        get { return submissionDate; }
        set
        {
            if (value < new DateOnly(2025, 1, 1))
            {
                submissionDate = new DateOnly(2025, 1, 1);

            }
            else
            {
                submissionDate = value;
            }
            ;
        }

    }

    public float OverallGrade
    {
        get { return overallGrade; }
        set
        {

            if (value < 0.00f || value > 100.00f)
            {
                overallGrade = 100.00f;
            }
            else
            {
                overallGrade = value;
            }
            ;

        }
    }

    public string GetName() => Name;
    public DateOnly GetReleaseDate() => releaseDate;
    public DateOnly GetSubmissionDate() => submissionDate;
    public float GetOverallGrade() => overallGrade;

}

class Exam : Assignment
{
    private string examRoom;
    private DateTime examDateTime;
    public Exam() : base()
    {
        ExamRoom = "Room 101";
        ExamDateTime = new DateTime(2025, 1, 1, 10, 0, 0);
    }
    public Exam(string name, DateOnly releaseDate, DateOnly submissionDate, float overallGrade,
                string room, DateTime examDateTime)
        : base(name, releaseDate, submissionDate, overallGrade)
    {
        ExamRoom = room;
        ExamDateTime = examDateTime;
    }

    public string ExamRoom
    {
        get { return examRoom; }
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                examRoom = "TBD";
            else
                examRoom = value;
        }
    }
    public DateTime ExamDateTime
    {
        get { return examDateTime; }
        set
        {
            examDateTime = value;
        }
    }
    public string GetRoom() => ExamRoom;
    public DateTime GetExamDateTime() => ExamDateTime;
}

interface IInputCourseWork
{
    void InputCourseWork();
}
class CourseWork : Assignment, IInputCourseWork
{
    private int ID;
    private string submissionType;

    private static int GenerateId()
    {
        return Math.Abs(Guid.NewGuid().GetHashCode());
    }


    public CourseWork() : base()
    {
        ID = GenerateId();
        SubmissionType = "Online";
    }
    public CourseWork(string name, DateOnly releaseDate, DateOnly submissionDate, float overallGrade,
                      string submissionType)
        : base(name, releaseDate, submissionDate, overallGrade)
    {
        Id = GenerateId();
        SubmissionType = submissionType;
    }
    public string SubmissionType
    {
        get { return submissionType; }
        set
        {
            submissionType = value;
        }
    }
    public int Id
    {
        get { return ID; }
        set
        {
            if (value <= 0)
                ID = Math.Abs(Guid.NewGuid().GetHashCode());
            else
                ID = value;
        }
    }
    public int GetId() => Id;
    public string GetSubmissionType() => SubmissionType;

    public void InputCourseWork()
    {

        Console.Write("Enter course's name: ");
        string inputName = Console.ReadLine();
        Name = string.IsNullOrWhiteSpace(inputName) ? "Assignment" : inputName;

        DateOnly parsedReleaseDate;
        while (true)
        {
            Console.Write("Enter release date (dd/MM/yyyy): ");
            string input = Console.ReadLine();
            if (DateOnly.TryParseExact(input, "dd/MM/yyyy",
                System.Globalization.CultureInfo.InvariantCulture,
                System.Globalization.DateTimeStyles.None, out parsedReleaseDate))
            {
                ReleaseDate = parsedReleaseDate;
                break;
            }
            Console.WriteLine("  Invalid date format. Please use dd/MM/yyyy.");
        }

        DateOnly parsedSubmissionDate;
        while (true)
        {
            Console.Write("Enter submission deadline (dd/MM/yyyy): ");
            string input = Console.ReadLine();
            if (DateOnly.TryParseExact(input, "dd/MM/yyyy",
                System.Globalization.CultureInfo.InvariantCulture,
                System.Globalization.DateTimeStyles.None, out parsedSubmissionDate))
            {
                if (parsedSubmissionDate < parsedReleaseDate)
                {
                    Console.WriteLine("  Submission deadline must be after the release date.");
                    continue;
                }
                SubmissionDate = parsedSubmissionDate;
                break;
            }
            Console.WriteLine("  Invalid date format. Please use dd/MM/yyyy.");
        }

        float parsedGrade;
        while (true)
        {
            Console.Write("Enter contribution to overall grade (0.00 - 100.00): ");
            string input = Console.ReadLine();
            if (float.TryParse(input, System.Globalization.NumberStyles.Float,
                System.Globalization.CultureInfo.InvariantCulture, out parsedGrade)
                && parsedGrade >= 0.00f && parsedGrade <= 100.00f)
            {
                OverallGrade = parsedGrade;
                break;
            }
            Console.WriteLine("  Invalid value. Please enter a number between 0.00 and 100.00.");
        }

        Console.Write("Enter type of submission: ");
        string inputType = Console.ReadLine();
        SubmissionType = string.IsNullOrWhiteSpace(inputType) ? "Online" : inputType;

        Console.WriteLine();
        Console.WriteLine($"  Coursework ID is {ID}]");
    }
}



public class Program
{
    public static void Main()
        {
        string ConString = 
            @"Provider=Microsoft.ACE.OLEDB.16.0;Data Source=C:\Users\ajibs\OneDrive\Desktop\C++ Class\Assignment\Assignment\Ajibola.mdb";

        OleDbConnection con = new OleDbConnection(ConString);
        string querystring = "Select * from COURSEWORKS";

        try
        {
            con.Open();

            OleDbCommand cmd = new OleDbCommand(querystring, con);
            OleDbDataReader reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                // reader[0] is  ID 
                // reader[1] is Name
                // reader[2] is ReleaseDate
                // reader[3] is SubmissionDate
                // reader[4] is OverallGrade
                // reader[5]  SubmissionType

                //Console.WriteLine(
                //    reader[0].ToString() + " " +
                //    reader[1].ToString() + " " +
                //    DateOnly.FromDateTime(DateTime.Parse(reader[2].ToString())) + " " +
                //    DateOnly.FromDateTime(DateTime.Parse(reader[3].ToString())) + " " +
                //    reader[4].ToString() + " " +
                //    reader[5].ToString()
                //);
            }

            reader.Close();
            con.Close();
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
        //Assignment a = new Assignment("", new DateOnly(2016, 02, 01), new DateOnly(2016, 05, 01), 102.00f);

        //Assignment[] assignemntList = new Assignment[]
        //{
        //    new Assignment(),
        //    new Assignment("Assignement 2", new DateOnly(2025, 02, 26), new DateOnly(2025, 04, 20), 50.00f)
        //};

        //foreach (var Assignment in assignemntList)
        //{
        //    Console.WriteLine($"Assignment’s name: {Assignment.GetName()}; ");
        //    Console.WriteLine($"release date is {Assignment.GetReleaseDate()}; ");
        //    Console.WriteLine($"submission deadline is {Assignment.GetSubmissionDate()}; ");
        //    Console.WriteLine($"contribution to the overall grade is {Assignment.GetOverallGrade():f2};");
        //}
        //Exam e = new Exam("In-class exam", new DateOnly(2025, 2, 26), new DateOnly(2025, 4, 11), 50.00f,
        //             "CM210", new DateTime(2025, 4, 8, 10, 0, 0));

        //CourseWork cw = new CourseWork();
        CourseWork cw = new CourseWork();
        Console.WriteLine(cw.name);

        //cw.InputCourseWork();

        //Console.WriteLine(
        //    $"Exam name: {e.GetName()}; " +
        //    $"release date is {e.GetReleaseDate()}; " +
        //    $"submission deadline is {e.GetSubmissionDate()}; " +
        //    $"contribution to the overall grade is {e.GetOverallGrade():f2}; " +
        //    $"datetime of exam is {e.GetExamDateTime()}; " +
        //    $"room is {e.GetRoom()}"
        //    );
        //Console.WriteLine(
        //$"Coursework's name: {cw.Name}; ");
        //    $"release date is {cw.GetReleaseDate()}; " +
        //    $"submission deadline is {cw.GetSubmissionDate()}; " +
        //$"contribution to the overall grade is {cw.GetOverallGrade():f3}; " +
        //    $"type of submission is {cw.GetSubmissionType()}");
        }


}


