using System;
using System.Collections.Generic;
using System.Text;

namespace testSystem.classes
{
    public record class User
    {
        public required string userName;
       public required string password;


        public bool ligonIn()
        {
            Console.WriteLine("Please enter your user name :");
            var userName = Console.ReadLine();
            Console.WriteLine("Please enter your user password :");
            var password = Console.ReadLine();

            if (this.userName == userName && this.password == password)
            {
                Console.WriteLine("Login successful! Starting the test...");
                return true;
            }
            return false;
            }
        }


}
