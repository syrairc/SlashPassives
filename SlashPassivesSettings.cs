using ExileCore2.Shared.Interfaces;
using ExileCore2.Shared.Nodes;

namespace SlashPassives;

public class SlashPassivesSettings : ISettings
{
    public ToggleNode Enable { get; set; } = new ToggleNode(false);
}
