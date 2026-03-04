namespace LibraryApp.Models;

public class SelectableItem<T>
{
    public T Item { get; set; } = default!;
    public bool IsSelected { get; set; }
}