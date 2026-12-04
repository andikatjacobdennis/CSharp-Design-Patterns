// LazyPhoto.cs: the proxy; stands in for a photo until it's needed
class LazyPhoto(string name) : IPhoto
{
    private Photo? _photo;

    public string Name => name;

    public void Show()
    {
        _photo ??= new Photo(name);
        _photo.Show();
    }
}

