using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Jackpot
{
    public sealed class SlotMachineController : MonoBehaviour
    {
        private static readonly Color Gold = new Color32(255, 210, 112, 255);
        private static readonly Color Muted = new Color32(174, 186, 218, 255);
        private readonly ReelView[] reels = new ReelView[3];
        private readonly Button[] betButtons = new Button[3];
        private readonly int[] bets = { 10, 50, 100 };
        private SlotSession session;
        private Text balance, status, payout, betLabel, spinLabel;
        private Button spin, reset;
        private RawImage leverUp, leverDown;
        private Image payline;
        private Font font;
        private RectTransform canvas;
        private int completedReels;

        private void Awake()
        {
            session = new SlotSession(new UnitySymbolRandom());
            font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            BuildUI();
            Refresh("Choose a bet and spin.");
        }

        private Texture2D Art(string name)
        {
            var texture = Resources.Load<Texture2D>("SlotArt/" + name);
            if (texture == null) throw new System.InvalidOperationException("Missing artwork: " + name);
            return texture;
        }

        private void BuildUI()
        {
            var root = new GameObject("Jackpot UI", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            root.transform.SetParent(transform, false);
            canvas = (RectTransform)root.transform;
            root.GetComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;
            var scaler = root.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1280, 720);
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.Expand;
            if (FindObjectOfType<EventSystem>() == null)
                new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));
            var bg = Picture(canvas, "Background", Art("bg_gradient"), 0, 0, 1280, 720);
            bg.rectTransform.anchorMin = Vector2.zero; bg.rectTransform.anchorMax = Vector2.one;
            bg.rectTransform.offsetMin = bg.rectTransform.offsetMax = Vector2.zero;
            // Fixed-size design is centered within the scaled canvas, including on wider displays.
            var design = Rect(canvas, "Design area", 0, 0, 1280, 720);
            design.anchorMin = design.anchorMax = new Vector2(.5f, .5f);
            design.pivot = new Vector2(.5f, .5f); design.anchoredPosition = Vector2.zero;
            Label(design, "Eyebrow", "CLASSIC ARCADE  /  DEMO", 48, 18, 600, 26, 18, Muted, TextAnchor.MiddleLeft);
            const float mx = 10, my = 52;
            Picture(design, "Cabinet", Art("slot-machine1"), mx, my, 816, 624);
            leverUp = Picture(design, "Lever raised", Art("slot-machine2"), mx, my, 816, 624);
            leverDown = Picture(design, "Lever lowered", Art("slot-machine3"), mx, my, 816, 624);
            leverDown.gameObject.SetActive(false);
            var symbols = new[] { Art("slot-symbol1"), Art("slot-symbol2"), Art("slot-symbol3"), Art("slot-symbol4") };
            for (int i = 0; i < reels.Length; i++)
            {
                var window = Rect(design, "Reel " + (i + 1), mx + 229 + i * 130, my + 247, 108, 207);
                window.gameObject.AddComponent<RectMask2D>();
                reels[i] = window.gameObject.AddComponent<ReelView>();
                reels[i].Initialize(symbols, (Symbol)(i + 1));
            }
            payline = Panel(design, "Payline", mx + 216, my + 349, 394, 2, new Color(1f, .73f, .22f, .48f));
            Label(design, "Payline caption", "CENTER LINE  •  3 MATCHING SYMBOLS", 175, 538, 495, 31, 19, Color.white, TextAnchor.MiddleCenter);
            Label(design, "Machine footer", "VIRTUAL CREDITS ONLY", 195, 643, 430, 26, 18, Color.white, TextAnchor.MiddleCenter);

            Panel(design, "Control panel", 827, 65, 405, 596, new Color32(12, 16, 43, 238));
            Label(design, "Credit label", "CREDIT BALANCE", 849, 85, 361, 25, 18, Muted, TextAnchor.MiddleLeft);
            balance = Label(design, "Credits", "", 849, 112, 361, 60, 43, Gold, TextAnchor.MiddleLeft);
            betLabel = Label(design, "Bet label", "", 849, 179, 361, 30, 20, Color.white, TextAnchor.MiddleLeft);
            for (int i = 0; i < bets.Length; i++)
            {
                int bet = bets[i];
                betButtons[i] = MakeButton(design, "Bet " + bet, bet.ToString(), 849 + i * 123, 216, 115, 48, () => SelectBet(bet));
            }
            spin = MakeButton(design, "Spin", "SPIN", 849, 279, 361, 68, StartSpin);
            spinLabel = spin.GetComponentInChildren<Text>();
            spinLabel.fontSize = 29;
            status = Label(design, "Result", "", 849, 356, 361, 54, 20, Color.white, TextAnchor.MiddleCenter);
            payout = Label(design, "Payout", "", 849, 409, 361, 32, 19, Gold, TextAnchor.MiddleCenter);
            Label(design, "Paytable heading", "PAYTABLE  /  ALL THREE MATCH", 849, 454, 361, 28, 17, Muted, TextAnchor.MiddleLeft);
            var order = new[] { Symbol.Seven, Symbol.Bar, Symbol.Bell, Symbol.Cherry };
            for (int i = 0; i < order.Length; i++)
            {
                float x = 849 + (i % 2) * 182, y = 488 + (i / 2) * 48;
                Picture(design, "Paytable symbol", symbols[(int)order[i]], x, y, 39, 39);
                Label(design, "Multiplier", "×" + SlotRules.Multiplier(order[i]), x + 49, y, 120, 39, 22, Gold, TextAnchor.MiddleLeft);
            }
            reset = MakeButton(design, "Reset", "RESET CREDITS", 849, 594, 361, 46, ResetSession);
            Label(design, "Disclaimer", "No deposits, purchases or real-money rewards.", 827, 668, 405, 26, 15, Muted, TextAnchor.MiddleCenter);
        }

        private void SelectBet(int bet)
        {
            if (session.SetBet(bet)) Refresh(session.Credits < bet ? "Not enough credits for this bet." : "Ready to spin.");
        }
        private void StartSpin()
        {
            if (!session.TrySpin(out Symbol[] result)) return;
            StartCoroutine(Animate(result));
        }
        private IEnumerator Animate(Symbol[] result)
        {
            Refresh("Spinning…");
            leverUp.gameObject.SetActive(false); leverDown.gameObject.SetActive(true);
            payline.color = new Color(1f, .73f, .22f, .48f);
            completedReels = 0;
            for (int i = 0; i < reels.Length; i++)
                StartCoroutine(SpinReel(i, result[i]));
            yield return new WaitUntil(() => completedReels == reels.Length);
            int won = session.CompleteSpin();
            leverUp.gameObject.SetActive(true); leverDown.gameObject.SetActive(false);
            payline.color = won > 0 ? Gold : new Color(1f, .73f, .22f, .48f);
            Refresh(won > 0 ? "THREE MATCH!  +" + won : "No match. Try again.");
        }
        private IEnumerator SpinReel(int index, Symbol target)
        {
            yield return reels[index].SpinTo(target, 17 + index * 4, 1.6f + index * .42f);
            completedReels++;
        }
        private void ResetSession()
        {
            if (session.Reset()) { payline.color = new Color(1f, .73f, .22f, .48f); Refresh("Credits reset. Ready to spin."); }
        }
        private void Refresh(string message)
        {
            balance.text = session.Credits.ToString("N0");
            betLabel.text = "BET  /  " + session.Bet + " credits";
            status.text = message;
            payout.text = "LAST PAYOUT  /  " + session.LastPayout;
            spin.interactable = !session.IsSpinning && session.Credits >= session.Bet;
            spinLabel.text = session.IsSpinning ? "SPINNING…" : "SPIN";
            reset.interactable = !session.IsSpinning;
            for (int i = 0; i < bets.Length; i++)
            {
                betButtons[i].interactable = !session.IsSpinning;
                betButtons[i].GetComponent<Image>().color = bets[i] == session.Bet ? new Color32(151, 100, 31, 255) : new Color32(47, 59, 104, 255);
            }
        }

        private static RectTransform Rect(Transform parent, string name, float x, float y, float w, float h)
        {
            var go = new GameObject(name, typeof(RectTransform));
            var rt = (RectTransform)go.transform; rt.SetParent(parent, false);
            rt.anchorMin = rt.anchorMax = new Vector2(0, 1); rt.pivot = new Vector2(0, 1);
            rt.sizeDelta = new Vector2(w, h); rt.anchoredPosition = new Vector2(x, -y);
            return rt;
        }
        private static RawImage Picture(Transform parent, string name, Texture2D texture, float x, float y, float w, float h)
        {
            var image = Rect(parent, name, x, y, w, h).gameObject.AddComponent<RawImage>();
            image.texture = texture; image.raycastTarget = false; return image;
        }
        private static Image Panel(Transform parent, string name, float x, float y, float w, float h, Color color)
        {
            var image = Rect(parent, name, x, y, w, h).gameObject.AddComponent<Image>();
            image.color = color; image.raycastTarget = false; return image;
        }
        private Text Label(Transform parent, string name, string value, float x, float y, float w, float h, int size, Color color, TextAnchor align)
        {
            var label = Rect(parent, name, x, y, w, h).gameObject.AddComponent<Text>();
            label.font = font; label.fontSize = size; label.color = color; label.alignment = align;
            label.text = value; label.raycastTarget = false; return label;
        }
        private Button MakeButton(Transform parent, string name, string value, float x, float y, float w, float h, UnityEngine.Events.UnityAction action)
        {
            var image = Panel(parent, name, x, y, w, h, new Color32(47, 59, 104, 255));
            image.raycastTarget = true;
            var button = image.gameObject.AddComponent<Button>(); button.targetGraphic = image;
            var colors = button.colors; colors.highlightedColor = new Color32(255, 232, 180, 255); colors.pressedColor = new Color32(190, 175, 140, 255); button.colors = colors;
            Label(image.transform, "Label", value, 0, 0, w, h, 20, Color.white, TextAnchor.MiddleCenter);
            button.onClick.AddListener(action); return button;
        }
    }
}
