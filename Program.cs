namespace RPGProject;

class Program
{
    static void Main(string[] args)
    {
        // Ask for the player's name and greet them​ - done
        Console.WriteLine("Welcome to Fake RPG");

        Console.Write("Please enter your character/player's name: ");
        string playerName = Console.ReadLine()!;

        Console.WriteLine($"\nWelcome {playerName.ToUpper()}! Let's get started!\n");

        // Store player items in a List<string>​ - done
        List<string> playerItems = ["Health Potion", "Mana Potion", "Iron Sword", "Leather Armour", "Magic Scroll"];

        // Store player stats in an int[] array (e.g. health, mana, strength)​ - done
        // I'm thinking 0: health, 1: Mana (quanitified magical energy resource), 2: strength
        int[] playerStats = [100, 50, 15];

        bool gameIsRunning = true;
        while (gameIsRunning)
        {
            GameMenu();

            // Contain an example of handling invalid inputs using try/catch blocks​ - done
            try
            {
                Console.Write("\nPlease enter a choice from 1 - 5: ");
                int playerChoice = int.Parse(Console.ReadLine()!);

                switch (playerChoice)
                {
                    case 1:
                        // View Inventory​
                        PlayerInventory(playerItems);
                        // Refactor - done
                        break;

                    case 2:
                        // Use an Item​
                        ChooseItem(playerItems, playerStats);
                        // Refactor - done
                        break;

                    case 3:
                        // View Stats​
                        ViewPlayerStats(playerName, playerStats);
                        // Refactor - done
                        break;

                    case 4:
                        // Take Damage​
                        TakeDamage(playerStats);
                        // Refactor - done
                        break;

                    case 5:
                        // Exit Game​
                        Console.WriteLine("Goodbye!");
                        gameIsRunning = false;
                        break;
                    default:
                        Console.WriteLine("Please enter a valid choice");
                        break;
                }
            }


            catch (FormatException ex) { Console.WriteLine($"There is an error: " + ex.Message); }
            catch (Exception ex)
            {
                Console.WriteLine($"An unexpected error occurred: {ex.Message}");
            }
            // Keep user informed that game is still running after a choice has been made
            if (gameIsRunning)
            {
                Console.WriteLine("\nPress any key to continue...");
                Console.ReadKey();
                Console.Clear();
            }
        }
    }
    static void GameMenu()
    {
        Console.WriteLine("============== MAIN MENU ============\n");
        Console.WriteLine("1. View Inventory");
        Console.WriteLine("2. Choose an Item");
        Console.WriteLine("3. View Stats");
        Console.WriteLine("4. Take Damage");
        Console.WriteLine("5. Exit Game");
        Console.WriteLine("\n=====================================");
    }
    static void PlayerInventory(List<string> inventory)
    {
        // Check if inventory is empty
        Console.WriteLine("View Inventory");
        if (inventory.Count == 0)
        {
            Console.WriteLine("Sorry, your inventory is empty.");
            return;
        }

        for (int i = 0; i < inventory.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {inventory[i]}");
        }
        Console.WriteLine($"Total inventory items: {inventory.Count}");
    }
    static void ChooseItem(List<string> inventory, int[] playerStats)
    {
        Console.WriteLine("Choose an Item");
        // What happens if inventory it empty
        if (inventory.Count == 0)
        {
            Console.WriteLine("\nYour inventory is empty!");
            return;
        }
        // ["Health Potion", "Mana Potion", "Iron Sword", "Leather Armour", "Magic Scroll"];
        // Use the indices to get item from inventory????
        // Can I view the inventory from here

        PlayerInventory(inventory);

        try
        {
            Console.WriteLine("Choose an item you want to use: ");
            int itemIndex = int.Parse(Console.ReadLine()!) - 1;  // Minus 1 because index starts from 0

            if (itemIndex >= 0 && itemIndex < inventory.Count)
            {
                string usedItem = inventory[itemIndex];

                // Add effects to user
                if (usedItem.Contains("Health Potion"))
                {

                    playerStats[0] = Math.Min(playerStats[0] + 30, 100);

                    Console.WriteLine($"You used {usedItem}. Your health has increased by 30, you know have health: {playerStats[0]}");
                }
                else if (usedItem.Contains("Mana Potion"))
                {
                    playerStats[1] = Math.Min(playerStats[1] + 20, 100);  // Returns the smaller of 2 integers (100 is max mana)
                    Console.WriteLine($"You used {usedItem}. Your mana has increased by 20! Mana is now {playerStats[1]}");
                }
                else if (usedItem.Contains("Iron Sword"))
                {
                    Console.WriteLine("You swung your Iron Sword!");
                }
                else if (usedItem.Contains("Leather Armour"))
                {
                    Console.WriteLine("You wore your Leather Armour.  Your defense has increased!");
                }
                else if (usedItem.Contains("Magic Scroll"))
                {
                    playerStats[2] += 5;
                    Console.WriteLine($"You read the Magic Scroll.  Your strength has increased by 5.  Current strength: {playerStats[2]}");
                }
                else
                {
                    Console.WriteLine($"You used {usedItem}");
                }
                // Figure out how to remove from inventory
                inventory.RemoveAt(itemIndex);
            }
            else
            {
                Console.WriteLine("Invalid item number.");
            }
        }
        catch (FormatException ex)
        {
            Console.WriteLine($"Error occured : {ex.Message}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"This error occured: {ex.Message}");
        }
    }

    static void ViewPlayerStats(string playerName, int[] playerStats)
    {
        //   int[] playerStats = [100, 50, 15];
        // Console.WriteLine("View Stats");
        Console.WriteLine($"======= {playerName.ToUpper()}'s STATS =======\n");
        Console.WriteLine($"Health: {playerStats[0]}");
        Console.WriteLine($"Mana: {playerStats[1]}");
        Console.WriteLine($"Strength: {playerStats[2]}\n");
    }

    static void TakeDamage(int[] playerStats)
    {
        try
        {
            Console.WriteLine("How much damage would you like get (0 - 100): ");
            int damage = int.Parse(Console.ReadLine()!);

            if (damage < 0)
            {
                throw new ArgumentException("Damage cannot be negative!");
            }
            // Decrease health of player when damage is inflicted
            playerStats[0] -= damage;

            if (playerStats[0] <= 0)
            {
                Console.WriteLine($"You took {damage} damage and have been defeated! Game over!");
                playerStats[0] = 0;
            }
            else
            {
                Console.WriteLine($"You took {damage} damage! Health is now: {playerStats[0]}");
            }
        }
        catch (FormatException ex)
        {
            Console.WriteLine($"Please enter a valid number: {ex.Message}");
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine($"The following error occured: {ex.Message}");
        }
    }
}
