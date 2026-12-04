namespace flipbits.UEPlus
{
    using UdonSharp;

    /// <summary>
    /// Compatibility name for TogglePlus.
    ///
    /// TogglePlus now contains everything TogglePlusV2 added (relative toggle, trigger options, one shot,
    /// button interactable, renderer/animator toggles, SetStateLocal, ProgramGranted). This class adds nothing:
    /// it only keeps existing TogglePlusV2 components, and code typed as TogglePlusV2, working unchanged.
    /// Use TogglePlus for new toggles.
    /// </summary>
    [UdonBehaviourSyncMode(BehaviourSyncMode.Manual)]
    public class TogglePlusV2 : TogglePlus { }
}
