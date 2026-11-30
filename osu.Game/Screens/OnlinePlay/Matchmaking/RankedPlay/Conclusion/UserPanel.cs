// Copyright (c) ppy Pty Ltd <contact@ppy.sh>. Licensed under the MIT Licence.
// See the LICENCE file in the repository root for full licence text.

using osu.Framework.Allocation;
using osu.Framework.Graphics;
using osu.Framework.Graphics.Containers;
using osu.Framework.Graphics.Shapes;
using osu.Game.Graphics;
using osu.Game.Graphics.Sprites;
using osu.Game.Online.API.Requests.Responses;
using osu.Game.Users.Drawables;
using osuTK;
using osuTK.Graphics;

namespace osu.Game.Screens.OnlinePlay.Matchmaking.RankedPlay.Conclusion
{
    public partial class UserPanel : CompositeDrawable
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
}
