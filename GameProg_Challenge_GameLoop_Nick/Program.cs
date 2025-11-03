using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Threading;

namespace GameProg_Challenge_GameLoop_Nick
{
    internal class Program
    {
        // keep track of if game is playing
        static bool isPlaying = true;

        // keep track of user's WASD input
        static int horizontalInput = 0;
        static int verticalInput = 0;

        // gamestate
        static int verticalPos = 0;
        static int horizontalPos = 0;
        static int sharkverticalPos = 20;
        static int sharkhorizontalPos = 20;
        static int tickMs = 17; //approximately 60 fps

        //        static char[,] map = //this is how you write a 2D array of char. char is the array, [,] means a rectangular array.
        //{
        //            { '-', '-', '-', '-', '-', '-', '-', '-', '-', '-', '-', '-', '-', },   // this is what that looks like.
        //            { '-', '-', '-', '-', '-', '-', '-', '-', '-', '-', '-', '-', '-', },   // 10 horizontally, 10 vertically
        //            { '-', '-', '-', '-', '-', '-', '-', '-', '-', '-', '-', '-', '-', },
        //            { '~', '~', '~', '~', '~', '~', '~', '~', '~', '-', '-', '-', '~', },
        //            { '~', '~', '~', '~', '~', '~', '~', '~', '~', '-', '-', '-', '~', },
        //            { '~', '~', '~', '~', '~', '~', '~', '~', '~', '-', '-', '-', '~', },
        //            { '-', '-', '-', '-', '-', '-', '-', '-', '-', '-', '-', '-', '-', },
        //            { '-', '-', '-', '-', '-', '-', '-', '-', '-', '-', '-', '-', '-', },
        //            { '-', '-', '-', '-', '-', '^', '^', '-', '-', '^', '^', '-', '-', },
        //            { '-', '-', '-', '-', '-', '-', '-', '-', '-', '-', '-', '-', '-', },
        //            { '-', '-', '-', '-', '-', '-', '-', '-', '-', '-', '-', '-', '-', },
        //        };

        static void Main(string[] args)
        {
            Console.CursorVisible = false;

            // game Loop 
            while (isPlaying)
            {
                ProcessInput(); // keys, gamepad, wii fit balance board
                Update(); // update game state: player, enemy, etc. 
                Draw(); // draw the game based on the game state

                Thread.Sleep(tickMs); // give the game a constant tick rate
                

                //GameOver();
            }
        }
        static void ProcessInput()
        {
            horizontalInput = 0;
            verticalInput = 0;

            if (!Console.KeyAvailable)
            {
                return;     // normally the game pauses for console.readkey but using this, makes it so that the game skips the wait all together.
            }

            ConsoleKeyInfo inputKey = Console.ReadKey(true);

            if (inputKey.Key == ConsoleKey.A) horizontalInput -= 1;

            if (inputKey.Key == ConsoleKey.D) horizontalInput += 1;

            if (inputKey.Key == ConsoleKey.W) verticalInput -= 1;

            if (inputKey.Key == ConsoleKey.S) verticalInput += 1;

            if (inputKey.Key == ConsoleKey.Q) isPlaying = false;
        }

        static void Update()
        {
            // this is the player's position.
            verticalPos += verticalInput;
            horizontalPos += horizontalInput;

            verticalPos = Math.Max(0, Math.Min(verticalPos, 30 - 1));
            horizontalPos = Math.Max(0, Math.Min(horizontalPos, 120 - 1));
                //Math.Max
                //Math.min

            // this is how we'll handle the shark's position
            if (sharkverticalPos < verticalPos)
            {
                sharkverticalPos += 1;
            }
            else if (sharkverticalPos > verticalPos)
            {
                sharkverticalPos -= 1;
            }

            if (sharkhorizontalPos < horizontalPos)
            {
                sharkhorizontalPos += 1;
            }
            else if (sharkhorizontalPos > horizontalPos)
            {
                sharkhorizontalPos -= 1;
            }
        }
        static void Draw()
        {
            Console.Clear();

            Console.SetCursorPosition(0, 0);
            //Console.WriteLine("Horizontal position: " + horizontalPos + "       ");
            //Console.WriteLine("Vertical position: " + verticalPos + "      ");
            DrawPlayer(horizontalPos, verticalPos);

            DrawShark(sharkhorizontalPos, sharkverticalPos);

            Console.BackgroundColor = ConsoleColor.Blue;

        }

        static void DrawPlayer(int x, int y)
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.BackgroundColor = ConsoleColor.Blue;
            Console.SetCursorPosition(x, y);
            Console.Write('0');
            Console.ResetColor();
        }

        static void DrawShark(int x, int y)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.BackgroundColor = ConsoleColor.Blue;
            Console.SetCursorPosition(x, y);
            Console.Write('^');
            Console.ResetColor();
        }

        static void GameOver()
        {
            if (sharkverticalPos == verticalPos && sharkhorizontalPos == horizontalPos)
            {
                Console.Clear();
                Console.WriteLine("Game Over");
                Thread.Sleep(3000);
                isPlaying = false;
            }
        }
    }
}

//The shark automatically moves towards the player 
//The shark is allowed to move diagonally 
//If the shark touches the player, a game over screen is displayed
//The background of the game map is rendered as solid blue (you may choose the size) 
//The player and the shark both cannot go out of the bounds of the map 
//Technical Specifications: 

//The game uses a game loop
//The following methods are implemented:
//ProcessInput()
//Update()
//Draw()
//NOTES:

//The game is allowed to flicker
//Try to adjust the frame time so that it feels like a real-time game. 



