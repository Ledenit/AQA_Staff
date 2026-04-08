using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Interactions;
using OpenQA.Selenium.Support.UI;
using SeleniumExtras.WaitHelpers;

namespace AQA_Staff;

// 1. Структура теста — есть Setup и Teardown, авторизация вынесена в отдельный метод
// 2. Переиспользование кода — повторяющиеся блоки вынесены в отдельные методы
// 3. Нет лишних UI-действий — например, используем переход по URL вместо клика по кнопкам меню,  если этого не требуется для проверки в рамках теста
// 4. Понятные сообщения в ассертах — при падении теста сразу ясно, что пошло не так
// 5. Человекочитаемые названия тестов — проверяющий понимает, что именно тестируется
// 6. Уникальные локаторы — используются там, где это возможно
// 7. Явные или неявные ожидания — тесты не падают из-за гонки с интерфейсом

public class Tests
{
    public IWebDriver driver;
    public WebDriverWait wait;

    [SetUp]
    public void Setup()
    {
        driver = new ChromeDriver();
        driver.Manage().Timeouts().ImplicitWait = TimeSpan.FromMilliseconds(5000);
        wait = new WebDriverWait(driver, TimeSpan.FromSeconds(5));
    }

    [TearDown]
    public void TearDown()
    {
        driver.Quit();
        driver.Dispose();
    }

    private void Auth()
    {
        driver.Navigate().GoToUrl("https://staff-testing.testkontur.ru/");

        var login = driver.FindElement(By.Id("Username"));
        login.SendKeys("georgijkabickij1@gmail.com");

        var password = driver.FindElement(By.Id("Password"));
        password.SendKeys("vFrxeDf8PiZ5HZX!");

        var enter = driver.FindElement(By.Name("button"));
        enter.Click();

        wait.Until(ExpectedConditions.UrlToBe("https://staff-testing.testkontur.ru/news"));
    }

    [Test]
    public void AuthTest()
    {
        Auth();

        Assert.That(
            driver.Url,
            Is.EqualTo("https://staff-testing.testkontur.ru/news"),
            $"Авторизация не удалась. Ожидался URL: {"https://staff-testing.testkontur.ru/news"}, но текущий: {driver.Url}"
        );
    }

    [Test]
    public void NavigateMenuElements()
    {
        Auth();

        var sidebarMenuButton = driver.FindElement(
            By.CssSelector("[data-tid='SidebarMenuButton']")
        );
        sidebarMenuButton.Click();

        wait.Until(
            ExpectedConditions.ElementIsVisible(By.CssSelector("[data-tid='SidePage__root']"))
        );

        var comunity = driver.FindElement(
            By.CssSelector("[data-tid='SidePage__root'] [data-tid='Community']")
        );
        comunity.Click();

        wait.Until(ExpectedConditions.UrlToBe("https://staff-testing.testkontur.ru/communities"));
        var titlePageElement = driver.FindElement(By.CssSelector("[data-tid='Title']"));

        Assert.That(
            titlePageElement.Text,
            Does.Contain("Сообщества"),
            "Переход на страницу через бургер не удался. НЕ смогли найти заголовок Сообщества"
        );
    }

    [Test]
    public void SearchTest()
    {
        Auth();

        var search = driver.FindElement(By.CssSelector("[data-tid='SearchBar']"));
        search.Click();

        var searchInput = driver.FindElement(
            By.CssSelector(
                "[placeholder='Поиск сотрудника, подразделения, сообщества, мероприятия']"
            )
        );
        searchInput.SendKeys("Кабицкий Георгий Станиславович");

        Assert.That(
            searchInput.GetDomProperty("value"),
            Does.Contain("Кабицкий Георгий Станиславович"),
            "Поле поиска не содержит введенное значение"
        );
    }

    [Test]
    public void CommunitiesFilterChangesUrlAndButtonText()
    {
        Auth();

        driver.Manage().Window.Size = new System.Drawing.Size(800, 600);
        driver.Navigate().GoToUrl("https://staff-testing.testkontur.ru/communities");

        var dropdownButton = wait.Until(
            ExpectedConditions.ElementToBeClickable(
                By.CssSelector("[data-tid='PageHeader'] [data-tid='PopupMenu__caption'] button")
            )
        );
        dropdownButton.Click();

        var popupContent = wait.Until(
            ExpectedConditions.ElementIsVisible(By.CssSelector("[data-tid='PopupContent']"))
        );

        var moderatorLink = popupContent.FindElement(
            By.CssSelector("a[href*='activeTab=isAdministrator']")
        );
        moderatorLink.Click();

        wait.Until(ExpectedConditions.UrlContains("activeTab=isAdministrator"));

        var updatedDropdownButton = wait.Until(
            ExpectedConditions.ElementIsVisible(
                By.CssSelector("[data-tid='PageHeader'] [data-tid='PopupMenu__caption'] button")
            )
        );

        Assert.That(
            updatedDropdownButton.Text,
            Does.Contain("Я модератор"),
            "Текст кнопки фильтра не обновился после выбора пункта Я модератор"
        );
    }

    [Test]
    public void DepartmentLinkNavigatesToCorrectUrl()
    {
        Auth();

        driver.Navigate().GoToUrl("https://staff-testing.testkontur.ru/company");

        var departmentList = wait.Until(
            ExpectedConditions.ElementIsVisible(By.CssSelector("[data-tid='DepartmentList']"))
        );

        var firstDepartmentLink = departmentList.FindElement(
            By.CssSelector("[data-tid='Item'] [data-tid='Link']")
        );

        string expectedUrl = firstDepartmentLink.GetDomProperty("href");
        firstDepartmentLink.Click();

        wait.Until(ExpectedConditions.UrlToBe(expectedUrl));

        Assert.That(
            driver.Url,
            Is.EqualTo(expectedUrl),
            $"Переход в подразделение не удался. Ожидался URL: {expectedUrl}, но текущий: {driver.Url}"
        );
    }
}
