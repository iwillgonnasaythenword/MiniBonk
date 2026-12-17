using UnityEngine;
using UnityEngine.UI;

namespace MiniBonk.EditorTools
{
    public static class MiniBonkUIElements
    {
        public static void CreateCardUI(Transform parent, Font font, int index, float posX, out Button btn, out Text title, out Text desc)
        {
            btn = MiniBonkBuilderUIHelpers.CreateUIButton(parent, $"UpgradeCard_{index + 1}", "", font, 20, new Vector2(posX, -20), new Vector2(280, 360), new Color(0.16f, 0.24f, 0.32f));
            title = MiniBonkBuilderUIHelpers.CreateUIText(btn.transform, "Title", $"[Key {index + 1}] Option", font, 24, TextAnchor.MiddleCenter, new Vector2(0, 110), new Vector2(250, 60), Color.white);
            desc = MiniBonkBuilderUIHelpers.CreateUIText(btn.transform, "Desc", "Upgrade description.", font, 18, TextAnchor.MiddleCenter, new Vector2(0, -20), new Vector2(250, 160), new Color(0.85f, 0.92f, 1f));
        }
    }
}
