using MiraAPI.GameOptions;
using MiraAPI.GameOptions.Attributes;
using MiraAPI.GameOptions.OptionTypes;
using MiraAPI.Utilities;
using Vigilante.Roles.Crewmate;
using TownOfUs.Roles.Crewmate;
using MiraAPI.Translation;
using Vigilante.Roles.Impostor;

namespace Vigilante.Options;

public enum RitualistRitualDeathType
{
    InMeeting,
    DuringRound
}

public class RitualistOptions : AbstractOptionGroup<RitualistRole>
{
    public override string GroupName => MiraLocaleManager.Get("Vigilante.Role.Ritualist", "Ritualist");

    public ModdedNumberOption MaxEliminations { get; } = new(
        "Vigilante.Options.Ritualist.MaxEliminations", 3f, 1f, 15f, 1f, MiraNumberSuffixes.None);

    public ModdedNumberOption RitualCooldown { get; } =
        new($"Vigilante.Options.Ritualist.RitualCooldown", 25f, 5f, 60f, 2.5f, MiraNumberSuffixes.Seconds);

    public ModdedNumberOption CooldownIncrease { get; } =
        new($"Vigilante.Options.Ritualist.CooldownIncrease", 15f, 5f, 30f, 2.5f, MiraNumberSuffixes.Seconds);

    public ModdedNumberOption CooldownSpeedIncrease { get; set; } =
        new("Vigilante.Options.Ritualist.CooldownSpeedIncrease", 1.2f, 1.1f, 2f, 0.1f,
            MiraNumberSuffixes.Multiplier, "0.00");

    public ModdedEnumOption DeathType { get; } = new(
        "Vigilante.Options.Ritualist.RitualDeathType", (int)RitualistRitualDeathType.DuringRound,
        typeof(RitualistRitualDeathType),
        ["Vigilante.Options.Ritualist.RitualDeathTypeEnumInMeeting", "Vigilante.Options.Ritualist.RitualDeathTypeEnumInRound"]);

    /*public ModdedToggleOption NotifyVictim { get; } =
        new($"Vigilante.Options.Ritualist.NotifyVictim", true);*/
    
    public ModdedToggleOption EliminateCI { get; } =
        new($"Vigilante.Options.Ritualist.CanRitCI", true);
}