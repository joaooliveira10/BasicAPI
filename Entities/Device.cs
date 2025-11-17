namespace MyFristApi.Entities;

public abstract class Device
{
    protected bool IsConnected() => true;

    public abstract string GetBrand();

    public virtual string Demonstrate()
    {
        return "Demonstration of Device class functionality.";
    }
    
    public void Connect()
    {
        var status = IsConnected();
        
    }
}