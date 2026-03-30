using System;

namespace ConsoleApp1
{

    class switchStatements
    {

        public static void learn()
        {


            Console.WriteLine(GetDay(6));

            Console.ReadLine();
        }


        static string GetDay(int dayNum)
        {
            string dayName;

            switch (dayNum)
            {

                case 0:
                    dayName = "sunday";
                    break;

                case 1:
                    dayName = "momday";
                    break;

                case 2:
                    dayName = "teusday";
                    break;

                case 3:
                    dayName = "wednesday";
                    break;

                case 4:
                    dayName = "thursday";
                    break;

                case 5:
                    dayName = "friday";
                    break;

                case 6:
                    dayName = "saturday";
                    break;

                default:
                    dayName = "invalid day number";
                    break;


            }

            return dayName;
        }

    }
}