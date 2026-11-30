// Copyright (c) ppy Pty Ltd <contact@ppy.sh>. Licensed under the MIT Licence.
// See the LICENCE file in the repository root for full licence text.

using osu.Framework.Allocation;
using osu.Framework.Graphics;
using osu.Framework.Graphics.Containers;
using osu.Framework.Graphics.Shapes;
using osu.Game.Graphics;
using osu.Game.Graphics.Sprites;
using osu.Game.Online.API.Requests.Responses;
using osuTK;
using osuTK.Graphics;

namespace osu.Game.Screens.OnlinePlay.Matchmaking.RankedPlay.Conclusion
{
    public class TierPanelTierPill : CompositeDrawable
    {
        private readonly APIRankedPlayDivision division;

        public TierPanelTierPill(APIRankedPlayDivision division)
        {
            this.division = division;

            Size = new Vector2(168, 42);
        }

        [BackgroundDependencyLoader]
        private void load()
        {
            InternalChildren = new Drawable[]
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
                new OsuSpriteText
                {
                    Anchor = Anchor.Centre,
                    Origin = Anchor.Centre,
                    Colour = OsuColour.ForRankingTier(division.Tier),
                    UseFullGlyphHeight = false,
                    Font = OsuFont.Torus.With(weight: FontWeight.Bold, size: 28),
                    Text = division.DisplayName
                }
            };
        }
    }
}
