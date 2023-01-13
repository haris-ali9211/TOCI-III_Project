using Microsoft.VisualStudio.TestTools.UnitTesting;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using System;

namespace TOCI_III_Project
{
    [TestClass]
    public class UnitTest1
    {
        BaseClass baseClass = new BaseClass();
        LoginPage loginpage = new LoginPage();
        ProductPage productPage =  new ProductPage();

        string valid_user = "standard_user";
        string valid_password = "secret_sauce";

        string in_valid_user = "user123";
        string in_valid_password = "password";

        string locked_out_user = "locked_out_user";

        //[TestMethod]
        //[TestCategory("Login_Positive")]
        //public void TestCase_001()
        //{
        //    baseClass.SeleniumInit();
        //    loginpage.LoginPositive(valid_user, valid_password);
        //    baseClass.CloseIt();
        //}

        //[TestMethod]
        //[TestCategory("Prodict_Adding")]
        //public void TestCase_002()
        //{
        //    baseClass.SeleniumInit();
        //    loginpage.LoginPositive(valid_user, valid_password);
        //    baseClass.SeleniumInit();
        //    productPage.CheckProduct();
        //    baseClass.CloseIt();
        //}

        [TestMethod]
        [TestCategory("RandomAddProduct")]
        public void Testcase_001()
        {
            Console.WriteLine("RandomAddProduct");
            baseClass.SeleniumInit();
            loginpage.LoginPositive(valid_user, valid_password);
            productPage.RandomProductAdding(4);
            baseClass.CloseIt();
        }

        [TestMethod]
        [TestCategory("RandomRemoveProduct")]
        public void Testcase_002()
        {
            Console.WriteLine("RandomRemoveProduct");
            baseClass.SeleniumInit();
            loginpage.LoginPositive(valid_user, valid_password);
            productPage.RandomProductAdding(4);
            productPage.RandomProductRemoving();
            baseClass.CloseIt();
        }

        [TestMethod]
        [TestCategory("ProductCartCheckingInDiffertUser")]
        public void Testcase_003()
        {
            Console.WriteLine("ProductCartCheckingInDiffertUser ");
            baseClass.SeleniumInit();
            loginpage.LoginPositive(valid_user, valid_password);
            productPage.RandomProductAdding(4);
            productPage.ProductCartCheckingInDiffertUser();
            baseClass.CloseIt();
        }

        [TestMethod]
        [TestCategory("ProductsCheckAfterOrdering")]
        public void Testcase_004()
        {
            Console.WriteLine("ProductsCheckAfterOrdering");
            baseClass.SeleniumInit();
            loginpage.LoginPositive(valid_user, valid_password);
            productPage.RandomProductAdding(4);
            productPage.ProductsCheckAfterOrdering("haris", "ali", "32342");
            baseClass.CloseIt();
        }

        [TestMethod]
        [TestCategory("FormatingOfProductFromA_Z")]
        public void Testcase_005()
        {
            Console.WriteLine("FormatingOfProductFromA_Z");
            baseClass.SeleniumInit();
            loginpage.LoginPositive(valid_user, valid_password);
            productPage.FormatingOfProductFromA_Z();
            baseClass.CloseIt();
        }

        [TestMethod]
        [TestCategory("FormatingOfProductFromZ_A")]
        public void Testcase_006()
        {
            Console.WriteLine("FormatingOfProductFromZ_A");
            baseClass.SeleniumInit();
            loginpage.LoginPositive(valid_user, valid_password);
            productPage.FormatingOfProductFromZ_A();
            baseClass.CloseIt();
        }

        [TestMethod]
        [TestCategory("FormatingOfProductByPriceHightoLow")]
        public void Testcase_007()
        {
            Console.WriteLine("FormatingOfProductByPriceHightoLow");
            baseClass.SeleniumInit();
            loginpage.LoginPositive(valid_user, valid_password);
            productPage.FormatingOfProductByPriceHightoLow();
            baseClass.CloseIt();
        }

    }
}
