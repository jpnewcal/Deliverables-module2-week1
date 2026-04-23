using System;

class GradeSystem
{
    public static void Main(string[] args)
    {
        int[] studentScores = {85, 94, 65, 45, 78};
        string[] studentsNames = {"JP", "Romain", "Jeremy", "Seb", "Coco"};

        Console.WriteLine("Student Report");
        Console.WriteLine("--------------");

        for (int i = 0; i< studentScores.Length; i++)
        {
            char gradeLetter = CalculateGradeLetter(studentScores[i]);

            string commentMessage;
            switch (gradeLetter)
            {
                case 'A':
                    commentMessage = "Very good!";
                    break;
                case 'B':
                    commentMessage = "Good!";
                    break;
                case 'C':
                    commentMessage = "Passable!";
                    break;
                case 'D': 
                    commentMessage = "Needs Improvement!";
                    break;
                default:
                    commentMessage = "Insufficient!";
                    break;

            }
            Console.WriteLine($"{studentsNames[i]}: {studentScores[i]} ({gradeLetter}) - {commentMessage}");
        }
    }
    static char CalculateGradeLetter(int score)
    {
        if (score >= 90) return 'A';
        else if (score >= 80) return 'B';
        else if (score >= 70) return 'C';
        else if (score >= 60) return 'D';
        else return 'F';
    }
    }