using System;
using System.Collections.Generic;
using System.Text;

namespace Constructors_Brown_Jeffrey
{
    internal class Game
    {
        //create fields
        public string title;
        public string genre;
        //make constructor with default parameters
        public Game(string title = "Unknown Title", string genre = "Casual")
        {
            //Set initial value for title and genre
            this.title = title;
            this.genre = genre;
        }
    }
}
