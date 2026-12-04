namespace flipbits.UEPlus
{

    using UdonSharp;
    using UnityEngine;
    using VRC.SDKBase;
    using VRC.Udon;
    public class TriggerEnterDisabler : UdonSharpBehaviour
    {
        [Header("Trigger Enter Disabler by flipbits")]
        [Header("v1.0.1")]
        [SerializeField] GameObject[] toDisable;

        public override void OnPlayerTriggerEnter(VRCPlayerApi player)
        {
            if (Networking.LocalPlayer.Equals(player) && toDisable != null)
            {
                foreach (GameObject o in toDisable)
                {
                    if (!o) continue;
                    o.SetActive(false);
                }
            }
        }
    }

}