// Copyright (c) ppy Pty Ltd <contact@ppy.sh>. Licensed under the MIT Licence.
// See the LICENCE file in the repository root for full licence text.

using osu.Framework.Allocation;
using osu.Framework.Extensions;
using osu.Framework.Graphics;
using osu.Framework.Graphics.Containers;
using osu.Framework.Graphics.Shapes;
using osu.Game.Online.Matchmaking;
using osu.Game.Online.RankedPlay;
using osu.Game.Screens.OnlinePlay.Matchmaking.Queue;
using osuTK.Graphics;

namespace osu.Game.Screens.OnlinePlay.Matchmaking.RankedPlay.Conclusion
{
    public partial class ProgressionGraph : CompositeDrawable
    {
        private readonly int ratingBefore;
        private readonly int ratingAfter;

        [Resolved]
        private IRankedPlayDivisionStore divisionStore { get; set; } = null!;

        private TierProgressBar progressBar = null!;

        public ProgressionGraph(int ratingBefore, int ratingAfter)
        {
            this.ratingBefore = ratingBefore;
            this.ratingAfter = ratingAfter;
            RelativeSizeAxes = Axes.X;
            Height = 140;
        }

        [BackgroundDependencyLoader]
        private void load()
        {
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
                progressBar = new TierProgressBar
                {
                    Anchor = Anchor.CentreLeft,
                    Origin = Anchor.CentreLeft,
                    RelativeSizeAxes = Axes.X,
                    Divisions = divisionStore.GetDivisions().GetResultSafely(),
                    InitialState = new MatchmakingUserStats { Rating = ratingBefore }
                }
            };

            progressBar.UpdateState(new MatchmakingUserStats { Rating = ratingAfter });
        }
    }
}
