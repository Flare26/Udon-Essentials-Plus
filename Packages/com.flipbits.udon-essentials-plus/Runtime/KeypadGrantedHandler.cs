using UdonSharp;
using UnityEngine;
using VRC.Udon;
namespace flipbits.UEPlus
{
    public class KeypadGrantedHandler : UdonSharpBehaviour
    {
        [Header("KeypadGrantedHandler By flipbits")]
        [Header("Last Updated: 20261204")]
        [HideInInspector] public string code;  // populated by SetProgramVariable
        public string[] codes;
        [Tooltip("toggles[i] is granted when codes[i] is entered. TogglePlusV2 toggles work here too.")]
        public TogglePlus[] toggles;

        public void keypadGranted()
        {
            if (string.IsNullOrEmpty(code) || codes == null || toggles == null) return;

            int count = Mathf.Min(codes.Length, toggles.Length);
            for (int i = 0; i < count; i++)
            {
                if (toggles[i] == null) continue;

                // ProgramGranted toggles once per session, so entering the same code again
                // doesn't turn the granted objects back off.
                if (code.Equals(codes[i]))
                    toggles[i].ProgramGranted();
            }
        }
    }
}
