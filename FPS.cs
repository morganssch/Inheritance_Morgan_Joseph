using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Inheritance_Morgan_Joseph
{
    internal class FPS : Game //Created a class called FPS that inherits from the Game class, meaning it will have all the properties and methods of the Game class, and can also have its own unique properties and methods
    {
        public FPS(string esrb, string title) : base(esrb, title) // Constructor for the FPS class that takes in an ESRB rating and a title, and passes them to the base class (Game) constructor to initialize the ESRB and Title properties
        {
        }

        public override string Describe() // Override the Describe method from the Game class to provide a specific description for FPS games
        {
            return $"{Title} is a first-person shooter game with an ESRB rating of {ESRB}."; // Return a string that describes the game, including its title and ESRB rating, using string interpolation
        }
    }
}
