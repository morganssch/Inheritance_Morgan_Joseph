using System;
using System.Collections.Generic;
using System.Diagnostics.Contracts;
using System.Linq;
using System.Reflection.Metadata.Ecma335;
using System.Text;
using System.Threading.Tasks;

namespace Inheritance_Morgan_Joseph
{
    abstract class Game // Abstract class cannot be instantiated, it can only be inherited from
    {
        public string ESRB { get; set; } // ESRB stands for Entertainment Software Rating Board, it is a rating system used to classify video games based on their content and age-appropriateness
        public string Title { get; set; } // Title of the game

        public Game(string esrb, string title) // Constructor to initialize the ESRB and Title properties
        {
            ESRB = esrb; // Assign the esrb parameter to the ESRB property
            Title = title; // Assign the title parameter to the Title property
        }

        public void PlayGame() // Method to simulate playing the game
        {
            Console.WriteLine($"{Title} is Starting"); // Print a message to the console indicating that the game is starting, using string interpolation to include the Title of the game
        }

        public abstract string Describe(); // Abstract method that must be implemented by any class that inherits from Game, it returns a string description of the game


    }
}
