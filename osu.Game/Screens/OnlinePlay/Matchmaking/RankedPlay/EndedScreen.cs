// Copyright (c) ppy Pty Ltd <contact@ppy.sh>. Licensed under the MIT Licence.
// See the LICENCE file in the repository root for full licence text.

using System;
using System.Linq;
using osu.Framework.Allocation;
using osu.Framework.Audio;
using osu.Framework.Extensions;
using osu.Framework.Graphics;
using osu.Framework.Graphics.Audio;
using osu.Framework.Graphics.Containers;
using osu.Framework.Graphics.Shapes;
using osu.Framework.Graphics.Sprites;
using osu.Framework.Localisation;
using osu.Game.Database;
using osu.Game.Graphics;
using osu.Game.Graphics.Containers;
using osu.Game.Graphics.Sprites;
using osu.Game.Graphics.UserInterface;
using osu.Game.Online.API;
using osu.Game.Online.API.Requests.Responses;
using osu.Game.Online.Matchmaking;
using osu.Game.Online.Multiplayer;
using osu.Game.Online.Multiplayer.MatchTypes.RankedPlay;
using osu.Game.Online.RankedPlay;
using osu.Game.Rulesets;
using osu.Game.Screens.OnlinePlay.Matchmaking.Queue;
using osu.Game.Screens.OnlinePlay.Matchmaking.RankedPlay.Components;
using osu.Game.Users.Drawables;
using osuTK;
using osuTK.Graphics;

namespace osu.Game.Screens.OnlinePlay.Matchmaking.RankedPlay
{
    public partial class EndedScreen : RankedPlaySubScreen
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

            // Drawable[] pieces =
            // [
            //     titleText,
            //     titleSeparator,
            //     localRatingContainer,
            //     opponentRatingContainer,
            //     playAgainButton,
            //     quitButton,
            // ];
            //
            // foreach (var p in pieces)
            //     p.Hide();

            // schedule required due to FinishTransforms call in ShearedButton.
            ScheduleAfterChildren(() =>
            {
                bool localUserWon = matchInfo.RoomState.WinningUserId == Client.LocalUser!.UserID;

                const double bpm = 60000 / 142.0;

                if (localUserWon)
                {
                    // winSample.Play();

                    // using (BeginDelayedSequence(400))
                    // {
                    //     pieces[0].FadeIn();
                    //     pieces[1].FadeIn();
                    //
                    //     using (BeginDelayedSequence(bpm * 1))
                    //     {
                    //         pieces[2].FadeIn();
                    //         pieces[3].FadeIn();
                    //     }
                    //
                    //     using (BeginDelayedSequence(bpm * 2))
                    //     {
                    //         pieces[4].FadeIn();
                    //         pieces[5].FadeIn();
                    //     }
                    // }
                }
                else
                {
                    // loseSample.Play();

                    // using (BeginDelayedSequence(400))
                    // {
                    //     using (BeginDelayedSequence(bpm * 0))
                    //         pieces[0].FadeIn();
                    //     using (BeginDelayedSequence(bpm * 0.5))
                    //         pieces[1].FadeIn();
                    //     using (BeginDelayedSequence(bpm * 1))
                    //         pieces[2].FadeIn();
                    //     using (BeginDelayedSequence(bpm * 1.5))
                    //         pieces[3].FadeIn();
                    //
                    //     using (BeginDelayedSequence(bpm * 2))
                    //     {
                    //         pieces[4].FadeIn();
                    //         pieces[5].FadeIn();
                    //     }
                    // }
                }
            });
        }

        private partial class MainPanel : CompositeDrawable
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
                        Text = "VICTORY!",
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

        private partial class UserPanel : CompositeDrawable
        {
            private readonly APIUser user;

            public UserPanel(APIUser user)
            {
                this.user = user;

                Size = new Vector2(485, 100);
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
                    new FillFlowContainer
                    {
                        Anchor = Anchor.CentreLeft,
                        Origin = Anchor.CentreLeft,
                        RelativeSizeAxes = Axes.Both,
                        Direction = FillDirection.Horizontal,
                        Spacing = new Vector2(20),
                        Margin = new MarginPadding { Left = 24 },
                        Children = new Drawable[]
                        {
                            new CircularContainer
                            {
                                Anchor = Anchor.CentreLeft,
                                Origin = Anchor.CentreLeft,
                                Size = new Vector2(80),
                                Masking = true,
                                Child = new UpdateableAvatar(user)
                                {
                                    RelativeSizeAxes = Axes.Both,
                                    DelayedLoad = false
                                }
                            },
                            new OsuSpriteText
                            {
                                Anchor = Anchor.CentreLeft,
                                Origin = Anchor.CentreLeft,
                                Text = user.Username,
                                Font = OsuFont.Torus.With(size: 40, weight: FontWeight.SemiBold),
                                UseFullGlyphHeight = false,
                            }
                        }
                    }
                };
            }
        }

        private partial class TierPanel : CompositeDrawable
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

        private class TierPanelTierPill : CompositeDrawable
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

        private class TierPanelRatingPill : CompositeDrawable
        {
            private readonly int ratingAfter;

            public TierPanelRatingPill(int ratingAfter)
            {
                this.ratingAfter = ratingAfter;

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
                    new FillFlowContainer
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
                                Icon = FontAwesome.Solid.Trophy
                            },
                            new OsuSpriteText
                            {
                                Anchor = Anchor.CentreLeft,
                                Origin = Anchor.CentreLeft,
                                Font = OsuFont.Torus.With(weight: FontWeight.SemiBold, size: 28),
                                Text = ratingAfter.ToString("D"),
                                UseFullGlyphHeight = false
                            }
                        }
                    }
                };
            }
        }

        private class TierPanelRatingChangePill : CompositeDrawable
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

        private partial class ProgressionGraph : CompositeDrawable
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
}
