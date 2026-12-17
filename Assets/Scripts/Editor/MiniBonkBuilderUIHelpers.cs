using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

namespace MiniBonk.EditorTools
{
    public static class MiniBonkBuilderUIHelpers
    {
        public static GameObject CreateUIPanel(Transform parent, string name, Color bgColor)
        {
            GameObject go = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            go.transform.SetParent(parent, false);
            RectTransform rt = go.GetComponent<RectTransform>();
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.sizeDelta = Vector2.zero;
            go.GetComponent<Image>().color = bgColor;
            return go;
        }

        public static Text CreateUIText(Transform parent, string name, string content, Font font, int fontSize, TextAnchor align, Vector2 pos, Vector2 size, Color color)
        {
            GameObject go = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(Text));
            go.transform.SetParent(parent, false);
            RectTransform rt = go.GetComponent<RectTransform>();
            rt.anchoredPosition = pos;
            rt.sizeDelta = size;
            Text txt = go.GetComponent<Text>();
            txt.font = font;
            txt.fontSize = fontSize;
            txt.alignment = align;
            txt.text = content;
            txt.color = color;
            return txt;
        }

        public static Button CreateUIButton(Transform parent, string name, string label, Font font, int fontSize, Vector2 pos, Vector2 size, Color bg)
        {
            GameObject go = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Button));
            go.transform.SetParent(parent, false);
            RectTransform rt = go.GetComponent<RectTransform>();
            rt.anchoredPosition = pos;
            rt.sizeDelta = size;
            go.GetComponent<Image>().color = bg;
            Button btn = go.GetComponent<Button>();

            if (!string.IsNullOrEmpty(label))
                CreateUIText(go.transform, "Label", label, font, fontSize, TextAnchor.MiddleCenter, Vector2.zero, size, Color.white);

            return btn;
        }

        public static Image CreateProgressBar(Transform parent, string name, Vector2 pos, Vector2 size, Color bg, Color fill)
        {
            GameObject barGo = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            barGo.transform.SetParent(parent, false);
            RectTransform rt = barGo.GetComponent<RectTransform>();
            rt.anchoredPosition = pos;
            rt.sizeDelta = size;
            barGo.GetComponent<Image>().color = bg;

            GameObject fillGo = new GameObject("Fill", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            fillGo.transform.SetParent(barGo.transform, false);
            RectTransform fillRt = fillGo.GetComponent<RectTransform>();
            fillRt.anchorMin = Vector2.zero;
            fillRt.anchorMax = Vector2.one;
            fillRt.sizeDelta = Vector2.zero;

            Image fillImg = fillGo.GetComponent<Image>();
            fillImg.color = fill;
            fillImg.type = Image.Type.Filled;
            fillImg.fillMethod = Image.FillMethod.Horizontal;
            fillImg.fillAmount = 1f;

            Sprite uiSprite = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/UISprite.psd");
            if (uiSprite != null)
            {
                fillImg.sprite = uiSprite;
            }
            else
            {
                Texture2D whiteTex = Texture2D.whiteTexture;
                fillImg.sprite = Sprite.Create(whiteTex, new Rect(0, 0, whiteTex.width, whiteTex.height), new Vector2(0.5f, 0.5f));
            }

            return fillImg;
        }
    }
}
