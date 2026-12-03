namespace MohawkGame2D
{
    public class Target
    {
        float x = 0.0f; // So that the speed float/function works as intended
        public float y = 0.0f; //position can be altered within the array
        float speed = 100.0f;

        public bool clicked = false;

        bool visible = true;

        public void SetUp()
        { 
            speed = (450);

            x = Random.Float(-1000, -100);


        }


        public void Update()
        {
            //Draw "Targets"

            x += speed * Time.DeltaTime;


            Draw.FillColor = Color.Blue;

         // 
          //  if (x > 870) //SORT OF snaps back...
          //  {
          //      x = 0;
          //  }

            //Collisions here

            if (Input.GetMouseX() > x && Input.GetMouseX() < x + 130 && Input.GetMouseY() > y && Input.GetMouseY() < y + 100)

            {

                Draw.FillColor = Color.Red;
                if (Input.IsMouseButtonPressed(MouseButton.Left))
                {

                    clicked = true;
                    visible = false;

                }
            }


            else
            {
                Draw.FillColor = Color.Blue;
            }


            if (visible == true)
            {

                Draw.Rectangle(x, y, 130, 100);


            }

            



        }
    }
}
