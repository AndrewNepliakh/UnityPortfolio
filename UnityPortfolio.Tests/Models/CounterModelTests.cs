using UnityPortfolio.Models;

namespace UnityPortfolio.Tests;

public class CounterModelTests
{
    private CounterModel _counter;

    [SetUp]
    public void Setup()
    {
        _counter = new CounterModel();
    }
    
    [Test]
    public void InitialCount_IsZero()
    {
        Assert.That(_counter.Count, Is.EqualTo(0));
    }

    [Test]
    public void Reset_ResetsCounter()
    {
        _counter.SetCount(100500);
        
        _counter.Reset();
        
        Assert.That(_counter.Count, Is.EqualTo(0));
    }

    [TestCase(1, 1)]
    [TestCase(2, 2)]
    [TestCase(-3, -3)]
    [TestCase(26, 10)]
    [TestCase(100, 10)]
    [TestCase(-50, -10)]
    [TestCase(-80, -10)]
    public void SetCount(int specifiedValue, int expectedValue)
    {
        _counter.SetCount(specifiedValue);
        
        Assert.That(_counter.Count, Is.EqualTo(expectedValue));
    }
    
    [TestCase(-5, 5, 100, 5)]
    [TestCase(-5, 5, -100, -5)]
    [TestCase(-20, 20, 15, 15)]
    [TestCase(-20, 20, -15, -15)]
    [TestCase(-5, 5, 3, 3)]
    public void SetCount_RespectsCustomThresholds(
        int negativeThreshold,
        int positiveThreshold,
        int specifiedValue,
        int expectedValue)
    {
        _counter.SetNegativeThreshold(negativeThreshold);
        _counter.SetPositiveThreshold(positiveThreshold);

        _counter.SetCount(specifiedValue);

        Assert.That(_counter.Count, Is.EqualTo(expectedValue));
    }
    
    [TestCase(0, 1)]
    [TestCase(5, 6)]
    [TestCase(9, 10)]
    [TestCase(10, 10)]
    [TestCase(-10, -9)]
    public void Increment_RespectsThreshold(int initialValue, int expectedValue)
    {
        _counter.SetCount(initialValue);

        _counter.Increment();

        Assert.That(_counter.Count, Is.EqualTo(expectedValue));
    }

    [TestCase(-5, 5, 0, 1)]
    [TestCase(-5, 5, 2, 3)]
    [TestCase(-20, 20, 19, 20)]
    [TestCase(-20, 20, 20, 20)]
    [TestCase(-20, 20, -15, -14)]
    [TestCase(-5, 5, 3, 4)]
    [TestCase(-5, 5, 4, 5)]
    [TestCase(-5, 5, 5, 5)]
    public void Increment_RespectsCustomThreshold(
        int negativeThreshold,
        int positiveThreshold,
        int initialValue,
        int expectedValue)
    {
        _counter.SetNegativeThreshold(negativeThreshold);
        _counter.SetPositiveThreshold(positiveThreshold);

        _counter.SetCount(initialValue);
        
        _counter.Increment();

        Assert.That(_counter.Count, Is.EqualTo(expectedValue));
    }

    [TestCase(0, -1)]
    [TestCase(5, 4)]
    [TestCase(9, 8)]
    [TestCase(-9, -10)]
    [TestCase(-10, -10)]
    public void Decrement_RespectsThreshold(int initialValue, int expectedValue)
    {
        _counter.SetCount(initialValue);

        _counter.Decrement();

        Assert.That(_counter.Count, Is.EqualTo(expectedValue));
    }
    
    [TestCase(-5, 5, 0, -1)]
    [TestCase(-5, 5, 2, 1)]
    [TestCase(-20, 20, -19, -20)]
    [TestCase(-20, 20, -20, -20)]
    [TestCase(-20, 20, -15, -16)]
    [TestCase(-5, 5, 3, 2)]
    [TestCase(-5, 5, 4, 3)]
    [TestCase(-5, 5, -5, -5)]
    public void Decrement_RespectsCustomThreshold(
        int negativeThreshold,
        int positiveThreshold,
        int initialValue,
        int expectedValue)
    {
        _counter.SetNegativeThreshold(negativeThreshold);
        _counter.SetPositiveThreshold(positiveThreshold);

        _counter.SetCount(initialValue);
        
        _counter.Decrement();

        Assert.That(_counter.Count, Is.EqualTo(expectedValue));
    }
    
    [TestCase(1, 1)]
    [TestCase(10, 10)]
    [TestCase(56, 56)]
    [TestCase(0, 10)]
    [TestCase(-1, 10)]
    [TestCase(-100, 10)]
    public void SetPositiveThreshold_UpdatesThreshold(int specifiedValue, int expectedValue)
    {
        _counter.SetPositiveThreshold(specifiedValue);
        
        Assert.That(_counter.PositiveThreshold, Is.EqualTo(expectedValue));
    }
    
    [TestCase(1, -10)]
    [TestCase(56, -10)]
    [TestCase(0, -10)]
    [TestCase(-1, -1)]
    [TestCase(-10, -10)]
    [TestCase(-100, -100)]
    public void SetNegativeThreshold_UpdatesThreshold(int specifiedValue, int expectedValue)
    {
        _counter.SetNegativeThreshold(specifiedValue);
        
        Assert.That(_counter.NegativeThreshold, Is.EqualTo(expectedValue));
    }
    
    [TestCase(10, 5, 5)]
    [TestCase(3, 5, 3)]
    [TestCase(-5, 5, -5)]
    [TestCase(10, 20, 10)]
    public void SetPositiveThreshold_ClampsCount(
        int initialValue,
        int threshold,
        int expectedValue)
    {
        _counter.SetCount(initialValue);

        _counter.SetPositiveThreshold(threshold);

        Assert.That(_counter.Count, Is.EqualTo(expectedValue));
    }
    
    [TestCase(-10, -5, -5)]
    [TestCase(-3, -5, -3)]
    [TestCase(5, -5, 5)]
    [TestCase(-10, -20, -10)]
    public void SetNegativeThreshold_ClampsCount(
        int initialValue,
        int threshold,
        int expectedValue)
    {
        _counter.SetCount(initialValue);

        _counter.SetNegativeThreshold(threshold);

        Assert.That(_counter.Count, Is.EqualTo(expectedValue));
    }
}