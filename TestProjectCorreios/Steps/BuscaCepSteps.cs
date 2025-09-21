using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using TechTalk.SpecFlow;
using System;
using System.Threading;

namespace CorreiosAutomationOK.Tests.Steps
{
    [Binding]
    public class CorreiosSteps
    {
        private IWebDriver driver;

        [BeforeScenario]
        public void Setup()
        {
            var options = new ChromeOptions();
            options.AddArgument("--start-maximized");
            driver = new ChromeDriver(options);
        }

        [AfterScenario]
        public void TearDown()
        {
            driver.Quit();
        }

        [Given(@"que eu acesso o site dos correios")]
        public void GivenQueEuAcessoOSiteDosCorreios()
        {
            driver.Navigate().GoToUrl("https://buscacepinter.correios.com.br/app/endereco/index.php");
        }

        [Given(@"que eu acesso a página de rastreamento")]
        public void GivenQueEuAcessoAPaginaDeRastreamento()
        {
            driver.Navigate().GoToUrl("https://www2.correios.com.br/sistemas/rastreamento/");
        }

        [When(@"eu procuro pelo CEP ""(.*)""")]
        public void WhenEuProcuroPeloCEP(string cep)
        {
            var input = driver.FindElement(By.Id("endereco"));
            input.Clear();
            input.SendKeys(cep);
        }

        [When(@"digito o captcha manualmente")]
        public void WhenDigitoOCaptchaManual()
        {
            Console.WriteLine("Digite o CAPTCHA manualmente...");
            Thread.Sleep(15000);
        }

        [When(@"clico em Buscar")]
        public void WhenClicoEmBuscar()
        {
            driver.FindElement(By.Id("btn_pesquisar")).Click();
            Thread.Sleep(3000); // espera rápida
        }

        [When(@"eu procuro pelo código ""(.*)""")]
        public void WhenEuProcuroPeloCodigo(string codigo)
        {
            Thread.Sleep(3000);
            var rastInput = driver.FindElement(By.CssSelector("input#objeto"));
            rastInput.Clear();
            rastInput.SendKeys(codigo);
            Thread.Sleep(15000);
            driver.FindElement(By.XPath("//button[@id='b-pesquisar']")).Click();
            Thread.Sleep(3000);
        }

        [Then(@"devo ver a mensagem ""(.*)""")]
        public void ThenDevoVerAMensagem(string mensagem)
        {
            Assert.IsTrue(driver.PageSource.Contains(mensagem));
        }

        [Then(@"devo ver o resultado ""(.*)""")]
        public void ThenDevoVerOResultado(string resultado)
        {
            Assert.IsTrue(driver.PageSource.Contains(resultado));
        }
    }
}
