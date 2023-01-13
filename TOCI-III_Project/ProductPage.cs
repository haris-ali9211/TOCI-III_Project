using Microsoft.VisualStudio.TestTools.UnitTesting;
using OpenQA.Selenium;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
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
                    Console.WriteLine("-----------------------------------");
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
                            Console.WriteLine("-----------------------------------");
                            Console.WriteLine("Button is not found or already clicked");
                            Console.WriteLine("-----------------------------------");
                        }
                    }
                    Console.WriteLine("-----------------------------------");
                }
                else
                {
                    Console.WriteLine("-----------------------------------");
                    Console.WriteLine("Buttons are not found");
                    Console.WriteLine("-----------------------------------");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Test method threw exception: " + ex.ToString());
            }
            Console.WriteLine("-----------------------------------");
            Console.WriteLine("*Random Adding Product Test Completed");
            Console.WriteLine("-----------------------------------");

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
                        Console.WriteLine("-----------------------------------");
                        Console.WriteLine("Product removed");
                        Console.WriteLine("-----------------------------------");
                    }
                    else
                    {
                        Console.WriteLine("-----------------------------------");
                        Console.WriteLine("Remove button is not found");
                        Console.WriteLine("-----------------------------------");
                    }
                }
                else
                {
                    Console.WriteLine("-----------------------------------");
                    Console.WriteLine("Remove buttons are not found");
                    Console.WriteLine("-----------------------------------");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Test method threw exception: " + ex.ToString());
            }
            Console.WriteLine("-----------------------------------");
            Console.WriteLine("Random Remove Product Test Completed");
            Console.WriteLine("-----------------------------------");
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
                Console.WriteLine("-----------------------------------");
                Console.WriteLine("NUmber of product ==>" + " " + elementsUSer01.Count);
                Console.WriteLine("-----------------------------------");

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
                Console.WriteLine("-----------------------------------");
                Console.WriteLine("Test method threw exception: " + ex.ToString());
                Console.WriteLine("-----------------------------------");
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
                Console.WriteLine("-----------------------------------");
                Console.WriteLine("NUmber of product ==>" + " " + elementsUSer02.Count);
                Console.WriteLine("-----------------------------------");

                noOfProductForUser02 = elementsUSer02.Count;
            }
            catch (Exception ex)
            {
                Console.WriteLine("-----------------------------------");
                Console.WriteLine("Test method threw exception: " + ex.ToString());
                Console.WriteLine("-----------------------------------");
            }

            Assert.AreEqual(noOfProductForUser01, noOfProductForUser02, "TestCase Pass as different user have different Products in cart");

            if (elementsTextUser01.SequenceEqual(elementsTextUser02))
            {
                Console.WriteLine("-----------------------------------");
                Console.WriteLine("The two collections are equal.");
                Console.WriteLine("-----------------------------------");
            }
            else
            {
                Console.WriteLine("-----------------------------------");
                Console.WriteLine("The two collections are not equal.");
                Console.WriteLine("-----------------------------------");
            }
        }

        public void ProductsCheckAfterOrdering(string firstNametext, string SecondNametext, string zip)
        {
            By goToCart = By.ClassName("shopping_cart_link");
            By checkout = By.Name("checkout");
            By firstname = By.Id("first-name");
            By lastname = By.Id("last-name");
            By postalcode = By.Id("postal-code");
            By continueBtn = By.Id("continue");
            By finish = By.Id("finish");
            By backtoproducts = By.Id("back-to-products");

            driver.FindElement(goToCart).Click();


            IReadOnlyCollection<IWebElement> elements;
            try
            {
                By inventoryNames = By.XPath("//div[contains(@class,'inventory_item_name')]");

                elements = driver.FindElements(inventoryNames);

                Console.WriteLine("-----------------------------------");
                Console.WriteLine("NUmber of product ==>" + " " + elements.Count);
                Console.WriteLine("-----------------------------------");

                if (elements.Count > 0)
                {
                    Console.WriteLine("-----------------------------------");
                    Console.WriteLine("Inventory names:");
                    foreach (IWebElement element in elements)
                    {
                        Console.WriteLine(element.Text);
                    }
                    Console.WriteLine("-----------------------------------");
                }
                else
                {
                    Console.WriteLine("-----------------------------------");
                    Console.WriteLine("Inventory names are not found");
                    Console.WriteLine("-----------------------------------");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("-----------------------------------");
                Console.WriteLine("Test method threw exception: " + ex.ToString());
                Console.WriteLine("-----------------------------------");
            }

            driver.FindElement(checkout).Click();

            driver.FindElement(firstname).SendKeys(firstNametext);
            driver.FindElement(lastname).SendKeys(SecondNametext);
            driver.FindElement(postalcode).SendKeys(zip);

            driver.FindElement(continueBtn).Click();
            driver.FindElement(finish).Click();

            Console.WriteLine("Order completed");

            driver.FindElement(backtoproducts).Click();
            driver.FindElement(goToCart).Click();

            List<string> elementsText = new List<string>();

            try
            {
                By inventoryNames = By.XPath("//div[contains(@class,'inventory_item_name')]");

                elements = driver.FindElements(inventoryNames);
                foreach (IWebElement element in elements)
                {
                    elementsText.Add(element.Text);
                }

                if (elements.Count > 0)
                {

                    Console.WriteLine("Inventory names:");
                    Console.WriteLine("-----------------------------------");
                    foreach (IWebElement element in elements)
                    {
                        Console.WriteLine(element.Text);
                    }
                    Console.WriteLine("-----------------------------------");
                }
                else
                {
                    Console.WriteLine("-----------------------------------");
                    Console.WriteLine("Cart is Empty");
                    Console.WriteLine("-----------------------------------");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("-----------------------------------");
                Console.WriteLine("Test method threw exception: " + ex.ToString());
                Console.WriteLine("-----------------------------------");
            }

            Assert.AreEqual(0, elementsText.Count, "TestCase pass as after order no item have to found in cart");
        }

        public void FormatingOfProductFromA_Z()
        {
            By inventoryNames = By.XPath("//div[contains(@class,'inventory_item_name')]");
            By dropDown = By.ClassName("product_sort_container");

            IReadOnlyCollection<IWebElement> elements = driver.FindElements(inventoryNames);

            List<string> elementsText = new List<string>();
            Console.WriteLine("---------------------------------------");
            foreach (IWebElement element in elements)
            {
                elementsText.Add(element.Text);
                Console.WriteLine(element.Text);
            }
            Console.WriteLine("---------------------------------------");

            List<string> elementsTextSorted = new List<string>(elementsText);
            elementsTextSorted.Sort();


            bool isAlphabeticallyOrdered = elementsText.SequenceEqual(elementsTextSorted);

            if (isAlphabeticallyOrdered)
            {
                Console.WriteLine("-----------------------------------");
                Console.WriteLine("The list is alphabetically ordered.");
                Console.WriteLine("-----------------------------------");
            }
            else
            {
                Console.WriteLine("---------------------------------------");
                Console.WriteLine("The list is not alphabetically ordered.");
                Console.WriteLine("---------------------------------------");

            }

        }

        public void FormatingOfProductFromZ_A()
        {
            By inventoryNames = By.XPath("//div[contains(@class,'inventory_item_name')]");
            By dropDown = By.ClassName("product_sort_container");
            By optionZtoA = By.XPath("//*[@id=\"header_container\"]/div[2]/div[2]/span/select/option[2]");


            IReadOnlyCollection<IWebElement> elementBeforeSort = driver.FindElements(inventoryNames);

            List<string> formatElementsTextByMethod = new List<string>();

            foreach (IWebElement element in elementBeforeSort)
            {
                formatElementsTextByMethod.Add(element.Text);
            }

            formatElementsTextByMethod = formatElementsTextByMethod.OrderByDescending(x => x).ToList();



            foreach (string element in formatElementsTextByMethod)
            {
                Console.WriteLine(element);
            }

            Console.WriteLine("--------------------------");
            Console.WriteLine("Changing format from z - a");
            Console.WriteLine("--------------------------");

            driver.FindElement(dropDown).Click();
            driver.FindElement(optionZtoA).Click();

            IReadOnlyCollection<IWebElement> elementAfterSort = driver.FindElements(inventoryNames);

            List<string> formatElementsTextByBtn = new List<string>();

            foreach (IWebElement element in elementAfterSort)
            {
                formatElementsTextByBtn.Add(element.Text);
                Console.WriteLine($"{element.Text}");
            }

            bool isAlphabeticallyOrdered = formatElementsTextByMethod.SequenceEqual(formatElementsTextByBtn);

            if (isAlphabeticallyOrdered)
            {
                Console.WriteLine("----------------------------------------------------------");
                Console.WriteLine("test case pass as both format of product is same in format");
                Console.WriteLine("----------------------------------------------------------");
            }
            else
            {
                Console.WriteLine("------------------------------------------------------------");
                Console.WriteLine("test case failed as both format of product is same in format");
                Console.WriteLine("------------------------------------------------------------");
            }

        }

        public void FormatingOfProductByPriceHightoLow()
        {
            By priceElements = By.XPath("//div[contains(@class,'inventory_item_price')]");
            By dropDown = By.ClassName("product_sort_container");
            By optionHightoLow = By.XPath("//*[@id=\"header_container\"]/div[2]/div[2]/span/select/option[3]");
            By optionLowToHigh = By.XPath("//*[@id=\"header_container\"]/div[2]/div[2]/span/select/option[4]");
            IReadOnlyCollection<IWebElement> elements = driver.FindElements(priceElements);

            //Extracting prices from element texts
            List<string> prices = new List<string>();
            Console.WriteLine("----------------");
            Console.WriteLine("Before Formating");
            Console.WriteLine("----------------");
            foreach (IWebElement element in elements)
            {
                prices.Add(element.Text);
                Console.WriteLine(element.Text);
            }
            //Removing $ sign from prices
            for (int i = 0; i < prices.Count; i++)
            {
                prices[i] = prices[i].Replace("$", "");
            }
            //Converting prices to decimal
            List<decimal> pricesDecimal = prices.Select(s => decimal.Parse(s)).ToList();

            driver.FindElement(dropDown).Click();
            driver.FindElement(optionLowToHigh).Click();

            //Sorting prices in descending order
            Console.WriteLine("---------------------------");
            Console.WriteLine("After Formating High To Low");
            Console.WriteLine("---------------------------");
            pricesDecimal.Sort((x, y) => y.CompareTo(x));
            foreach (decimal element in pricesDecimal)
            {
                Console.WriteLine(element);
            }


            driver.FindElement(dropDown).Click();
            driver.FindElement(optionHightoLow).Click();

            //Sorting prices in ascending order
            Console.WriteLine("---------------------------");
            Console.WriteLine("After Formating Low To High");
            Console.WriteLine("---------------------------");
            pricesDecimal.Sort((x, y) => x.CompareTo(y));
            foreach (decimal element in pricesDecimal)
            {
                Console.WriteLine(element);
            }
        }

    }
}