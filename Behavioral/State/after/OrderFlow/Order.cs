// Order.cs: the order hands each action to its current state
class Order
{
    private OrderState _state = new Pending();

    public string Status => _state.Name;

    public void Pay() => _state = _state.Pay();
    public void Ship() => _state = _state.Ship();
    public void Deliver() => _state = _state.Deliver();
    public void Cancel() => _state = _state.Cancel();
}

