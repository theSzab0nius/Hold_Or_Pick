using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using System.ComponentModel;
using System.Runtime.Remoting.Channels;
using System.Runtime.InteropServices;

namespace Hold_Or_Pick
{
    internal class Program
    {
        public static Random rnd = new Random();
        public struct card
        {
            public string color;
            public string house;
            public int value;
            public string name;
        }
        static void Main(string[] args)
        {
            bool inGameLoop = true;
            bool inHoardLoop = true;

            while (inGameLoop)
            {
                //Loads the deck of cards into the game
                string fileName = "deck.txt";

                FileStream file = new FileStream(fileName, FileMode.Open);
                StreamReader reader = new StreamReader(file);

                List<card> deck = new List<card>();
                List<card> loadedDeck = new List<card>();
                List<card> dealerHoard = new List<card>();
                List<card> playerHoard = new List<card>();
                card cardHolder = new card();

                while (!reader.EndOfStream)
                {
                    string[] line = reader.ReadLine().Split(';');
                    card temp = new card();

                    temp.color = line[0];
                    temp.house = line[1];
                    temp.value = Convert.ToInt16(line[2]);
                    temp.name = line[3];

                    loadedDeck.Add(temp);
                }

                reader.Close(); file.Close();

                //debug
                /*
                Console.WriteLine("Loaded deck");
                PrintDeck(loadedDeck);
                Console.ReadKey();
                */
                //Deck of cards finish loading

                //shuffle cards
                deck = ShuffleCards(loadedDeck);

                //debug
                /*
                Console.WriteLine("Shuffled cards");
                PrintDeck(deck);
                Console.ReadKey();
                */

                //create the persoanlity values for the AI
                int aggresive = rnd.Next(1, 51);
                int greedy = rnd.Next(1, 98 - aggresive);
                int conservative = rnd.Next(1, 99 - greedy - aggresive);
                int random = rnd.Next(1, 100 - conservative - greedy - aggresive);
                int bluffer = rnd.Next(1, 101 - random - conservative - greedy - aggresive);
                bluffer += 100 - (aggresive + greedy + conservative + random + bluffer);

                //debug
                /*
                Console.WriteLine($"aggresive - {aggresive}%\ngreedy - {greedy}%\nconservative - {conservative}%\nrandom - {random}%\nbluffer - {bluffer}%");
                Console.WriteLine($"Total: {aggresive + greedy + conservative + random + bluffer}");
                Console.ReadKey(); Console.WriteLine();
                */

                //Create variables used for card handling logic
                card tempCard = new card();
                List<card> doorHoard = new List<card>();

                const int STARTING_DOOR_AMOUNT = 3;
                const int HOARD_MAX = 13;
                const int DOOR_HOARD_MAX = 5;

                bool doorHasBeenPicked = true;
                int doorValue = 0;

                while (inHoardLoop)
                {
                    while (doorHasBeenPicked)
                    {
                        //Loads the door with 3 cards to start the game
                        for (int i = 0; i < STARTING_DOOR_AMOUNT; i++)
                        {
                            doorHoard.Add(deck[0]);
                            deck.RemoveAt(0);
                        }
                        doorHasBeenPicked = false;

                        doorValue = SumHoard(doorHoard);
                    }

                    Console.Clear();
                    if (deck.Count == 0)
                    {
                        break;
                    }
                    Console.WriteLine($"Dealers hoard: [{SumHoard(dealerHoard)}]\tDoor value: {doorValue}\t Your hoard: {SumHoard(playerHoard)}\tCards left in deck: {deck.Count}\n");
                    //debug
                    /*
                    Console.WriteLine("Door hoard:");
                    PrintDeck(doorHoard);
                    Console.ReadKey();

                    //debug
                    Console.WriteLine("Dealer deck:");
                    PrintDeck(dealerHoard);
                    Console.WriteLine("Player deck:");
                    PrintDeck(playerHoard);
                    */


                    //prepare a randomly selected card for the player to use
                    tempCard = deck[0];
                    deck.RemoveAt(0);

                    bool chosen = false;
                    bool option = true;

                    //player logic
                    while (!chosen)
                    {
                        Console.Clear();
                        Console.WriteLine($"Dealers hoard: [{SumHoard(dealerHoard)}]\tDoor value: {doorValue}\t Your hoard: {SumHoard(playerHoard)}\tCards left in deck: {deck.Count}\n");

                        //debug
                        /*
                        Console.WriteLine("Dealer deck:");
                        PrintDeck(dealerHoard);
                        Console.WriteLine("Player deck:");
                        PrintDeck(playerHoard);
                        */

                        Console.WriteLine($"You drew the {tempCard.name} of {tempCard.house}!");
                        Console.Write("Do you: ");
                        if (option)
                        {
                            Console.ForegroundColor = ConsoleColor.Blue;
                            Console.Write("[hoard]");
                            Console.ForegroundColor = ConsoleColor.White;
                        }
                        else
                        {
                            Console.Write("hoard");
                        }
                        Console.Write(" or do you: ");
                        if (!option)
                        {
                            Console.ForegroundColor = ConsoleColor.Blue;
                            Console.Write("[pick]");
                            Console.ForegroundColor = ConsoleColor.White;
                        }
                        else
                        {
                            Console.Write("pick");
                        }
                        Console.Write("?");

                        ConsoleKeyInfo arrowkey = Console.ReadKey();
                        switch (arrowkey.Key)
                        {
                            case ConsoleKey.LeftArrow: option = !option; break;
                            case ConsoleKey.RightArrow: option = !option; break;
                            case ConsoleKey.Enter: chosen = true; break;
                            default: break;
                        }
                    }

                    Console.Clear();

                    //logic handling
                    if (option)
                    {
                        Console.WriteLine($"You have chosen to hoard the {tempCard.name} of {tempCard.house}!");
                        playerHoard.Add(tempCard);
                        while (playerHoard.Count >= HOARD_MAX)
                        {
                            cardHolder = playerHoard[0];
                            playerHoard.RemoveAt(0);
                            deck.Add(cardHolder);
                        }
                    }
                    else
                    {
                        Console.WriteLine($"You have chosen to pick the door with the {tempCard.name} of {tempCard.house}!");
                        doorValue -= tempCard.value;
                        if (doorValue <= 0)
                        {
                            Console.WriteLine("Congratulations! You have succesfuly picked the door!");
                            playerHoard.AddRange(doorHoard); doorHoard.Clear();
                            playerHoard.AddRange(dealerHoard); dealerHoard.Clear();
                            Console.WriteLine("(press any key to continue)");
                            Console.ReadKey(); doorHasBeenPicked = true;
                            while (playerHoard.Count >= HOARD_MAX)
                            {
                                cardHolder = playerHoard[0];
                                playerHoard.RemoveAt(0);
                                deck.Add(cardHolder);
                            }
                            continue;
                        }
                        else
                        {
                            Console.WriteLine("The door refuses to open!");
                        }
                    }

                    //DEALER LOGIC STARTS HERE

                    int personalityRange = rnd.Next(0, 101);

                    // Define cumulative ranges
                    int thresholdAggressive = aggresive;
                    int thresholdGreedy = thresholdAggressive + greedy;
                    int thresholdConservative = thresholdGreedy + conservative;
                    int thresholdRandom = thresholdConservative + random;
                    int thresholdBluffer = thresholdRandom + bluffer;

                    // Determine personality
                    int personality;
                    if (personalityRange <= thresholdAggressive)
                        personality = 0; // Aggressive
                    else if (personalityRange <= thresholdGreedy)
                        personality = 1; // Greedy
                    else if (personalityRange <= thresholdConservative)
                        personality = 2; // Conservative
                    else if (personalityRange <= thresholdRandom)
                        personality = 3; // Random
                    else
                        personality = 4; // Bluffer

                    //debug
                    /*
                    Console.WriteLine($"Dealer Personality: {personality}");
                    Console.ReadKey();
                    */

                    Console.Clear();
                    if (deck.Count == 0)
                    {
                        break;
                    }
                    Console.WriteLine($"Dealers hoard: [{SumHoard(dealerHoard)}]\tDoor value: {doorValue}\t Your hoard: {SumHoard(playerHoard)}\tCards left in deck: {deck.Count}\n");

                    //debug
                    /*
                    Console.WriteLine("Dealer deck:");
                    PrintDeck(dealerHoard);
                    Console.WriteLine("Player deck:");
                    PrintDeck(playerHoard);
                    */

                    Console.WriteLine("The dealer chooses!");
                    tempCard = deck[0];
                    deck.RemoveAt(0);

                    bool pick = false;

                    switch (personality)
                    {
                        case 0:pick = true; break;
                        case 1:pick = false; break;
                        case 2:
                            if (tempCard.value >= 10)
                            {
                                pick = false;
                            }
                            else pick = true;
                            break;
                        case 3:
                            int ran = rnd.Next(0, 2);
                            if (ran == 0)
                            {
                                pick = true;
                            }
                            else pick = false;
                            break;
                        case 4:
                            if (tempCard.value < 10)
                            {
                                pick = false;
                            }
                            else pick = true; break;
                        default:
                            break;
                    }

                    if (pick) 
                    {
                        Console.WriteLine($"The dealer drew the {tempCard.name} of {tempCard.house}!");
                        Console.WriteLine("The dealer has chosen to pick the door!");

                        if (doorValue - tempCard.value <= 0)
                        {
                            Console.WriteLine("The dealer has succesfuly picked the door!");
                            doorValue = 0;
                            dealerHoard.AddRange(doorHoard); doorHoard.Clear();
                            dealerHoard.AddRange(playerHoard); playerHoard.Clear();
                            Console.WriteLine("(press any key to continue)");
                            Console.ReadKey(); doorHasBeenPicked = true;
                            while (dealerHoard.Count >= HOARD_MAX)
                            {
                                cardHolder = dealerHoard[0];
                                dealerHoard.RemoveAt(0);
                                deck.Add(cardHolder);
                            }
                            continue;
                        }
                        else
                        {
                            Console.WriteLine("The door refuses to open!");
                            doorValue -= tempCard.value;
                        }
                    }
                    else
                    {
                        Console.WriteLine($"The dealer drew the []!");
                        Console.WriteLine("The dealer hoards!");
                        dealerHoard.Add(tempCard);
                        while (dealerHoard.Count >= HOARD_MAX)
                        {
                            cardHolder = dealerHoard[0];
                            dealerHoard.RemoveAt(0);
                            deck.Add(cardHolder);
                        }
                    }

                    //DEALER LOGIC ENDS HERE

                    Console.WriteLine("(press any key to continue)");
                    Console.ReadKey();

                    Console.Clear();
                    if (deck.Count == 0)
                    {
                        break;
                    }
                    Console.WriteLine($"Dealers hoard: [ {SumHoard(dealerHoard)}  ]\tDoor value: {doorValue}\t Your hoard: {SumHoard(playerHoard)}\tCards left in deck: {deck.Count}\n");
                    
                    //debug
                    /*
                    Console.WriteLine("Dealer deck:");
                    PrintDeck(dealerHoard);
                    Console.WriteLine("Player deck:");
                    PrintDeck(playerHoard);
                    */

                    //door hoard logic
                    doorHoard.Add(deck[0]);
                    Console.WriteLine($"The {deck[0].name} of {deck[0].house} has been added to the door!");
                    deck.RemoveAt(0);
                    if (doorHoard.Count == DOOR_HOARD_MAX)
                    {
                        tempCard = doorHoard[0];
                        doorHoard.RemoveAt(0);
                        doorValue += doorHoard[doorHoard.Count - 1].value - tempCard.value;
                    }
                    else
                    {
                        doorValue += doorHoard[doorHoard.Count - 1].value;
                    }
                    Console.WriteLine("(press any key to continue)");
                    Console.ReadKey();
                }

                Console.Clear();
                int playerSum = SumHoard(playerHoard);
                int dealerSum = SumHoard(dealerHoard);

                string winner = "Player";

                if (dealerSum > playerSum)
                {
                    winner = "dealer";
                }

                Console.WriteLine($"The total value of your hoard: {playerSum}\tThe total value of the dealers hoard: {dealerSum}");
                Console.WriteLine($"The winner is the {winner}!");

                Console.WriteLine("Play again? (escape=no/any key=yes)");
                ConsoleKeyInfo playAgain = Console.ReadKey();
                if (playAgain.Key == ConsoleKey.Escape)
                {
                    inGameLoop = false;
                }
                Console.Clear();
            }
        }

        /*static int drawRandomCard(List<card> deck)
        {
            return rnd.Next(0, deck.Count);
        }*/
        static int SumHoard(List<card> deck)
        {
            int sum = 0;
            for (int i = 0; i < deck.Count; i++)
            {
                sum += deck[i].value;
            }
            return sum;
        }
        static void PrintDeck(List<card> deck)
        {
            foreach (var card in deck)
            {
                Console.WriteLine($"{card.name} of {card.house}, Value: {card.value}, Color: {card.color}");
            }
            Console.WriteLine();
        }
        static List<card> ShuffleCards(List<card> deck)
        {
            card tempCard = new card();
            int index = rnd.Next(0, deck.Count);
            int secondIndex = rnd.Next(0, deck.Count);
            bool newIndex = false;
            do
            {
                if (!(secondIndex == index))
                {
                    newIndex = true;break;
                }
                secondIndex = rnd.Next(0, deck.Count);

            } while (!newIndex);

            for (int i = 0; i < rnd.Next(52,101); i++)
            {
                tempCard = deck[index];
                deck[index] = deck[secondIndex];
                deck[secondIndex] = tempCard;

                index = rnd.Next(0, deck.Count);
                secondIndex = rnd.Next(0, deck.Count);
            }
            return deck;
        }
    }
}
