namespace UnityPortfolio.Models;

public class CounterModel
{
    private int _count = 0;
    
    private int _positiveThreshold = 10;
    
    private int _negativeThreshold = -10;
    
    public int PositiveThreshold => _positiveThreshold;
    
    public int NegativeThreshold => _negativeThreshold;

    public int Count => _count;

    public void Increment()
    {
        if (Count >= PositiveThreshold) return; 
        
        _count++;
    }

    public void Decrement()
    {
        if (Count <= NegativeThreshold) return;
        
        _count--;
    }

    public void Reset()
    {
        _count = 0;
    }

    public void SetCount(int value)
    {
        _count = Math.Clamp(value, _negativeThreshold, _positiveThreshold);
    }
    
    public bool SetPositiveThreshold(int value)
    {
        if (value <= 0) return false;
        
        _positiveThreshold = value;

        SetCount(_count);
        
        return true;
    }

    public bool SetNegativeThreshold(int value)
    {
        if (value >= 0) return false;
        
        _negativeThreshold = value;
        
        SetCount(_count);
        
        return true;
    }
}