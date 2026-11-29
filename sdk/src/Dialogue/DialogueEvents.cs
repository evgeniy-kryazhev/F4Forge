namespace F4Forge.Dialogue;

using F4Forge.Bridge;

/// <summary>Notifications delivered synchronously by the attached native event sources.</summary>
public static class DialogueEvents
{
    private static readonly Bridge.NamedEvent<SourceEvents.BGSOnSpeechChallengeAvailable> SpeechChallengeAvailableHandlers =
        new(SourceEvents.BGSOnSpeechChallengeAvailable.Name);

    /// <summary>Raised for <c>BGSOnSpeechChallengeAvailable</c> on the notifying thread.</summary>
    /// <remarks>Attach each source with <see cref="ObserveSpeechChallengeAvailable"/>. The sender is its borrowed address.</remarks>
    public static event EventHandler<SourceEvents.BGSOnSpeechChallengeAvailable> OnSpeechChallengeAvailable
    {
        add => SpeechChallengeAvailableHandlers.Add(value);
        remove => SpeechChallengeAvailableHandlers.Remove(value);
    }

    /// <summary>Observe a live <c>RE::BSTEventSource&lt;RE::BGSOnSpeechChallengeAvailable&gt;</c>. Repeated registration is idempotent.</summary>
    public static void ObserveSpeechChallengeAvailable(nint source) =>
        SourceEvents.BGSOnSpeechChallengeAvailable.ObserveSource(source);

    private static readonly Bridge.NamedEvent<SourceEvents.PlayerInDialogueChangedEvent> PlayerInDialogueChangedHandlers =
        new(SourceEvents.PlayerInDialogueChangedEvent.Name);

    /// <summary>Raised for <c>PlayerInDialogueChanged::Event</c> on the notifying thread.</summary>
    /// <remarks>Attach each source with <see cref="ObservePlayerInDialogueChanged"/>. The sender is its borrowed address.</remarks>
    public static event EventHandler<SourceEvents.PlayerInDialogueChangedEvent> OnPlayerInDialogueChanged
    {
        add => PlayerInDialogueChangedHandlers.Add(value);
        remove => PlayerInDialogueChangedHandlers.Remove(value);
    }

    /// <summary>Observe a live <c>RE::BSTEventSource&lt;RE::PlayerInDialogueChanged::Event&gt;</c>. Repeated registration is idempotent.</summary>
    public static void ObservePlayerInDialogueChanged(nint source) =>
        SourceEvents.PlayerInDialogueChangedEvent.ObserveSource(source);

    private static readonly Bridge.NamedEvent<SourceEvents.TESOnPCDialogueTargetEvent> PCDialogueTargetHandlers =
        new(SourceEvents.TESOnPCDialogueTargetEvent.Name);

    /// <summary>Raised for <c>TESOnPCDialogueTargetEvent</c> on the notifying thread.</summary>
    /// <remarks>Attach each source with <see cref="ObservePCDialogueTarget"/>. The sender is its borrowed address.</remarks>
    public static event EventHandler<SourceEvents.TESOnPCDialogueTargetEvent> OnPCDialogueTarget
    {
        add => PCDialogueTargetHandlers.Add(value);
        remove => PCDialogueTargetHandlers.Remove(value);
    }

    /// <summary>Observe a live <c>RE::BSTEventSource&lt;RE::TESOnPCDialogueTargetEvent&gt;</c>. Repeated registration is idempotent.</summary>
    public static void ObservePCDialogueTarget(nint source) =>
        SourceEvents.TESOnPCDialogueTargetEvent.ObserveSource(source);
}
