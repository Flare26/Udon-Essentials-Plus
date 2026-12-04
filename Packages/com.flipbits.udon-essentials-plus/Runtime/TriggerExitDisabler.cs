namespace flipbits.UEPlus
{
    using UdonSharp;
    using UnityEngine;
    using VRC.SDKBase;
    using VRC.Udon;

    [UdonBehaviourSyncMode(BehaviourSyncMode.None)]
    public class TriggerExitDisabler : UdonSharpBehaviour
    {
        [Header("Trigger Exit Disabler by flipbits")]
        [Header("v1.0.2")]
        [SerializeField] GameObject[] disables;
        [Header("Alternative method")]
        [Tooltip("Instead of disabling the objects above, send Method Name to each behaviour below whose 'state' variable is true (for example a TogglePlus that is on)."), SerializeField] bool useEvents;
        [SerializeField] string methodName;
        [Tooltip("Behaviours that receive Method Name when their 'state' variable is true."), SerializeField] UdonBehaviour[] behaviours;

        public override void OnPlayerTriggerExit(VRCPlayerApi api)
        {
            if (!Networking.LocalPlayer.Equals(api)) return;

            if (!useEvents)
            {
                if (disables == null) return;
                foreach (GameObject o in disables)
                {
                    if (!o) continue;
                    if (o.activeSelf) o.SetActive(false);
                }
            }
            else
            {
                if (behaviours == null || string.IsNullOrEmpty(methodName)) return;
                foreach (UdonBehaviour o in behaviours)
                {
                    if (!o) continue;
                    // Skip behaviours without a bool 'state' variable instead of throwing on the cast.
                    object state = o.GetProgramVariable("state");
                    if (state != null && (bool)state)
                        o.SendCustomEvent(methodName);
                }
            }
        }
    }
}
