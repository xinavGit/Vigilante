using System.Linq;
using MiraAPI.Events;
using MiraAPI.Events.Vanilla.Gameplay;
using MiraAPI.GameOptions;
using MiraAPI.Modifiers;
using Vigilante.Modifiers.Logic.Crewmate;
using Vigilante.Options;
using Vigilante.Roles.Crewmate;
using TownOfUs.Extensions;
using TownOfUs.Utilities;
using MiraAPI.Utilities;
using MiraAPI.Events.Vanilla.Player;
using Il2CppSystem.Runtime.InteropServices;
using MiraAPI.Events.Vanilla.Meeting;
using MiraAPI.Roles;

namespace Vigilante.Events.Crewmate;

public static class InspectorEvents
{
    [RegisterEvent]
    public static void OnRoundStart(RoundStartEvent evt)
    {
        
    }
    
    [RegisterEvent]
    public static void OnMeetingStart(StartMeetingEvent evt)
    {
        if (!PlayerControl.LocalPlayer.IsHost())
        {
            return;
        }

        foreach (var inspecting in ModifierUtils.GetPlayersWithModifier<InspectorToBePublishedModifier>().ToList())
        {
            inspecting.TryGetModifier<InspectorToBePublishedModifier>(out var mod);

            InspectorRole.RpcInspectorPublish(inspecting, mod.publishRoleId);

            inspecting.RpcRemoveModifier<InspectorToBePublishedModifier>();
        }
    }
}