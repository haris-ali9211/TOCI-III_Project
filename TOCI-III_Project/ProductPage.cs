using Microsoft.VisualStudio.TestTools.UnitTesting;
using OpenQA.Selenium;
using System;
using System.Collections.Generic;
using System.IO.Pipes;
using System.Linq;
using System.Text;
using System.Threading;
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

        public void CheckProduct()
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
            if (myNames.Count > 0)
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

        public void RandomProductAdding(int clicks)
        {
            try
            {
                By productAdding = By.XPath("//button[contains(.,'Add to cart') and contains(@class,'btn_inventory')]");

                IReadOnlyCollection<IWebElement> buttons = driver.FindElements(productAdding);
                Console.WriteLine("Number of Buttons =>" + " " + buttons.Count);
                if (buttons.Count > 0)
                {
                    Random random = new Random();
                    HashSet<IWebElement> clickedButtons = new HashSet<IWebElement>();
                    for (int i = 0; i < clicks; i++)
                    {
                        IWebElement button = buttons.ElementAt(random.Next(buttons.Count));
                        if (button != null && !clickedButtons.Contains(button))
                        {
                            button.Click();
                            clickedButtons.Add(button);
                            Console.WriteLine("Button Clicked");
                        }
                        else
                        {
                            Console.WriteLine("Button is not found or already clicked");
                        }
                    }
                }
                else
                {
                    Console.WriteLine("Buttons are not found");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Test method threw exception: " + ex.ToString());
            }
            Console.WriteLine("*Random Adding Product Test Completed");
        }

        public void RandomProductRemoving()
        {
            By goToCart = By.ClassName("shopping_cart_link");
            driver.FindElement(goToCart).Click();

            try
            {
                By removeButtons = By.XPath("//button[contains(.,'Remove') and contains(@class,'cart_button')]");

                IReadOnlyCollection<IWebElement> buttons = driver.FindElements(removeButtons);

                if (buttons.Count > 0)
                {
                    Random random = new Random();
                    IWebElement button = buttons.ElementAt(random.Next(buttons.Count));
                    if (button != null)
                    {
                        button.Click();
                        Console.WriteLine("Product removed");
                    }
                    else
                    {
                        Console.WriteLine("Remove button is not found");
                    }
                }
                else
                {
                    Console.WriteLine("Remove buttons are not found");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Test method threw exception: " + ex.ToString());
            }
            Console.WriteLine("Random Remove Product Test Completed");
        }

        public void ProductCartCheckingInDiffertUser()
        {

            By goToCart = By.ClassName("shopping_cart_link");
            By menuBtn = By.Id("react-burger-menu-btn");
            By logOutBtn = By.XPath("//*[@id='logout_sidebar_link']");


            driver.FindElement(goToCart).Click();

            int noOfProductForUser01 = 0, noOfProductForUser02 = 0;
            IReadOnlyCollection<IWebElement> elementsUSer01, elementsUSer02;

            List<string> elementsTextUser01 = new List<string>();
            List<string> elementsTextUser02 = new List<string>();

            try
            {
                By inventoryNames = By.XPath("//div[contains(@class,'inventory_item_name')]");

                elementsUSer01 = driver.FindElements(inventoryNames);
                foreach (IWebElement element in elementsUSer01)
                {
                    elementsTextUser01.Add(element.Text);
                }

                Console.WriteLine("User01 login");
                Console.WriteLine("NUmber of product ==>" + " " + elementsUSer01.Count);
                noOfProductForUser01 = elementsUSer01.Count;

                //if (elements.Count > 0)
                //{
                //    Console.WriteLine("Inventory names:");
                //    foreach (IWebElement element in elements)
                //    {
                //        Console.WriteLine(element.Text);
                //    }
                //}
                //else
                //{
                //    Console.WriteLine("Inventory names are not found");
                //}
            }
            catch (Exception ex)
            {
                Console.WriteLine("Test method threw exception: " + ex.ToString());
            }

            driver.FindElement(menuBtn).Click();
            Thread.Sleep(5000);
            IWebElement button = driver.FindElement(logOutBtn);
            button.Click();

            Console.WriteLine("User02 login");
            LoginPage loginPage = new LoginPage();

            string valid_user2 = "problem_user";
            string valid_password2 = "secret_sauce";

            loginPage.LoginPositive(valid_user2, valid_password2);


            driver.FindElement(goToCart).Click();

            try
            {
                By inventoryNames = By.XPath("//div[contains(@class,'inventory_item_name')]");

                elementsUSer02 = driver.FindElements(inventoryNames);
                foreach (IWebElement element in elementsUSer02)
                {
                    elementsTextUser02.Add(element.Text);
                }

                Console.WriteLine("NUmber of product ==>" + " " + elementsUSer02.Count);
                noOfProductForUser02 = elementsUSer02.Count;

                //if (elements.Count > 0)
                //{
                //    Console.WriteLine("Inventory names:");
                //    foreach (IWebElement element in elements)
                //    {
                //        Console.WriteLine(element.Text);
                //    }
                //}
                //else
                //{
                //    Console.WriteLine("Inventory names are not found");
                //}
            }
            catch (Exception ex)
            {
                Console.WriteLine("Test method threw exception: " + ex.ToString());
            }

            Assert.AreEqual(noOfProductForUser01, noOfProductForUser02, "TestCase Pass as different user have different Products in cart");

            if (elementsTextUser01.SequenceEqual(elementsTextUser02))
            {
                Console.WriteLine("The two collections are equal.");
            }
            else
            {
                Console.WriteLine("The two collections are not equal.");
            }
        }

        public void ProductsCheckAfterOrdering()
        {
            By goToCart = By.ClassName("shopping_cart_link");
            By checkout = By.Name("checkout");
            By firstname = By.Id("first-name");
            By lastname = By.Id("last-name");
            By postalcode = By.Id("postal-code");
            By finish = By.Id("finish");
            By back-to-products= By.Id("back-to-products");



            By goToCart = By.ClassName("shopping_cart_link");
        }
    }
}
