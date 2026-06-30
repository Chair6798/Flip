using HarmonyLib;
using Photon.Pun;
using UnityEngine;
using System.Reflection;
namespace Flip
{
    [HarmonyPatch(typeof(PlayerAvatar))]
    internal class Patcher
    {
        static object getval(object o, string field)
        {
            FieldInfo info = o.GetType().GetField(field, BindingFlags.Instance|BindingFlags.NonPublic);
            return info.GetValue(o);
        }
        [HarmonyPatch("OnPhotonSerializeView")]
        [HarmonyPrefix]
        private static bool OnPhotonSerializeView(PlayerAvatar __instance, PhotonStream stream, PhotonMessageInfo info)
        {
            
            if (!SemiFunc.MasterAndOwnerOnlyRPC(info, __instance.photonView))
            {
                return false;
            }

            if (stream.IsWriting)
            {
                if (!Loader.en.Value)
                {
                    return true;
                }
                stream.SendNext((bool)getval(__instance, "isCrouching"));
                stream.SendNext((bool)getval(__instance, "isSprinting"));
                stream.SendNext((bool)getval(__instance, "isCrawling"));
                stream.SendNext((bool)getval(__instance, "isSliding"));
                stream.SendNext((bool)getval(__instance, "isMoving"));
                stream.SendNext((bool)getval(__instance, "isGrounded"));
                stream.SendNext((bool)getval(__instance, "Interact"));
                stream.SendNext((Vector3)getval(__instance, "InputDirectionRaw"));
                stream.SendNext((Vector3)getval(__instance, "rbVelocity"));
                stream.SendNext((Vector3)getval(__instance, "rbVelocityRaw"));
                stream.SendNext(PlayerController.instance.transform.position + new Vector3(0, 1.7f, 0));
                var r = PlayerController.instance.transform.rotation;
                var ang = r.eulerAngles;
                ang.z = 180;
                r.eulerAngles = ang;

                stream.SendNext(r);
                stream.SendNext((bool)getval(__instance, "rotationDisabled"));
                stream.SendNext((bool)getval(__instance, "rotationOverrideActive"));
                stream.SendNext(PlayerController.instance.CollisionGrounded.physRiding);
                stream.SendNext(PlayerController.instance.CollisionGrounded.physRidingID);
                stream.SendNext(PlayerController.instance.CollisionGrounded.physRidingPosition);
                stream.SendNext(false);

                stream.SendNext((int)getval(__instance, "playerPing"));
                return false;
            }else
            {
                return true;
            }
        }

        }
}
