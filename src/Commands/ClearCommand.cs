using BetterAmongUs.Attributes;
using BetterAmongUs.Patches.Gameplay.UI.Chat;

namespace BetterAmongUs.Commands;

[RegisterCommand]
internal sealed class ClearCommand : BaseCommand
{
    internal override string Name => "clear";
    internal override string Description => "Clear your chat (only for you)";

    internal override void Run()
    {
        ChatPatch.ClearChat();
    }
}
