using System.Data;
using System.Numerics;
using System.Runtime.Intrinsics.X86;

namespace MohawkGame2D
{
    public class Target
    {
        float x = 0.0f; // So that the speed float/function works as intended
        public float y = 0.0f;
        float speed = 100.0f;

        public void SetUp()
        {

            speed = (300);

            
        }


        public void Update()
        {
            //Draw "Targets"

            x += speed * Time.DeltaTime;


            Draw.FillColor = Color.Blue;

            Draw.Rectangle(x,y,130,100);

           

          
            if (x > 870) //SORT OF snaps back...
            {
                x = 0;
            }

            //Collisions here

            if (Input.GetMouseX() > x && Input.GetMouseX() < x + 130 && Input.GetMouseY() > y && Input.GetMouseY() < y + 100)
    
            {

                Draw.FillColor= Color.Red;
            }
            else
            {
                Draw.FillColor = Color.Blue;
            }

            Draw.Rectangle(x, y, 130, 100);



        }
    }
}
