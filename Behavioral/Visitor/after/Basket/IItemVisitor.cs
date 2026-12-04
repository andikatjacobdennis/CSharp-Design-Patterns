// IItemVisitor.cs: one Visit method for each kind of item
interface IItemVisitor<T>
{
    T Visit(Book book);
    T Visit(Food food);
    T Visit(Speaker speaker);
}

