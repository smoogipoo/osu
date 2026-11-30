// Copyright (c) ppy Pty Ltd <contact@ppy.sh>. Licensed under the MIT Licence.
// See the LICENCE file in the repository root for full licence text.

using System.Linq;
using osu.Framework.Allocation;
using osu.Framework.Extensions;
using osu.Framework.Graphics;
using osu.Framework.Graphics.Containers;
using osu.Game.Database;
using osu.Game.Graphics;
using osu.Game.Graphics.Sprites;
using osu.Game.Graphics.UserInterface;
using osu.Game.Online.API;
using osu.Game.Online.API.Requests.Responses;
using osu.Game.Online.Multiplayer;
using osu.Game.Online.Multiplayer.MatchTypes.RankedPlay;
using osuTK;

namespace osu.Game.Screens.OnlinePlay.Matchmaking.RankedPlay.Conclusion
{
    public partial class MainPanel : CompositeDrawable
    {
        [Resolved]
        private MultiplayerClient client { get; set; } = null!;

        [Resolved]
        private IAPIProvider api { get; set; } = null!;

        [Resolved]
        private UserLookupCache users { get; set; } = null!;

        [Resolved]
        private OsuColour colours { get; set; } = null!;

        public MainPanel()
        {
            Width = 1000;
            AutoSizeAxes = Axes.Y;
        }

        [BackgroundDependencyLoader]
        private void load()
        {
            int localUserId = api.LocalUser.Value.OnlineID;
            int opponentUserId = ((RankedPlayRoomState)client.Room!.MatchState!).Users.Keys.Single(it => it != localUserId);

            APIUser localUser = users.GetUserAsync(localUserId).GetResultSafely() ?? api.LocalUser.Value;
            APIUser opponentUser = users.GetUserAsync(opponentUserId).GetResultSafely() ?? APIUser.UnknownUser(opponentUserId);

            InternalChildren = new Drawable[]
            {
                new OsuSpriteText
                {
                    Anchor = Anchor.TopCentre,
                    Origin = Anchor.TopCentre,
                    Text = "VICTORY!", // Todo: Localise...
                    Font = OsuFont.TorusAlternate.With(size: 96, weight: FontWeight.Bold),
                    Colour = Colour4.FromHex("6FFF3F"),
                },
                new Container
                {
                    RelativeSizeAxes = Axes.X,
                    AutoSizeAxes = Axes.Y,
                    Y = 160,
                    Children = new Drawable[]
                    {
                        new UserPanel(localUser),
                        new UserPanel(opponentUser)
                        {
                            Anchor = Anchor.TopRight,
                            Origin = Anchor.TopRight,
                        },
                    }
                },
                new Container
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
                new Container
                {
                    RelativeSizeAxes = Axes.X,
                    AutoSizeAxes = Axes.Y,
                    Y = 480,
                    Child = new ProgressionGraph(1950, 1965)
                },
                new Container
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
    }
}
