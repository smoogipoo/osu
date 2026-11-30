// Copyright (c) ppy Pty Ltd <contact@ppy.sh>. Licensed under the MIT Licence.
// See the LICENCE file in the repository root for full licence text.

using NUnit.Framework;
using osu.Framework.Allocation;
using osu.Framework.Graphics;
using osu.Game.Online.API.Requests.Responses;
using osu.Game.Overlays;
using osu.Game.Screens.OnlinePlay.Matchmaking.RankedPlay.Conclusion;
using osuTK;

namespace osu.Game.Tests.Visual.RankedPlay.Conclusion
{
    public class TestSceneMainPanel : OsuTestScene
    {
        [Cached]
        private readonly OverlayColourProvider colourProvider = new OverlayColourProvider(OverlayColourScheme.Plum);

        private readonly MainPanel panel;

        public TestSceneMainPanel()
        {
            Add(panel = new MainPanel
            {
                Anchor = Anchor.Centre,
                Origin = Anchor.Centre,
                Scale = new Vector2(0.75f),
                LocalUser = new APIUser
                {
                    Id = 2,
                    Username = "User 1",
                    CoverUrl = "https://assets.ppy.sh/user-profile-covers/13845312/53e4eda7ad3ce41f0990c041179d8ab5d553fef988835f346a8d8da0482506ec.png"
                },
                OpponentUser = new APIUser
                {
                    Id = 3,
                    Username = "User 2",
                    CoverUrl = "https://assets.ppy.sh/user-profile-covers/14102976/10144df2f1c6fb2101726e0f89087a6061bc75755d88e59a9faf2c84034f2c71.jpeg"
                }
            });
        }

        [Test]
        public void TestAnimation()
        {
            AddStep("play animation", () => panel.PlayAnimation());
        }
    }
}
