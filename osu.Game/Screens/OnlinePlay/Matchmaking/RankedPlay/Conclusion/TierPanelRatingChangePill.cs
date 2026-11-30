// Copyright (c) ppy Pty Ltd <contact@ppy.sh>. Licensed under the MIT Licence.
// See the LICENCE file in the repository root for full licence text.

using System;
using osu.Framework.Allocation;
using osu.Framework.Graphics;
using osu.Framework.Graphics.Containers;
using osu.Framework.Graphics.Shapes;
using osu.Framework.Graphics.Sprites;
using osu.Game.Graphics;
using osu.Game.Graphics.Sprites;
using osuTK;
using osuTK.Graphics;

namespace osu.Game.Screens.OnlinePlay.Matchmaking.RankedPlay.Conclusion
{
    public class TierPanelRatingChangePill : CompositeDrawable
    {
        private readonly int ratingBefore;
        private readonly int ratingAfter;

        public TierPanelRatingChangePill(int ratingBefore, int ratingAfter)
        {
            this.ratingBefore = ratingBefore;
            this.ratingAfter = ratingAfter;

            Size = new Vector2(168, 42);
        }

        [BackgroundDependencyLoader]
        private void load()
        {
            Drawable content;

            InternalChildren = new[]
            {
                new CircularContainer
                {
                    RelativeSizeAxes = Axes.Both,
                    Colour = Color4.Black,
                    Alpha = 0.25f,
                    Masking = true,
                    Child = new Box
                    {
                        RelativeSizeAxes = Axes.Both
                    }
                },
                content = new FillFlowContainer
                {
                    Anchor = Anchor.Centre,
                    Origin = Anchor.Centre,
                    AutoSizeAxes = Axes.Both,
                    Spacing = new Vector2(12),
                    Direction = FillDirection.Horizontal,
                    Children = new Drawable[]
                    {
                        new SpriteIcon
                        {
                            Anchor = Anchor.CentreLeft,
                            Origin = Anchor.CentreLeft,
                            Size = new Vector2(20),
                            Icon = FontAwesome.Solid.ArrowUp
                        },
                        new OsuSpriteText
                        {
                            Anchor = Anchor.CentreLeft,
                            Origin = Anchor.CentreLeft,
                            Font = OsuFont.Torus.With(weight: FontWeight.SemiBold, size: 28),
                            Text = Math.Abs(ratingAfter - ratingBefore).ToString("D"),
                            UseFullGlyphHeight = false
                        }
                    }
                }
            };

            if (ratingAfter > ratingBefore)
                content.Colour = Colour4.FromHex("6FFF3F");
            else if (ratingAfter < ratingBefore)
                content.Colour = Colour4.FromHex("F25757");
            else
                content.Colour = Colour4.FromHex("FFD861");
        }
    }
}
