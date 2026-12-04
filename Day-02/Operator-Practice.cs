     //operation....
            int mark1, mark2;
            Console.Write("enter mark11:");
            mark1 = Convert.ToInt32( Console.ReadLine());
            Console.Write("enter mark12:");
            
            mark2 = Convert.ToInt32(Console.ReadLine());


            Console.WriteLine("add: "+(mark1 + mark2));
            Console.WriteLine("sub: "+ (mark1 - mark2));
            Console.WriteLine("multiplication: "+( mark1 * mark2));
            Console.WriteLine("division: "+( mark1 / mark2));
            Console.WriteLine("moduler :" +(mark1 % mark2));
            Console.ReadLine();*/
             string firstname,secondname,username;
            Console.WriteLine("enter your first name");
            firstname = Console.ReadLine();
            Console.WriteLine("enter your second name");
              
            secondname = Console.ReadLine();
            username = firstname + secondname;
            Console.WriteLine("username:" + username);
            Console.ReadLine();
