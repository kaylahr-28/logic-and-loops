namespace logicandloops
{
    internal class Program
    {
        static void Main(string[] args)
        {

            //vars
            string playerName = "adventurer";
            string userChoice = "NONE";

            //start program
            Console.WriteLine("Welcome to the jungle\n" +
                "We got fun and games\n" +
                "We got everything you want\n" +
                "Honey, we know the names\n\n");
            Console.WriteLine("Wait.. I don't actually know your name.");
            Console.WriteLine("What is your name?");
            Console.WriteLine("[Please enter your name, then press 'ENTER' on the keyboard.");


            //grab user input
            playerName = Console.ReadLine();
            Console.WriteLine("\nWelcome to the jungle, " + playerName + "!");

            //continue  story
            Console.WriteLine("" + "We approach a clearing in the jungle\n" +
                "There seems to be a trail to the left...\n" +
                "And a cave entrance to the right.\n");
            Console.WriteLine("Which path do you chose?");
            Console.WriteLine("Type 'left' to choose the path and go left or type 'right' to choose the cave and go right.");
            //user input
            userChoice = Console.ReadLine();
            Console.WriteLine("\nYou chose: " + userChoice + "!");

            //select path
            if (userChoice == "left")
            {
                //go left
                Console.WriteLine("Congrats! You found the exit to the jungle!!");
            } else if(userChoice == "right")
            {
                //go right
                Console.WriteLine("Oh no.. You went into the cave and there was a cave in.. You're trapped </3");
            } else
            {
                //oh no,, user typed smth else
                userChoice = "NONE";
                while (userChoice != "left" && userChoice != "right" && userChoice != "up")
                {
                    Console.WriteLine("Please enter either 'left', 'right', or our now super secret answer of 'up'.");
                    userChoice = Console.ReadLine();
                    Console.WriteLine("\nYou chose: " + userChoice + "\n");
                }
                if (userChoice == "left")
                {
                    //go left
                    Console.WriteLine("Congrats! You found the exit to the jungle!!");
                }
                else if (userChoice == "right")
                {
                    //go right
                    Console.WriteLine("Oh no.. You went into the cave and there was a cave in.. You're trapped </3");

                }
                else if (userChoice == "up")
                {
                    //easter egg!
                    Console.WriteLine("'up' seriously? 'up'!? How can we go up? UP YOURS! |_(O_O)_/ **Flips keyboard** CLOSE THE PROGRAM!");
                }else
                {
                    Console.WriteLine("not sure how you got here tbh.. but uh congrats!");
                }
            }
        }
    }
}
