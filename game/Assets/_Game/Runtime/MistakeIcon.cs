using UnityEngine;
using UnityEngine.UIElements;
using Wayc.Rules;

namespace Wayc.Game
{
    /// <summary>
    /// A mistake without words. What it was about, and in the corner what happened to it: it flew, or it went in the bin.
    /// A red cross is on what should not have been done, or was not.
    /// </summary>
    public sealed class MistakeIcon : VisualElement
    {
        public MistakeIcon(MistakeKind kind, Threat threat, int times)
        {
            pickingMode = PickingMode.Ignore;
            AddToClassList("mistake");
            Add(kind switch
            {
                MistakeKind.WrongConfiscation => new Glyph(GlyphKind.Bin, Palette.ToyOrange, Palette.Paper),
                MistakeKind.FalseArrest => new Glyph(GlyphKind.Cuffs, Palette.Shadow, Palette.Steel),
                MistakeKind.SkippedTray => new Glyph(GlyphKind.LaptopTray, Palette.Shadow, Palette.MetalLamp),
                _ => Picture(threat)
            });
            var badge = new VisualElement { pickingMode = PickingMode.Ignore };
            badge.AddToClassList("badge");
            (Color colour, GlyphKind glyph) = kind switch
            {
                MistakeKind.LetThrough => (Palette.Sign, GlyphKind.Plane),
                MistakeKind.NotReported => (Palette.ToyOrange, GlyphKind.Bin),
                _ => (Palette.SodaRed, GlyphKind.Cross)
            };
            badge.style.backgroundColor = colour;
            badge.Add(new Glyph(glyph, Palette.Paper, colour));
            Add(badge);
            if (times < 2) return;
            var count = new Label("x" + times) { pickingMode = PickingMode.Ignore };
            count.AddToClassList("times");
            count.AddToClassList("heavy");
            Add(count);
        }

        private static Glyph Picture(Threat threat) => threat switch
        {
            Threat.Weapon => new Glyph(GlyphKind.Pistol, Palette.Shadow, Palette.Steel),
            Threat.Replica => new Glyph(GlyphKind.Squirt, Palette.ToyOrange, Palette.MetalLamp),
            Threat.Liquid => new Glyph(GlyphKind.Bottle, Palette.LiquidLamp, Palette.Shadow),
            Threat.Drugs => new Glyph(GlyphKind.Powder, Palette.MachineTrim, Palette.Paper),
            Threat.Piracy => new Glyph(GlyphKind.Disc, Palette.MachineTrim, Palette.Paper),
            Threat.Food => new Glyph(GlyphKind.Banana, Palette.Banana, Palette.Shadow),
            Threat.Dummy => new Glyph(GlyphKind.Trick, Palette.Shadow, Palette.SodaRed),
            Threat.Undocumented => new Glyph(GlyphKind.Pills, Palette.ToyOrange, Palette.Shadow),
            Threat.Forged => new Glyph(GlyphKind.Prescription, Palette.Cream, Palette.SodaRed),
            Threat.Cash => new Glyph(GlyphKind.Cash, Palette.Leaves, Palette.Paper),
            Threat.Animal => new Glyph(GlyphKind.Paw, Palette.Shadow, Palette.Paper),
            _ => new Glyph(GlyphKind.Bottle, Palette.Steel, Palette.Shadow)
        };
    }
}
