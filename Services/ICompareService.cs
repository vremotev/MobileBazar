using MobileBazar.Models;

namespace MobileBazar.Services;

public interface ICompareService
{
    event EventHandler? CompareListChanged;

    IReadOnlyList<MobilePhone> SelectedMobiles { get; }
    bool IsSelected(int mobileId);
    (bool Added, string Message) ToggleCompare(MobilePhone mobile);
    void Remove(int mobileId);
    void Clear();
}
