namespace Exercises_2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //1. Print Hello and Name 
            Console.WriteLine("Hello: ");
            Console.WriteLine("Vo Thi Yen Nhi");

            //2. Sum of Two Numbers 
            int a = 5 + 6;
            Console.WriteLine("5 + 6 = {0}", a);

            //3. Divide Two Numbers 
            int x = 10;
            int y = 2;
            int result = x / y;
            Console.WriteLine("result = " + result);

            /*4. Specified Operations Results 
              Write a C# Sharp program to print the results of the specified operations. 
              Test data: 
              • -1 + 4 * 6 
              • ( 35+ 5 ) % 7 
              • 14 + -4 * 6 / 11 
              • 2 + 15 / 6 * 1 - 7 % 2 
              Expected Output: 
              23 
              5 
              12 
              3 
             */
            Console.WriteLine(-1 + 4 * 6);
            Console.WriteLine((35 + 5) % 7);
            Console.WriteLine(14 + -4 * 6 / 11);
            Console.WriteLine(2 + 15 / 6 * 1 - 7 % 2);

            //5. Swap Two Numbers
            int b = 5, c = 6;
            Console.WriteLine($"Truoc khi hoan doi: b = {b}, c = {c}");
            int temp = b;
            b = c;
            c = temp;
            Console.WriteLine($"Sau khi hoan doi: b = {b}, c = {c}");

            //6. Multiply Three Numbers 
            int d = 2;
            int e = 3;
            int f = 6;
            Console.WriteLine(d + "x" + e + "x" + f + "=" + d * e * f);

            //7. Arithmetic Operations 
            int g = 25;
            int h = 4;
            Console.WriteLine($"{g} + {h} = {g + h}");
            Console.WriteLine($"{g} - {h} = {g - h}");
            Console.WriteLine($"{g} x {h} = {g * h}");
            Console.WriteLine($"{g} / {h} = {g / h}");
            Console.WriteLine($"{g} mod {h} = {g % h}");

            //8. Multiplication Table 
            int n = 5;
            for (int i = 0; i <= 10; i++) Console.WriteLine($"{n} * {i} = {n * i}");

            //9. Average of Four Numbers 
            int l = 10; f = 15; g = 20; h = 30;
            int average = (l + f + g + h) / 4;
            Console.WriteLine($"The average of {l}, {f}, {g}, {h} is : {average}");

            //10. Specified Formula with Three Numbers 
            int s = 5;
            int r = 6;
            int z = 7;
            int result1 = (s + r) * z;
            int result2 = s * r + r * z;
            Console.WriteLine($"(s + r) * z = {result1}");
            Console.WriteLine($"s * r + r * z = {result2}");

            //11. Print Age Message 
            int age = 18;
            Console.WriteLine($"You look older than {age}");

            //12. Repeat Number in Rows 
            int n1 = 20;
            Console.WriteLine(n1 + " " + n1 + " " + n1 + " " + n1);
            Console.WriteLine("" + n1 + n1 + n1 + n1);
            Console.WriteLine("{0} {0} {0} {0}", n1);
            Console.WriteLine("{0}{0}{0}{0}", n1);

            //13. Rectangle Pattern with Number 
            int n2 = 5;
            Console.WriteLine($"{n2}{n2}{n2}");
            Console.WriteLine($"{n2} {n2}");
            Console.WriteLine($"{n2} {n2}");
            Console.WriteLine($"{n2} {n2}");
            Console.WriteLine($"{n2}{n2}{n2}");

            //14. Celsius to Kelvin and Fahrenheit 
            float celsius = 30;
            float Kelvin = (celsius + 273);
            float fahrenheit = (celsius * 9 / 5) + 32;
            Console.WriteLine($"Kelvin = {Kelvin} K ");
            Console.WriteLine($"Fahrenheit = {fahrenheit} F ");

            //15. Remove Character by Index 
            string text = "w3resource";
            Console.WriteLine(text.Remove(1, 1));
            Console.WriteLine(text.Remove(9, 1));
            Console.WriteLine(text.Remove(0, 1));

            //16. Swap First and Last Characters 
            string text1 = "w3resource";
            string newText1 =
                text1[text1.Length - 1] +
                text1.Substring(1, text1.Length - 2) +
                text1[0];
            Console.WriteLine(newText1);
            string text2 = "Python";
            string newText2 =
                text2[text2.Length - 1] +
                text2.Substring(1, text2.Length - 2) +
                text2[0];
            Console.WriteLine(newText2);

            //17. Add First Character to Front and Back 
            string text3 = "The quick brown fox jumps over the lazy dog.";
            char first = text3[0];
            string result3 = first + text3 + first;
            Console.WriteLine(result3);

            //18. Check Positive and Negative Pair 
            int firstNumber = -5;
            int secondNumber = 25;
            bool result4 =
                (firstNumber < 0 && secondNumber > 0) ||
                (firstNumber > 0 && secondNumber < 0);
            Console.WriteLine(result4);

            //19. Sum or Triple Sum of Integers 
            int Num1 = 5;
            int Num2 = 5;
            int sum = Num1 + Num2;
            if (Num1 == Num2)
            {
                sum = sum * 3;
            }
            Console.WriteLine(sum);

            //20. Absolute Difference or Double It 
            int numberOne = 30;
            int numberTwo = 20;
            int difference = Math.Abs(numberOne - numberTwo);

            if (numberOne > numberTwo)
            {
                difference = difference * 2;
            }
            Console.WriteLine(difference);

            //21. Check for 20 or Sum Equals 20 
            int valueA = 10;
            int valueB = 10;
            bool checkTwenty =
                valueA == 20 ||
                valueB == 20 ||
                valueA + valueB == 20;
            Console.WriteLine("21. " + checkTwenty);

            //22. Check Within 20 of 100 or 200
            int inputNumber = 25;
            bool nearHundred =
                Math.Abs(100 - inputNumber) <= 20 ||
                Math.Abs(200 - inputNumber) <= 20;
            Console.WriteLine("22. " + nearHundred);

            //23. Convert String to Lowercase
            string sentenceOne =
            "Write A C# Sharp Program To Display The Following Pattern Using The Alphabet.";
            string lowerCaseSentence = sentenceOne.ToLower();
            Console.WriteLine("23. " + lowerCaseSentence);

            //24. Find Longest Word in String 
            string sentenceTwo = "Write a C# Sharp Program to display the following pattern using the alphabet";
            string[] wordList = sentenceTwo.Split(' ');
            string longest = "";
            foreach (string item in wordList)
            {
                if (item.Length > longest.Length)
                {
                    longest = item;
                }
            }
            Console.WriteLine("24. " + longest);

            //25. Print Odd Numbers 1 to 99
            Console.WriteLine("25. Odd numbers:");
            for (int oddNumber = 1; oddNumber <= 99; oddNumber += 2)
            {
                Console.WriteLine(oddNumber);
            }
        }
    }
}
