using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using System;

namespace mantisbt_aqa_oct.checkup_tests
{
    [TestFixture]
    public class GoogleTests
    {
        private IWebDriver driver;

        [SetUp]
        public void Setup()
        {
            driver = new ChromeDriver();
            driver.Manage().Window.Maximize();
            driver.Manage().Timeouts().ImplicitWait = TimeSpan.FromSeconds(10);
        }

        [Test]
        public void OpenGoogle_CheckTitle()
        {
            // Переходим на Google
            driver.Navigate().GoToUrl("https://www.google.com");

            // Проверяем заголовок
            string title = driver.Title;
            Console.WriteLine($"Заголовок страницы: {title}");

            Assert.That(title, Does.Contain("Google"));
            Console.WriteLine("✅ Google открылся - тест прошел!");
        }

        [Test]
        public void SearchTest()
        {
            // Переходим на Google
            driver.Navigate().GoToUrl("https://www.google.com");

            // Находим поле поиска и вводим текст
            IWebElement searchBox = driver.FindElement(By.Name("q"));
            searchBox.SendKeys("автотесты C#");
            searchBox.SendKeys(Keys.Enter);

            // Ждем результаты
            Thread.Sleep(2000);

            // Проверяем что есть результаты
            IWebElement results = driver.FindElement(By.Id("search"));
            Assert.That(results.Displayed, Is.True);
            Console.WriteLine("✅ Поиск сработал - тест прошел!");
        }

        [TearDown]
        public void Teardown()
        {
            driver.Quit();
            Console.WriteLine("🚗 Браузер закрыт");
        }
    }
}