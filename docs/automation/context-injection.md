# Context Injection

Reqnroll supports a very simple dependency framework that is able to instantiate and inject class instances for scenarios. This feature allows you to group the shared state in context classes, and inject them into every binding class that needs access to that shared state.

To use context injection:

1. Create your POCOs (plain old CLR object), simple .NET classes, representing the shared data.
2. Define them as constructor parameters in every binding class that requires them.
3. Save the constructor argument to instance fields, so you can use them in the step definitions.

Rules:

* The life-time of these objects is limited to a scenario's execution. 
* If the injected objects implement `IDisposable`, they will be disposed after the scenario is executed.
* The injection is resolved recursively, i.e. the injected class can also have dependencies. 
* Resolution is done using public constructors only. 
* If there are multiple public constructors, Reqnroll takes the first one.

The container used by Reqnroll can be customized, e.g. you can include object instances that have already been created, or modify the resolution rules. See the [](#advanced-options) section below for details.

## Examples

In the first example we define a POCO for holding the data of a person and use it in a _given_ and a _then_ step that are placed in different binding classes.

```{code-block} csharp
:caption: C# File

public class PersonData // the POCO for sharing person data
{ 
  public string FirstName;
  public string LastName;
}
```

```{code-block} csharp
:caption: Step Definition File

[Binding]
public class MyStepDefs
{
  private readonly PersonData personData;
  public MyStepDefs(PersonData personData) // use it as ctor parameter
  { 
    this.personData = personData;
  }
  
  [Given] 
  public void The_person_FIRSTNAME_LASTNAME(string firstName, string lastName) 
  {
    personData.FirstName = firstName; // write into the shared data
    personData.LastName = lastName;
    //... do other things you need
  }
}

[Binding]
public class OtherStepDefs // another binding class needing the person
{ 
  private readonly PersonData personData;
  public OtherStepDefs(PersonData personData) // ctor parameter here too
  { 
    this.personData = personData;
  }
  
  [Then] 
  public void The_person_data_is_properly_displayed() 
  {
    var displayedData = ... // get the displayed data from the app
      // read from shared data, to perform assertions
    Assert.AreEqual(personData.FirstName + " " + personData.LastName, 
      displayedData, "Person name was not displayed properly");
  }
}
```

The following example defines a context class to store referred books. The context class is injected into a binding class.

```{code-block} csharp
:caption: C# File

public class CatalogContext
{
    public CatalogContext()
    {
        ReferenceBooks = new ReferenceBookList();
    }

    public ReferenceBookList ReferenceBooks { get; set; }
}
```

```{code-block} csharp
:caption: Step Definition File

[Binding]
public class BookSteps
{
    private readonly CatalogContext _catalogContext;

    public BookSteps(CatalogContext catalogContext)
    {
        _catalogContext = catalogContext;
    }

    [Given(@"the following books")]
    public void GivenTheFollowingBooks(DataTable table)
    {
        foreach (var book in table.CreateSet<Book>())
        {
            SaveBook(book);
            _catalogContext.ReferenceBooks.Add(book.Id, book);
        }
    }
}
```

## Advanced options

The container used by Reqnroll can be customized, e.g. you can include object instances that have already been created, or modify the resolution rules. 

You can customize the container from a [plugin](../extend/plugins) or a before scenario [hook](hooks). The class customizing the injection rules has to obtain an instance of the scenario execution container (an instance of `BoDi.IObjectContainer`). This can be done through constructor injection (see example below).

The following example adds the Selenium web driver to the container, so that binding classes can specify `IWebDriver` dependencies (a constructor argument of type `IWebDriver`).

```{code-block} csharp
:caption: Hook File

[Binding]
public class WebDriverSupport
{
  private readonly IObjectContainer objectContainer;

  public WebDriverSupport(IObjectContainer objectContainer)
  {
    this.objectContainer = objectContainer;
  }

  [BeforeScenario]
  public void InitializeWebDriver()
  {
    var webDriver = new FirefoxDriver();
    objectContainer.RegisterInstanceAs<IWebDriver>(webDriver);
  }
}
```

### Inject a Playwright page for each scenario

A suite can reuse a running Chromium browser while giving each scenario its own Playwright context and page. In the hook below, `@browser` scenarios get a fresh context with independent cookies and storage. Step definition classes can request `IPage` in their constructors. The after hook closes the scenario context and disconnects its client, leaving the Chromium process and its original tabs available.

Install the `Microsoft.Playwright` package and set `TEST_BROWSER_CDP` to the browser-level CDP endpoint of a dedicated test browser. Keep the endpoint in your test runner's secret configuration. For a hosted Chromium instance, see the [virtual browser setup guide](https://cloudbrowser.tv/virtual-browser).

```{code-block} csharp
:caption: Playwright hooks for browser scenarios

using System;
using System.Threading.Tasks;
using Microsoft.Playwright;
using Reqnroll;
using Reqnroll.BoDi;

[Binding]
public class ScenarioBrowserHooks
{
    private readonly IObjectContainer _container;
    private IPlaywright? _playwright;
    private IBrowser? _browser;
    private IBrowserContext? _context;

    public ScenarioBrowserHooks(IObjectContainer container)
    {
        _container = container;
    }

    [BeforeScenario("browser")]
    public async Task ConnectAsync()
    {
        var endpoint = Environment.GetEnvironmentVariable("TEST_BROWSER_CDP")
            ?? throw new InvalidOperationException("Set TEST_BROWSER_CDP before running browser scenarios.");

        _playwright = await Playwright.CreateAsync();
        try
        {
            _browser = await _playwright.Chromium.ConnectOverCDPAsync(endpoint, new() { NoDefaults = true, Timeout = 15_000 });
        }
        catch (PlaywrightException)
        {
            throw new InvalidOperationException("Could not connect to the Chromium test browser.");
        }

        _context = await _browser.NewContextAsync();
        _container.RegisterInstanceAs<IPage>(await _context.NewPageAsync());
    }

    [AfterScenario("browser")]
    public async Task DisconnectAsync()
    {
        try
        {
            if (_context != null)
                await _context.CloseAsync();
        }
        finally
        {
            try
            {
                if (_browser != null)
                    await _browser.CloseAsync();
            }
            finally
            {
                _playwright?.Dispose();
            }
        }
    }
}
```

## Custom Dependency Injection Frameworks

As mentioned above, the default Reqnroll container is `IObjectContainer` which is recommended for most scenarios. However, you may have situations where you need more control over the configuration of the dependency injection, or make use of an existing dependency injection configuration within the project you are testing, e.g. pulling in service layers for assisting with assertions in `Then` stages.

### Consuming existing plugins

You can find the list of available plugins in the [](../integrations/available-plugins) page.

To make use of these plugins, you need to add a reference to the plugin:

```{code-block} pwsh
:caption: .NET CLI
dotnet add package Reqnroll.Autofac
```


This tells Reqnroll to load the runtime plugin and allows you to create an entry point to use this functionality. Once set up, your dependencies are injected into steps and bindings like they are with the `IObjectContainer`, but behind the scenes it will be pulling those dependencies from the DI container you added.

```{note}
One thing to note here is that each plugin has its own conventions for loading the entry point. This is often a static class with a static method containing an attribute that is marked by the specific plugin. You should check the requirements of the plugins you are using.
```

You can load all your dependencies within this handler section, or you can to inject the relevant IoC container into your binding sections like this:

```{code-block} csharp
:caption: Hook File

[Binding]
public class WebDriverPageHooks
{
    private readonly IKernel _kernel;

    // Inject in our container (using Ninject here)
    public WebDriverPageHooks(IKernel kernel)
    { _kernel = kernel; }
    
    private IWebDriver SetupWebDriver()
    {
        var options = new ChromeOptions();
        options.AddArgument("--start-maximized");
        options.AddArgument("--disable-notifications");
        return new ChromeDriver(options);
    }

    [BeforeScenario]
    public void BeforeScenario()
    {
        var webdriver = SetupWebDriver();        
        _kernel.Bind<IWebDriver>().ToConstant(webdriver);
    }

    [AfterScenario]
    public void AfterScenario()
    {
        var webDriver = _kernel.Get<IWebDriver>();
        
        // Output any screenshots or log dumps etc
        
        webDriver.Close();
        webDriver.Dispose();
    }
}
```

This gives you the option of either loading types up front or creating types within your binding sections so you can dispose of them as necessary.

### Creating your own

We recommend looking at the autofac example and [plugins documentation](../extend/plugins) and following these conventions.

```{note}
Remember to adhere to the plugin documentation and have your assembly end in `.ReqnrollPlugin` e.g. `Reqnroll.AutoFac.ReqnrollPlugin`. Internal namespaces can be anything you want, but the assembly name must follow this naming convention or Reqnroll will be unable to locate it.
```
