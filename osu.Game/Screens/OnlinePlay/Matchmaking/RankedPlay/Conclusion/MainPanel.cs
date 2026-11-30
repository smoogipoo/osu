// Copyright (c) ppy Pty Ltd <contact@ppy.sh>. Licensed under the MIT Licence.
// See the LICENCE file in the repository root for full licence text.

using osu.Framework.Allocation;
using osu.Framework.Graphics;
using osu.Framework.Graphics.Containers;
using osu.Game.Graphics;
using osu.Game.Graphics.UserInterface;
using osu.Game.Online.API.Requests.Responses;
using osuTK;

namespace osu.Game.Screens.OnlinePlay.Matchmaking.RankedPlay.Conclusion
{
    public partial class MainPanel : CompositeDrawable
    {
        public required APIUser LocalUser { get; init; }
        public required APIUser OpponentUser { get; init; }

        [Resolved]
        private OsuColour colours { get; set; } = null!;

        private ResultText resultText = null!;
        private Drawable usersRow = null!;
        private Drawable tiersRow = null!;
        private Drawable progressionRow = null!;
        private Drawable buttonsRow = null!;

        public MainPanel()
        {
            Width = 1000;
            AutoSizeAxes = Axes.Y;
        }

        [BackgroundDependencyLoader]
        private void load()
        {
            InternalChildren = new[]
            {
                resultText = new VictoryText(OsuFont.TorusAlternate.With(size: 96, weight: FontWeight.Bold))
                {
                    Anchor = Anchor.Centre,
                    Origin = Anchor.Centre,
                },
                usersRow = new Container
                {
                    RelativeSizeAxes = Axes.X,
                    AutoSizeAxes = Axes.Y,
                    Y = 160,
                    Children = new Drawable[]
                    {
                        new UserPanel(LocalUser),
                        new UserPanel(OpponentUser)
                        {
                            Anchor = Anchor.TopRight,
                            Origin = Anchor.TopRight,
                        },
                    }
                },
                tiersRow = new Container
                {
                    RelativeSizeAxes = Axes.X,
                    AutoSizeAxes = Axes.Y,
                    Y = 280,
                    Children = new Drawable[]
                    {
                        new TierPanel(1950, 1965),
                        new TierPanel(1665, 1650)
                        {
                            Anchor = Anchor.TopRight,
                            Origin = Anchor.TopRight,
                        }
                    }
                },
                progressionRow = new Container
                {
                    RelativeSizeAxes = Axes.X,
                    AutoSizeAxes = Axes.Y,
                    Y = 480,
                    Child = new ProgressionGraph(1950, 1965)
                },
                buttonsRow = new Container
                {
                    RelativeSizeAxes = Axes.X,
                    AutoSizeAxes = Axes.Y,
                    Y = 650,
                    Children = new Drawable[]
                    {
                        new ShearedButton
                        {
                            Anchor = Anchor.Centre,
                            Origin = Anchor.Centre,
                            Text = "Back to Menu",
                            Size = new Vector2(256, 70),
                            TextSize = 20,
                            FillColour = colours.Red3,
                            DarkerColour = Colour4.FromHex("951214"),
                            LighterColour = Colour4.FromHex("F36B6D"),
                            Action = () => { },
                            X = -(160 + 128 + 26)
                        },
                        new ShearedButton
                        {
                            Anchor = Anchor.Centre,
                            Origin = Anchor.Centre,
                            Text = "Play Again",
                            Size = new Vector2(320, 90),
                            TextSize = 32,
                            FillColour = colours.Lime3,
                            DarkerColour = Colour4.FromHex("4C6B2E"),
                            LighterColour = Colour4.FromHex("B2FF66"),
                            Action = () => { }
                        },
                        new ShearedButton
                        {
                            Anchor = Anchor.Centre,
                            Origin = Anchor.Centre,
                            Text = "Match History",
                            Size = new Vector2(256, 70),
                            TextSize = 20,
                            FillColour = colours.Blue3,
                            DarkerColour = Colour4.FromHex("0F5675"),
                            LighterColour = Colour4.FromHex("66D1FF"),
                            Action = () => { },
                            X = (160 + 128 + 26)
                        }
                    }
                }
            };
        }

        public void PlayAnimation()
        {
            foreach (var child in InternalChildren)
                child.FadeOut();
        }
    }
}
