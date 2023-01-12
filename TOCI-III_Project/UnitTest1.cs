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
        public void Testcase_003()
        {
            baseClass.SeleniumInit();
            loginpage.LoginPositive(valid_user, valid_password);
            productPage.RandomProductAdding(4);
            baseClass.CloseIt();
        }

        [TestMethod]
        [TestCategory("RandomRemoveProduct")]
        public void Testcase_004()
        {
            baseClass.SeleniumInit();
            loginpage.LoginPositive(valid_user, valid_password);
            productPage.RandomProductAdding(4);
            productPage.RandomProductRemoving();
            baseClass.CloseIt();
        }

        [TestMethod]
        [TestCategory("ProductCartCheckingInDiffertUser")]
        public void Testcase_005()
        {
            baseClass.SeleniumInit();
            loginpage.LoginPositive(valid_user, valid_password);
            productPage.RandomProductAdding(4);
            productPage.ProductCartCheckingInDiffertUser();
            baseClass.CloseIt();
        }

        //[TestMethod]
        //[TestCategory("ProductsCheckAfterOrdering")]
        //public void Testcase_006()
        //{
        //    baseClass.SeleniumInit();
        //    loginpage.LoginPositive(valid_user, valid_password);
        //    productPage.RandomProductAdding(4);
        //    productPage.ProductCartCheckingInDiffertUser();
        //    baseClass.CloseIt();
        //}
    }
}
