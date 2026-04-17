using System.ComponentModel;
using System.ComponentModel.Design;
using System.Security.AccessControl;

namespace shopping_system
{
    internal class Program
    {
        static public List<string> cart = new List<string>();
        static public Dictionary<string, int> items = new Dictionary<string, int>()
        {
          {"IPhone ",50000 },
          {"Oppo" ,20000},
          {"Samsung" ,30000},

        };
        static Stack<string> stack = new Stack<string>();
        static void Main(string[] args)
        {


            while (true)
            {
                Console.WriteLine("1- Add item to cart");
                Console.WriteLine("2- View cart items");
                Console.WriteLine("3- Remove item from cart");
                Console.WriteLine("4- Checkout");
                Console.WriteLine("5- Undo last action");
                Console.WriteLine("6- Exit");

                Console.WriteLine("Enter your number choice :");
                int choice = Convert.ToInt32(Console.ReadLine());

                switch (choice)
                {
                    case 1:
                        Additem();
                        break;
                    case 2:
                        Viewcart();
                        break;
                    case 3:
                        Removeitem();
                        break;
                    case 4:
                        Checkout();
                        break;
                    case 5:
                        Undoaction();
                        break;
                    case 6:
                        Exit();
                        break;
                    default:
                        Console.WriteLine("this choice invalid please try again");
                        break;
                }

            }
        }

        private static void Additem()
        {
                Console.WriteLine("Available items");
                foreach (var  item in items)
                {
                    Console.WriteLine($"Item:{item.Key} , Price :{item.Value}");
                }
                Console.WriteLine("enter product name:");
                string itemm = Console.ReadLine();

                if (items.ContainsKey(itemm))
                {
                    cart.Add(itemm);
                    stack.Push($"Item {itemm} added to cart");
                    Console.WriteLine($" Item {itemm} is added to cart");
                }
                else
                {

                    Console.WriteLine("item is not available");
                }
           
        }

        private static void Viewcart()
        {
            Console.WriteLine("your cart items :");
            if (cart.Any())
            {
                foreach (var item in cart )
                {
                    Console.WriteLine($"item : {item} ");
                }
            }
            else
            {
                Console.WriteLine("cart is empty");
            }
            
        }

        private static void Removeitem()
        {
            Viewcart();
            if ( cart .Any ())
            {
                Console.WriteLine("select item to remove");
                string removeitem = Console.ReadLine();
                if (cart.Contains(removeitem))
                {
                    cart.Remove(removeitem);
                    stack .Push($"removed item {removeitem} ");
                    Console.WriteLine($"item {removeitem} is removed");
                }
                else
                {

                    Console.WriteLine("cart doesnot contain this item");
                }

            }
        }

        private static List <Tuple<string, int>> GetCart()
        {
            var result = new List<Tuple<string, int>>();
            foreach (var item in cart)
            {
               // double price = 0;
                //bool foundItem = item.TryGetValue(item, out price);
                if (items.ContainsKey (item))
                {
                    result.Add (new Tuple<string, int>(item, items[item]));
                   
                }
            }
            return result;
        }
        private static void Checkout()
        {
            if ( cart.Any ())
            {
                double totalprice = 0;
                Console.WriteLine("your cart items are:");
                var itemsinCart = GetCart ();
                foreach (var item in itemsinCart)
                {
                    Console.WriteLine($"{ item.Item1} + = + { item.Item2}");
                    totalprice += item.Item2;
                }
                Console.WriteLine($"total price: {totalprice}");
                Console.WriteLine($"thank you for shopping us");

                cart.Clear();
                stack .Push("checkout");

                
            }
            else
            {
                Console.WriteLine(" cart is empty");
            }

        }

        private static void Undoaction()
        {
            if (stack .Count > 0)
            {
                string lastaction = stack .Pop();
                Console.WriteLine($"Undoing : {lastaction}");
                var actionArray = lastaction.Split();

                if (lastaction.Contains("added"))
                {
                    cart.Remove(actionArray[1]);
                }
                else if (lastaction.Contains("removed"))
                {
                    cart.Add(actionArray[1]);
                }
                else if (lastaction .Contains ("checkout"))
                {
                    Console.WriteLine("canot undo checkout");
                }

            else
             {
                    Console.WriteLine("no actions to undo");
             }


            }

        }


        private static void Exit()
        {
            Console.WriteLine("Goodbye");
            Environment.Exit(0);
        }

       

   


            
        
    }
}

