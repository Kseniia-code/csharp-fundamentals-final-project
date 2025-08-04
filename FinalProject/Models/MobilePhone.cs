public class MobilePhone: ITelephone
{ 
    public string Name { get; set; }
    public string Company { get; set; }
    public double Price { get; set; }
    public string Color { get; set; }
    public double MemoryCapacity { get; set; }

    public override string ToString()
    {
        return $"Name: {this.Name}, Company: {this.Company}, Price: {this.Price}";
    }

}
