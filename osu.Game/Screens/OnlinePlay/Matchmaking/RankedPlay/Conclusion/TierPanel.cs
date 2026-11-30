// Copyright (c) ppy Pty Ltd <contact@ppy.sh>. Licensed under the MIT Licence.
// See the LICENCE file in the repository root for full licence text.

using osu.Framework.Allocation;
using osu.Framework.Extensions;
using osu.Framework.Graphics;
using osu.Framework.Graphics.Containers;
using osu.Framework.Graphics.Shapes;
using osu.Game.Online.API.Requests.Responses;
using osu.Game.Online.RankedPlay;
using osu.Game.Rulesets;
using osu.Game.Screens.OnlinePlay.Matchmaking.RankedPlay.Components;
using osuTK;
using osuTK.Graphics;

namespace osu.Game.Screens.OnlinePlay.Matchmaking.RankedPlay.Conclusion
{
    public partial class TierPanel : CompositeDrawable
    {
        private readonly int ratingBefore;
        private readonly int ratingAfter;

        [Resolved]
        private RulesetStore rulesetStore { get; set; } = null!;

        [Resolved]
        private IRankedPlayDivisionStore divisionStore { get; set; } = null!;

        public TierPanel(int ratingBefore, int ratingAfter)
        {
            this.ratingBefore = ratingBefore;
            this.ratingAfter = ratingAfter;

            Size = new Vector2(485, 180);
        }

        [BackgroundDependencyLoader]
        private void load()
        {
            APIRankedPlayDivision division = divisionStore.GetDivisionForRating(ratingAfter).GetResultSafely()!;
            RulesetInfo ruleset = rulesetStore.GetRuleset("osu")!;

            InternalChildren = new Drawable[]
            {
                new Container
                {
                    RelativeSizeAxes = Axes.Both,
                    Colour = Color4.Black,
                    Alpha = 0.25f,
                    Masking = true,
                    CornerRadius = 20,
                    Child = new Box
                    {
                        RelativeSizeAxes = Axes.Both
                    }
                },
                new Container
                {
                    RelativeSizeAxes = Axes.Both,
                    Padding = new MarginPadding { Horizontal = 24 },
                    Children = new Drawable[]
                    {
                        new DivisionBadge(division, ruleset)
                        {
                            Anchor = Anchor.CentreLeft,
                            Origin = Anchor.CentreLeft,
                            Scale = new Vector2(1.333f)
                        },
                        new FillFlowContainer
                        {
                            Anchor = Anchor.CentreRight,
                            Origin = Anchor.CentreRight,
                            AutoSizeAxes = Axes.Both,
                            Direction = FillDirection.Vertical,
                            Spacing = new Vector2(8),
                            Children = new Drawable[]
                            {
                                new TierPanelTierPill(division),
                                new TierPanelRatingPill(ratingAfter),
                                new TierPanelRatingChangePill(ratingBefore, ratingAfter)
                            }
                        }
                    }
                }
            };
        }
    }
}
