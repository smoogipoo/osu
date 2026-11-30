// Copyright (c) ppy Pty Ltd <contact@ppy.sh>. Licensed under the MIT Licence.
// See the LICENCE file in the repository root for full licence text.

using System;
using osu.Framework.Allocation;
using osu.Framework.Audio;
using osu.Framework.Graphics;
using osu.Framework.Graphics.Audio;
using osu.Framework.Graphics.Containers;
using osu.Framework.Localisation;
using osu.Game.Graphics;
using osu.Game.Graphics.Containers;
using osu.Game.Graphics.Sprites;
using osu.Game.Graphics.UserInterface;
using osu.Game.Screens.OnlinePlay.Matchmaking.RankedPlay.Components;
using osuTK;

namespace osu.Game.Screens.OnlinePlay.Matchmaking.RankedPlay.Conclusion
{
    public partial class ConclusionScreen : RankedPlaySubScreen
    {
        /// <summary>
        /// Invoked when the user requests to exit this screen.
        /// </summary>
        public Action<bool>? ExitRequested { get; init; }

        public override LocalisableString StageHeading => "Results";

        [Resolved]
        private RankedPlayMatchInfo matchInfo { get; set; } = null!;

        [Resolved]
        private BackgroundMusicManager backgroundMusic { get; set; } = null!;

        private OsuSpriteText titleText = null!;
        private OsuTextFlowContainer localRatingText = null!;
        private OsuTextFlowContainer opponentRatingText = null!;

        private DrawableSample winSample = null!;
        private DrawableSample loseSample = null!;

        private ShearedButton quitButton = null!;
        private ShearedButton playAgainButton = null!;

        private Container localRatingContainer = null!;
        private Container opponentRatingContainer = null!;

        [BackgroundDependencyLoader]
        private void load(OsuColour colours, AudioManager audio)
        {
            InternalChildren = new Drawable[]
            {
                new MainPanel
                {
                    Anchor = Anchor.Centre,
                    Origin = Anchor.Centre,
                    Scale = new Vector2(0.75f)
                }
            };
        }

        public override void OnEntering(RankedPlaySubScreen? previous)
        {
            base.OnEntering(previous);

            backgroundMusic.Mute();
            Scheduler.AddDelayed(() =>
            {
                backgroundMusic.Duck();
                backgroundMusic.Unmute(5000);
            }, 9000);
        }
    }
}
