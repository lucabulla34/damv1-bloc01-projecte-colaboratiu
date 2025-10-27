public class ExcerciciA
{
    public static void Main()
    {
        int score = 0, attemps = 0, num = 0;
        bool isValid;
        const string Input = "Enter your current score: ";
        const string ValidRecord= "Valid record";
        const string Error = "No attempts remaining. You lost!";
        isValid = false;
        int numIncorrects = 0;
        for (int i = 0; i < 6; i++) 
        {
            attemps = 0;
            do
            {
                isValid = false;
                Console.WriteLine(Input);
                num = Convert.ToInt32(Console.ReadLine());
                if (num<= 1000 && num >= 0)
                {
                    if (num > 100)
                        score =+ num;
                    isValid = true;

                }
                else
                {
                    attemps++;
                }
                
            }
            while (attemps < 3 && isValid!);
            if (isValid!)
                numIncorrects++;
        }
        if (score < 2500 || isValid!) 
        {
            Console.WriteLine(Error);
        }
        else
        {
            Console.WriteLine(ValidRecord);
        }

    }
}