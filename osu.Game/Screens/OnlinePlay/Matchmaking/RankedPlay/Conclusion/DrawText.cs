// Copyright (c) ppy Pty Ltd <contact@ppy.sh>. Licensed under the MIT Licence.
// See the LICENCE file in the repository root for full licence text.

using osu.Framework.Allocation;
using osu.Framework.Graphics;
using osu.Framework.Graphics.Sprites;
using osu.Framework.Graphics.Transforms;
using osu.Game.Graphics.Sprites;

namespace osu.Game.Screens.OnlinePlay.Matchmaking.RankedPlay.Conclusion
{
    public partial class DrawText : ResultText
    {
        private readonly FontUsage font;

        private OsuSpriteText text = null!;

        public DrawText(FontUsage font)
        {
            this.font = font;

            AutoSizeAxes = Axes.Both;
        }

        [BackgroundDependencyLoader]
        private void load()
        {
            InternalChild = text = new OsuSpriteText
            {
                Colour = Colour4.FromHex("F0C441"),
                Text = "DRAW",
                Font = font,
                UseFullGlyphHeight = false
            };
        }

        public override TransformSequence<ResultText> PlayAnimation()
        {
            text.ScaleTo(0);
            text.ScaleTo(1f, 600, Easing.OutQuint);

            return ((ResultText)this).Delay(text.LatestTransformEndTime - Time.Current);
        }
    }
}
