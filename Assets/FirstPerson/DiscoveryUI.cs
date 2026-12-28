using UnityEngine;
using UnityEngine.UI;

namespace CBD.FirstPerson
{
    // Composite the sharp text after the world and the analogue camera effects.
    internal sealed class DiscoveryUI : System.IDisposable
    {
        readonly DiscoveryManager settings;
        readonly Canvas canvas;
        readonly Text counter, message, hint;
        readonly RawImage world, blur;
        int lastCount = -1, lastTotal;
        string lastFormat;

        public DiscoveryUI(DiscoveryManager settings)
        {
            this.settings = settings;
            canvas = new GameObject("Observatory discoveries",typeof(RectTransform),typeof(Canvas)).GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 500;
            world = Layer("World");
            blur = Layer("Inspection blur");
            message = Label("Completion");
            hint = Label("Continue");
            counter = Label("Found");
            var rect = counter.rectTransform;
            rect.anchorMin = rect.anchorMax = rect.pivot = Vector2.up;
            counter.alignment = TextAnchor.UpperLeft;
            counter.horizontalOverflow = HorizontalWrapMode.Overflow;
            counter.verticalOverflow = VerticalWrapMode.Overflow;
            HideMessage();
        }

        RawImage Layer(string name)
        {
            var image = InspectionUI.Element<RawImage>(name,canvas);
            var rect = image.rectTransform;
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.sizeDelta = Vector2.zero;
            return image;
        }
        Text Label(string name)
        {
            var label = InspectionUI.Element<Text>(name,canvas);
            label.supportRichText = false;
            var shadow = label.gameObject.AddComponent<Shadow>();
            shadow.effectDistance = new Vector2(1,-1);
            shadow.effectColor = new Color(0,0,0,.93f);
            return label;
        }
        static Font Resolve(Font font) => font ? font : Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");

        public void Counter(bool visible,float glow)
        {
            counter.enabled = visible;
            if (!visible) return;
            var s = settings;
            if (lastCount != s.Count || lastTotal != s.total || lastFormat != s.counterFormat)
            {
                lastCount = s.Count;
                lastTotal = s.total;
                lastFormat = s.counterFormat;
                try { counter.text = string.Format(lastFormat ?? "",lastCount,lastTotal); }
                catch (System.FormatException) { counter.text = $"Objects Found: {lastCount} / {lastTotal}"; }
            }
            counter.font = Resolve(s.counterFont);
            counter.fontSize = s.counterSize;
            counter.rectTransform.anchoredPosition = new Vector2(s.counterPosition.x,-s.counterPosition.y);
            var c = s.counterColour;
            c.a *= s.counterOpacity;
            counter.color = Color.Lerp(c,Color.white,s.discoveryGlow ? glow : 0);
        }

        public void Message(InspectionBackdrop backdrop,string text,float alpha,bool prompt)
        {
            var s = settings;
            counter.enabled = false;
            world.enabled = blur.enabled = message.enabled = true;
            world.texture = backdrop.World;
            blur.texture = backdrop.Blurred;
            blur.color = new Color(1,1,1,s.blurIntensity > 0 ? alpha : 0);
            float width = Mathf.Min(s.maximumWidth,Screen.width*.84f);
            float height = Screen.height*.68f;
            var tint = s.messageColour;
            tint.a *= alpha;
            message.font = hint.font = Resolve(s.messageFont);
            message.text = text;
            message.color = tint;
            message.alignment = s.alignment;
            message.lineSpacing = s.lineSpacing;
            message.rectTransform.sizeDelta = new Vector2(width,height);
            message.resizeTextForBestFit = true;
            message.resizeTextMinSize = 8;
            message.resizeTextMaxSize = s.messageSize;
            message.fontSize = s.messageSize;
            hint.enabled = prompt;
            if (!prompt) return;
            tint.a *= .8f;
            hint.text = s.instruction;
            hint.color = tint;
            hint.alignment = TextAnchor.MiddleCenter;
            hint.fontSize = Mathf.Clamp(s.messageSize*2/3,12,20);
            hint.resizeTextForBestFit = true;
            hint.resizeTextMinSize = 8;
            hint.resizeTextMaxSize = hint.fontSize;
            hint.rectTransform.sizeDelta = new Vector2(Screen.width*.9f,Screen.height*.11f);
            hint.rectTransform.anchoredPosition = Vector2.down * (Screen.height*.404f);
        }
        public void HideMessage()
        {
            if (!canvas || !hint) return;
            world.enabled = blur.enabled = message.enabled = hint.enabled = false;
            world.texture = blur.texture = null;
        }
        public void Dispose()
        {
            if (canvas) Object.Destroy(canvas.gameObject);
        }
    }
}

