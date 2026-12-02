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
       
        Target target1 = new Target();

        Target target2 = new Target();

        Target[] targets = new Target[3];

        public void Setup()
        {
            Window.SetSize(800, 600);
            Window.SetTitle("Target Practice!");

            target1.SetUp();

            target1.y = 100;

            target2.SetUp();

            target2.y = 350;

            for (int i = 0; i < targets.Length; i++)
            {

                targets[i] = new Target();

                targets[i].SetUp();
                targets[i].y = 100 + 15 * i; 

            }


        }

        /// <summary>
        ///     Update runs every frame.
        /// </summary>
        public void Update()
        {

            Window.ClearBackground(Color.OffWhite);


            for (int i = 0; i < targets.Length; i++)
            {

                targets[i].Update();
                

            }


            //target1.Update();

            //target2.Update();

        }
    }

}
