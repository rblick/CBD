using UnityEngine;
using UnityEngine.UI;

namespace CBD.FirstPerson
{
    internal sealed class InspectionUI
    {
        readonly RawImage world, blur, model;
        readonly Text label;

        public InspectionUI(Camera display, Texture preview, string name, ObjectInspection settings)
        {
            var canvas = new GameObject("Inspection UI",typeof(RectTransform),typeof(Canvas)).GetComponent<Canvas>();
            canvas.transform.SetParent(display.transform,false);
            canvas.gameObject.layer = 31;
            canvas.renderMode = RenderMode.ScreenSpaceCamera;
            canvas.worldCamera = display;
            canvas.planeDistance = 1;
            world = Element<RawImage>("World",canvas);
            blur = Element<RawImage>("Blur",canvas);
            foreach (var image in new[]{world,blur})
            {
                image.rectTransform.anchorMin = Vector2.zero;
                image.rectTransform.anchorMax = Vector2.one;
                image.rectTransform.sizeDelta = Vector2.zero;
            }
            model = Element<RawImage>("Model",canvas);
            model.texture = preview;
            label = Element<Text>("Item name",canvas);
            label.text = name;
            label.font = settings.font ? settings.font : Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            label.alignment = TextAnchor.UpperCenter;
            label.rectTransform.pivot = new Vector2(0.5f,1);
        }

        internal static T Element<T>(string name,Canvas canvas) where T : Graphic
        {
            var go = new GameObject(name,typeof(RectTransform),typeof(T));
            go.layer = canvas.gameObject.layer;
            go.transform.SetParent(canvas.transform,false);
            var graphic = go.GetComponent<T>();
            graphic.raycastTarget = false;
            return graphic;
        }
        public void Update(ObjectInspection settings,InspectionBackdrop backdrop,float progress)
        {
            float fade = Mathf.SmoothStep(0,1,progress);
            world.texture = backdrop.World;
            blur.texture = backdrop.Blurred;
            blur.color = new Color(1,1,1,settings.blurIntensity > 0 ? fade : 0);
            model.color = new Color(1,1,1,fade);
            float side = Mathf.Min(Screen.width,Screen.height)*settings.displaySize*Mathf.Lerp(0.96f,1,fade);
            model.rectTransform.sizeDelta = Vector2.one*side;
            label.fontSize = settings.fontSize;
            var tint = settings.fontColour;
            tint.a *= fade;
            label.color = tint;
            label.rectTransform.anchoredPosition = new Vector2(settings.nameOffset.x,-side/2-settings.nameOffset.y);
            label.rectTransform.sizeDelta = new Vector2(Screen.width,settings.fontSize*2);
        }
    }
}
