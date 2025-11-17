namespace MyFristApi.Entities;

public sealed class Laptop : Device
{
    public override string GetBrand()
    {
        return "Apple";
    }

    public override string Demonstrate()
    {
        // return base.Demonstrate();
        
        return "Demonstration of Laptop class functionality.";
    }

    public string GetModel()
    {
        var isConnected = IsConnected();
        if(isConnected)
            return "Laptop Model XYZ";
        
        return "Unknown Model";
    }
    
}