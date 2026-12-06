using MiraAPI.Modifiers;
using MiraAPI.Translation;
using TownOfUs.Modifiers;

namespace Vigilante.Modifiers.Logic.Crewmate;

public sealed class InspectorToBePublishedModifier(ushort roleId)
    : BaseModifier
{
    public ushort publishRoleId { get; set; } = roleId;
}