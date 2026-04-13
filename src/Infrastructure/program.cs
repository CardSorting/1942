using System;
using Domain;
using Infrastructure;

namespace Infrastructure
{
    public static class Program
    {
        public static void Main()
        {
            using (var game = new Game1())
            {
                game.Run();
            }
        }
    }
}
