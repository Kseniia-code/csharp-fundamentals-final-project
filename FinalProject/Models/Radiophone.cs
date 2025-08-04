public class Radiophone: ITelephone
{
    public string Name { get; set; }
    public string Company { get; set; }
    public double Price { get; set; }
    public double Range { get; set; }
    public bool PresenceOfAnsweringMachine { get; set; }

    public override string ToString()
    {
        return $"Name: {this.Name}, Company: {this.Company}, Price: {this.Price}";
    }

}