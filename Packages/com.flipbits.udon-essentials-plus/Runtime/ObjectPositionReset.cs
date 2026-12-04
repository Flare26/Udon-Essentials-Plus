namespace flipbits.UEPlus
{

    using UdonSharp;
    using UnityEngine;
    using VRC.SDKBase;
    using VRC.Udon;

    public class ObjectPositionReset : UdonSharpBehaviour
    {

        [SerializeField] GameObject[] toBeReset;
        Rigidbody[] rbs;
        Vector3[] OGpos;
        Quaternion[] OGrot;

        void Start()
        {
            OGpos = new Vector3[toBeReset.Length];
            rbs = new Rigidbody[toBeReset.Length];
            OGrot = new Quaternion[toBeReset.Length];
            for (int i = 0; i < toBeReset.Length; i++)
            {
                if (!toBeReset[i]) continue;

                OGpos[i] = toBeReset[i].transform.position;

                rbs[i] = toBeReset[i].GetComponent<Rigidbody>();

                OGrot[i] = toBeReset[i].transform.rotation;
            }
        }

        public override void Interact()
        {
            ResetAll();
        }

        public void ResetAll()
        {
            if (OGpos == null) return;
            for (int i = 0; i < toBeReset.Length; i++)
            {
                if (!toBeReset[i]) continue;

                Networking.SetOwner(Networking.LocalPlayer, toBeReset[i]);

                toBeReset[i].transform.position = OGpos[i];

                if (rbs[i])
                {
#if UNITY_6000_0_OR_NEWER
                    rbs[i].linearVelocity = Vector3.zero;   // Unity 6 renamed Rigidbody.velocity
#else
                    rbs[i].velocity = Vector3.zero;
#endif
                    rbs[i].angularVelocity = Vector3.zero;
                }

                toBeReset[i].transform.rotation = OGrot[i];
            }
        }


    }

}