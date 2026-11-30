// Copyright (c) ppy Pty Ltd <contact@ppy.sh>. Licensed under the MIT Licence.
// See the LICENCE file in the repository root for full licence text.

using System;
using osu.Framework.Allocation;
using osu.Framework.Graphics;
using osu.Framework.Graphics.Sprites;
using osu.Framework.Graphics.Transforms;
using osu.Framework.Utils;
using osu.Game.Graphics.Sprites;

namespace osu.Game.Screens.OnlinePlay.Matchmaking.RankedPlay.Conclusion
{
    public partial class DefeatText : ResultText
    {
        private const float max_tilt = 8f;
        private const float max_displacement = 3f;
        private const float spacing = 10;

        private readonly FontUsage font;

        public DefeatText(FontUsage font)
        {
            this.font = font;
        }

        [BackgroundDependencyLoader]
        private void load()
        {
            // Todo: Localise (this one's going to take a bit of work)...
            const string defeat_text = "DEFEAT";

            float currentX = 0;
            float currentHeight = 0;

            foreach (char c in defeat_text)
            {
                OsuSpriteText lastChar;

                AddInternal(lastChar = new OsuSpriteText
                {
                    X = currentX,
                    Y = RNG.NextSingle(-max_displacement, max_displacement),
                    Colour = Colour4.FromHex("F25757"),
                    Text = c.ToString(),
                    Font = font,
                    UseFullGlyphHeight = false,
                    Rotation = RNG.NextSingle(-max_tilt, max_tilt),
                });

                currentX += lastChar.DrawWidth + spacing;
                currentHeight = Math.Max(currentHeight, lastChar.Y + lastChar.DrawHeight);
            }

            currentX -= spacing;

            for (int i = 0; i < 3; i++)
            {
                OsuSpriteText lastChar;

                AddInternal(lastChar = new OsuSpriteText
                {
                    Anchor = Anchor.BottomLeft,
                    Origin = Anchor.BottomLeft,
                    X = currentX,
                    Colour = Colour4.FromHex("F25757"),
                    Text = ".",
                    Font = font,
                    UseFullGlyphHeight = false
                });

                currentX += lastChar.DrawWidth;
                currentHeight = Math.Max(currentHeight, lastChar.Y + lastChar.DrawHeight);
            }

            // Note that although we're doing our best to compute the height, parts of characters will still peek out the bounds.
            // It's not worth making sure that the characters are fully contained within the bounds - for the most part we care about positioning.

            Width = currentX;
            Height = currentHeight;
        }

        public override TransformSequence<ResultText> PlayAnimation()
        {
            int delay = 0;
            double endTime = 0;

            foreach (var child in InternalChildren)
            {
                child.FinishTransforms(true);

                float initialDisplacement = child.Y;
                float initialRotation = child.Rotation;

                child.FadeOut()
                     .MoveToY(-100)
                     .RotateTo(0);

                using (BeginDelayedSequence(delay))
                {
                    child.FadeIn(100)
                         .MoveToY(initialDisplacement, 500, Easing.OutElasticQuarter);

                    child.RotateTo(initialRotation, 300);
                }

                delay += 50;
                endTime = Math.Max(endTime, child.LatestTransformEndTime);
            }

            return ((ResultText)this).Delay(endTime - Time.Current);
        }
    }
}
