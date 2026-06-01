namespace green_interfaces;

interface ICookable
{
    string GetCookingSuggestion();
}
interface IWoodProducer
{
    string GetWoodUsage();
}

public abstract class Plants {
    public string Name {get; set;}
    public int Alter {get; set;}
    protected Plants(string name, int alter) {
        Name = name;
        Alter = alter;
    }
    public abstract string GetDescription();
}
public class AppleTree : Plants, IWoodProducer
{
    public AppleTree(string name, int alter) : base(name, alter) {

    }
    public string GetWoodUsage()
    {
        return "produces Wood";
    }
    public override string GetDescription()
    {
        return "Apfelbaum";
    }
}
public class Pumpkin : Plants, ICookable
{
    public Pumpkin(string name, int alter) : base(name, alter)
    {

    }
    public string GetCookingSuggestion()
    {
        return "cookable";
    }
    public override string GetDescription()
    {
        return "Kürbis";
    }
}
public class ChestnutTree : Plants, ICookable, IWoodProducer
{
    public ChestnutTree(string name, int alter) : base(name, alter)
    {

    }
    public string GetWoodUsage()
    {
        return "produces Wood";
    }
    public override string GetDescription()
    {
        return "Kastanienbaum";
    }
    public string GetCookingSuggestion()
    {
        return "cookable";
    }
}