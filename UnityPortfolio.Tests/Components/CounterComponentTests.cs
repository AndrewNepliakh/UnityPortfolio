using Bunit;
using UnityPortfolio.Components.Pages;
using UnityPortfolio.Models;

namespace UnityPortfolio.Tests.Components;

public class CounterComponentTests
{
    private CounterModel _counter;
    
    [Test]
    public void Counter_RendersInitialCount()
    {
        using var context = new BunitContext();

        var component = context.Render<Counter>();

        var count = component.Find("#current-count");

        Assert.That(count.TextContent.Trim(), Is.EqualTo("0"));
    }
    
    [Test]
    public void IncreaseButton_IncreasesDisplayedCount()
    {
        using var context = new BunitContext();

        var component = context.Render<Counter>();

        var button = component.Find("#increase-button");

        button.Click();

        var count = component.Find("#current-count");
        
        Assert.That(count.TextContent.Trim(), Is.EqualTo("1"));
    }

    [Test]
    public void DecreaseButton_DecreasesDisplayedCount()
    {
        using var context = new BunitContext();

        var component = context.Render<Counter>();

        var button = component.Find("#decrease-button");

        button.Click();

        var count = component.Find("#current-count");
        
        Assert.That(count.TextContent.Trim(), Is.EqualTo("-1"));
    }

    [Test]
    public void ResetButton_ResetsDisplayedCount()
    {
        using var context = new BunitContext();

        var component = context.Render<Counter>();

        var increaseButton = component.Find("#increase-button");
        var resetButton = component.Find("#reset-button");

        increaseButton.Click();
        resetButton.Click();

        var count = component.Find("#current-count");
        
        Assert.That(count.TextContent.Trim(), Is.EqualTo("0"));
    }

    [Test]
    public void IncreaseButton_DisabledAtMaximum()
    {
        using var context = new BunitContext();

        var component = context.Render<Counter>();
        
        var increaseButton = component.Find("#increase-button");

        for (var i = 0; i < 10; i++)
        {
            increaseButton.Click();
        }
        
        Assert.That(increaseButton.HasAttribute("disabled"), Is.True);
    }
    
    [TestCase(5, "5")]
    [TestCase(-5, "-5")]
    [TestCase(100, "10")]
    [TestCase(-100, "-10")]
    public void SetCountButton_UpdatesDisplayedCount(
        int inputValue,
        string expectedValue)
    {
        using var context = new BunitContext();

        var component = context.Render<Counter>();

        var input = component.Find("#count-input");
        var button = component.Find("#set-count-button");

        input.Input(inputValue);
        button.Click();

        var count = component.Find("#current-count");

        Assert.That(count.TextContent.Trim(), Is.EqualTo(expectedValue));
    }
    
    [TestCase(-5, true)]
    [TestCase(-1, true)]
    [TestCase(0, false)]
    [TestCase(1, false)]
    [TestCase(5, false)]
    public void NegativeWarning_VisibilityDependsOnCount(
        int inputValue,
        bool expectedVisibility)
    {
        using var context = new BunitContext();

        var component = context.Render<Counter>();

        component.Find("#count-input").Input(inputValue);
        component.Find("#set-count-button").Click();

        var warnings = component.FindAll("#negative-warning");

        Assert.That(warnings.Count > 0, Is.EqualTo(expectedVisibility));
    }

    [Test]
    public void Counter_ThresholdInputsDisplayInitialValues()
    {
        using var context = new BunitContext();
        
        var component = context.Render<Counter>();
        
        var positiveThresholdInput = component.Find("#positive-threshold-input").GetAttribute("value");
        var negativeThresholdInput = component.Find("#negative-threshold-input").GetAttribute("value");
        
        Assert.That(positiveThresholdInput, Is.EqualTo("10"));
        Assert.That(negativeThresholdInput, Is.EqualTo("-10"));
    }
    
    [TestCase("-10", "10", false)]
    [TestCase("5", "10", true)]
    [TestCase("-10", "-5", true)]
    [TestCase("0", "10", true)]
    [TestCase("-10", "0", true)]
    [TestCase("", "10", true)]
    [TestCase("-10", "", true)]
    [TestCase("", "", true)]
    public void SetThresholdButton_DisabledForInvalidInput(
        string negativeThreshold, 
        string positiveThreshold, 
        bool expectedResult)
    {
        using var context = new BunitContext();
        
        var component = context.Render<Counter>();

        component.Find("#negative-threshold-input").Input(negativeThreshold);
        component.Find("#positive-threshold-input").Input(positiveThreshold);
        
        var button = component.Find("#set-threshold-button");
        
        Assert.That(button.HasAttribute("disabled"), Is.EqualTo(expectedResult));
    }
}