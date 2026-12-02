using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Drawing;
using System.Net;
using System.Runtime.CompilerServices;
using System.Security.Cryptography;
using System.Transactions;
using System.Xml.Schema;
using Microsoft.VisualBasic;

class Assignment

{
    private static object ToLower;

    //Prison Escape

    public static void Main(string[] args)


    {

        string fet = "\u001b[1m";
        string normal = "\u001b[0m";

        string start = (fet + ("              == Welcome to Prison Escape ==") + normal);
        string introtext = @" 
        Feeling a bit sore and confused you wake up in what
        seems to be a prison cell. The party last night looks like
        it ended in disaster if this is where you got yourself.
        You look around the cell and see that its not empty. There 
        is a bed and a crate. You stand up and walk towards the 
        prison door but its locked. To find a way out of this cell 
        you will need to find some items.";

        Console.WriteLine(start);
        Console.WriteLine(introtext);

        Console.WriteLine(@"---------------------------------------------------------
                Press Enter to continue");
        Console.ReadLine();

        bool hasKey = (false);
        bool hasScrewdriver = (false);
        bool hasUniform = (false);
        bool endsearch = (false);

        int Alt1 = 1;
        int Alt2 = 2;
        int Alt3 = 3;
        int Alt4 = 4;

        do
        {
            Console.WriteLine("Choose option to search");

            String[] Alternatives = { " Under the bed\n", " Behind the loose brick\n", " Behind the crate\n", " End search" };

            Console.WriteLine(" " + Alt1 + Alternatives[0] + " " + Alt2 + Alternatives[1] + " " + Alt3 + Alternatives[2] + " " + Alt4 + Alternatives[3]);
            string svar = Console.ReadLine() ?? "";
            int Val = int.Parse(svar);

            Console.WriteLine(" You chose :" + Val);

            if (Val == 1)
            {
                hasKey = true;
                Console.WriteLine(" You just found a Key");
            }
            else if (Val == 2)
            {
                hasScrewdriver = true;
                Console.WriteLine("You found a Screwdriver");
            }
            else if (Val == 3)
            {
                hasUniform = true;
                Console.WriteLine(" You found the Uniform");
            }
            else if (Val == 4)
            {
                endsearch = true;
                break;
            }
            else
            {
                System.Console.WriteLine("Invalid choice");
            }

            Console.WriteLine("\n Do another search Y / N?");
            string repeat = Console.ReadLine() ?? "";
            if (repeat != "Y" && repeat != "y")
            {
                break;
            }


        }
        while (true);

        //string gotitem = "Key";
        //string gotitem2 = "Screwdriver";
        //string gotitem3 = "Uniform";
        
        System.Console.WriteLine("\n You now got these items : ");

        if (hasKey)
        {
            System.Console.WriteLine("Key");
        }
        else if (hasKey)
        {
            hasKey = false;
        }
        if (hasScrewdriver)
        {
            System.Console.WriteLine("Screwdriver");
        }
        else if (hasScrewdriver)
        {
            hasScrewdriver = false;
        }
        if (hasUniform)
        {
            System.Console.WriteLine("Uniform");
        }
        else if (hasUniform)
        {
            hasUniform = false;
        }
       
        

        System.Console.WriteLine("-----------------------------------------");

        bool celldoor = false;
        bool airvent = false;
        bool servicehatch = false;

        int option = 1;
        int option2 = 2;
        int option3 = 3;

        Console.WriteLine("Choose your escape route: ");

        String[] Choices = { " Try the cell door\n", " Through the air vent\n", " Down the service hatch\n" };

        Console.WriteLine(" " + option + Choices[0] + " " + option2 + Choices[1] + " " + option3 + Choices[2]);
        string answer = Console.ReadLine() ?? "";
        int selected = int.Parse(answer);

        Console.WriteLine(" You chose :" + selected);

        if (selected == 1)
        {
            System.Console.WriteLine("Trying the cell door");
            celldoor = true;
        }
        else if (selected == 2)
        {
            System.Console.WriteLine("Going through the air vent");
            airvent = true;
        }
        else if (selected == 3)
        {
            System.Console.WriteLine("Jumping down the serice hatch");
            servicehatch = true;
        }
        else if (selected >= 4)
        {
            System.Console.WriteLine("Invalid choice");
        }

        if (hasKey && celldoor && hasUniform)
        {
            System.Console.WriteLine("Well done ! You ecaped by unlocking the cell door and hide yourself as a guard");
        }
        else if (hasScrewdriver && airvent)
        {
            System.Console.WriteLine(" Congratulations! You successfully excaped through the air vent! ");
        }
        else if (hasKey && servicehatch && hasScrewdriver)
        {
            System.Console.WriteLine(" After some trouble you managed to open the service hatch and slite down to freedom.");
        }
        else
        {
            System.Console.WriteLine(" You are missing items, try again");
        }







        /*
        int gotitem = 1;
        int gotitem2 = 2;
        int gotitem3 = 3;
               
        String[] Itemsgot = {" Key\n", " Screwdriver\n", " Uniform\n", " "};

        Console.WriteLine(" " + gotitem + Itemsgot[0] + " " + gotitem2 + Itemsgot[1] + " " + gotitem3 + Itemsgot[2] + " ")*/





    }





}







