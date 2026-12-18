namespace BookStore.Web.Services;

public sealed class CartBadgeState
{
    public int Count { get; private set; }
    public event Action? Changed;

    public void SetCount(int count)
    {
        Count = Math.Max(0, count);
        Changed?.Invoke();
    }

    public void Clear()
    {
        Count = 0;
        Changed?.Invoke();
    }
}