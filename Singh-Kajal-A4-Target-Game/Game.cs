// Include the namespaces (code libraries) you need below.
using System;
using System.Numerics;

// The namespace your code is in.
namespace MohawkGame2D
{
    /// <summary>
    ///     Your game code goes inside this class!
    /// </summary>
    public class Game
    {
           Target[] targets = new Target[100];

           int score = 0;



        public void Setup()
        {
            Window.SetSize(800, 600);
            Window.SetTitle("Target Practice!");

        

            for (int i = 0; i < targets.Length; i++)
            {

                targets[i] = new Target();

                targets[i].SetUp();
              
                targets[i].y = 50 + 150 * (i % 4); 



            }


        }

        /// <summary>
        ///     Update runs every frame.
        /// </summary>
        public void Update()
        {

            Window.ClearBackground(Color.OffWhite);

            Text.Draw("Score " + score .ToString(), new Vector2());



            for (int i = 0; i < targets.Length; i++)
            {

                targets[i].Update();

                if (targets[i].clicked == true)
                {
                     score = score + 1;
                    targets[i].clicked = false;

                }
            }





        }
    }

}
