public interface ITelephone: IComparable<ITelephone> 
{
    string Name { get; set; }
    string Company { get; set; }
    double Price { get; set; }
    int IComparable<ITelephone>.CompareTo(ITelephone other)
    {
        return Price.CompareTo(other.Price);
    }
}
