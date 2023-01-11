using OpenQA.Selenium;
using System;
using System.Collections.Generic;
using System.IO.Pipes;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace TOCI_III_Project
{
    public class ProductPage : BaseClass
    {
        By cartProduct = By.ClassName("inventory_item_name");
        By cartProductQty = By.ClassName("cart_item");

        List<string> getProduct()
        {
            List<string> names = new List<string>();

            try
            {
                IReadOnlyCollection<IWebElement> cartItems = driver.FindElements(cartProductQty);
                int numCartItems = cartItems.Count;
                Console.WriteLine("Number of cart items: " + numCartItems);

                IReadOnlyCollection<IWebElement> itemNames = driver.FindElements(cartProduct);
                foreach (IWebElement itemName in itemNames)
                {
                    names.Add(itemName.Text);
                }
                return names;
            }
            catch (NoSuchElementException)
            {
                return names;
            }
        }
       
        public void AddProduct()
        {

            //capture element
            By addProduct01 = By.Id("add-to-cart-sauce-labs-backpack");
            By addProduct02 = By.Id("add-to-cart-sauce-labs-bike-light");
            By addProduct03 = By.Id("add-to-cart-sauce-labs-bolt-t-shirt");
            By cart = By.ClassName("shopping_cart_link");


            driver.FindElement(addProduct01).Click();
            driver.FindElement(addProduct02).Click();
            driver.FindElement(addProduct03).Click();
            driver.FindElement(cart).Click();

            List<string> myNames = getProduct();
            Console.WriteLine("Item names: ");
            if(myNames.Count > 0)
            {
                foreach (string name in myNames)
                {
                    Console.WriteLine(name);
                }
            }
            else
            {
                Console.WriteLine("No Item in my Cart");
            }


        }
 
    }
}
