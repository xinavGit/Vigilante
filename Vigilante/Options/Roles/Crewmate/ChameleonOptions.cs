using MiraAPI.GameOptions;
using MiraAPI.GameOptions.Attributes;
using MiraAPI.GameOptions.OptionTypes;
using MiraAPI.Utilities;
using Vigilante.Roles.Crewmate;
using TownOfUs.Roles.Crewmate;
using MiraAPI.Translation;

namespace Vigilante.Options;

public class ChameleonOptions : AbstractOptionGroup<ChameleonRole>
{
    public override string GroupName => MiraLocaleManager.Get("Vigilante.Role.Chameleon", "Chameleon");

    public ModdedNumberOption MaxCamouflages { get; } = new(
        "Vigilante.Options.ChameleonUses", 10f, 0f, 15f, 1f, MiraNumberSuffixes.None, "0", true);

    public ModdedNumberOption CamouflageCooldown { get; } = new(
        "Vigilante.Options.ChameleonCooldown", 20f, 5f, 60f, 2.5f, MiraNumberSuffixes.Seconds);

    public ModdedNumberOption CamouflageDuration { get; } = new(
        "Vigilante.Options.ChameleonDuration", 15f, 2.5f, 60f, 2.5f, MiraNumberSuffixes.Seconds);

    public ModdedNumberOption CamouflageSpeedBoost { get; } = new(
        "Vigilante.Options.ChameleonSpeedBoost", 1.25f, 1.1f, 2f, 0.05f, MiraNumberSuffixes.Multiplier, "0.00");

    public ModdedToggleOption CanVent { get; } =
        new("Vigilante.Options.ChameleonCanVent", true);

    public ModdedToggleOption TaskUses { get; } =
        new("Vigilante.Options.ChameleonTaskUses", true);
}