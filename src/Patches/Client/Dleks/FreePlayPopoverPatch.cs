using HarmonyLib;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace BetterAmongUs.Patches.Client.Dkeks;

[HarmonyPatch]
internal static class FreePlayPopoverPatch
{
    [HarmonyPatch(typeof(FreeplayPopover), nameof(FreeplayPopover.Awake))]
    [HarmonyPostfix]
    private static void FreeplayPopover_Awake(FreeplayPopover __instance)
    {
        FreeplayPopoverButton skeldButton = __instance.buttons.First(x => x.name == "SkeldButton");
        FreeplayPopoverButton fungleButton = __instance.buttons.First(x => x.name == "FungleButton");

        fungleButton.transform.localPosition = new Vector3(-1.25f, -0.75f, 0);

        FreeplayPopoverButton dleksButton = UnityEngine.Object.Instantiate(skeldButton, skeldButton.transform.parent);
        dleksButton.map = MapNames.Dleks;
        dleksButton.name = "DleksButton";
        dleksButton.transform.localPosition = new Vector3(1.25f, -0.75f, 0);
        dleksButton.GetComponent<SpriteRenderer>().flipX = true;
        dleksButton.OnPressEvent = (Action<FreeplayPopoverButton>)((btn) =>
        {
            __instance.PlayMap(dleksButton.map);
        });
    }
}
