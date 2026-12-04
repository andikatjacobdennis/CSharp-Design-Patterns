// Items.cs: things you can put in a basket
abstract record Item(string Name, decimal Price);
record Book(string Name, decimal Price) : Item(Name, Price);
record Food(string Name, decimal Price) : Item(Name, Price);
record Speaker(string Name, decimal Price, decimal WeightKg) : Item(Name, Price);

