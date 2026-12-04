namespace flipbits.UEPlus

{
    // Trigger enter enabler by Flipbits
    using UdonSharp;
    using UnityEngine;
    using VRC.SDKBase;
    using VRC.Udon;
    [UdonBehaviourSyncMode(BehaviourSyncMode.None)]
    public class TriggerEnterEnabler : UdonSharpBehaviour
    {
        [Header("Trigger Enter Enabler by flipbits")]
        [Header("v1.0.1")]
        [SerializeField] GameObject[] enables;
        public override void OnPlayerTriggerEnter(VRCPlayerApi api)
        {
            if (Networking.LocalPlayer.Equals(api) && enables != null)
            {
                foreach (GameObject o in enables)
                {
                    if (!o) continue;
                    if (!o.activeSelf)
                        o.SetActive(true);
                }
            }
        }
    }
}
