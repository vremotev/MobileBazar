using MobileBazar.Models;

namespace MobileBazar.Services;

public class CompareService : ICompareService
{
    private const int MaxCompareItems = 3;
    private readonly List<MobilePhone> _selected = new();

    public event EventHandler? CompareListChanged;

    public IReadOnlyList<MobilePhone> SelectedMobiles => _selected.AsReadOnly();

    public bool IsSelected(int mobileId) => _selected.Any(m => m.MobileId == mobileId);

    public (bool Added, string Message) ToggleCompare(MobilePhone mobile)
    {
        var existing = _selected.FirstOrDefault(m => m.MobileId == mobile.MobileId);
        if (existing is not null)
        {
            _selected.Remove(existing);
            CompareListChanged?.Invoke(this, EventArgs.Empty);
            return (false, $"{mobile.Name} removed from comparison.");
        }

        if (_selected.Count >= MaxCompareItems)
            return (false, $"You can compare up to {MaxCompareItems} smartphones at a time.");

        _selected.Add(mobile);
        CompareListChanged?.Invoke(this, EventArgs.Empty);
        return (true, $"{mobile.Name} added to comparison.");
    }

    public void Remove(int mobileId)
    {
        var existing = _selected.FirstOrDefault(m => m.MobileId == mobileId);
        if (existing is not null)
        {
            _selected.Remove(existing);
            CompareListChanged?.Invoke(this, EventArgs.Empty);
        }
    }

    public void Clear()
    {
        _selected.Clear();
        CompareListChanged?.Invoke(this, EventArgs.Empty);
    }
}
