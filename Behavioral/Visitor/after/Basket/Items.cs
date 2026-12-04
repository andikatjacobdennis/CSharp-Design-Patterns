// Items.cs: each item accepts a visitor, and says which kind it is
abstract record Item(string Name, decimal Price)
{
    public abstract T Accept<T>(IItemVisitor<T> visitor);
}

record Book(string Name, decimal Price) : Item(Name, Price)
{
    public override T Accept<T>(IItemVisitor<T> visitor) => visitor.Visit(this);
}

record Food(string Name, decimal Price) : Item(Name, Price)
{
    public override T Accept<T>(IItemVisitor<T> visitor) => visitor.Visit(this);
}

record Speaker(string Name, decimal Price, decimal WeightKg) : Item(Name, Price)
{
    public override T Accept<T>(IItemVisitor<T> visitor) => visitor.Visit(this);
}

