// Copyright (c) ppy Pty Ltd <contact@ppy.sh>. Licensed under the MIT Licence.
// See the LICENCE file in the repository root for full licence text.

using NUnit.Framework;
using osu.Framework.Graphics;
using osu.Game.Graphics;
using osu.Game.Screens.OnlinePlay.Matchmaking.RankedPlay.Conclusion;

namespace osu.Game.Tests.Visual.RankedPlay.Conclusion
{
    public partial class TestSceneVictoryText : OsuTestScene
    {
        private readonly VictoryText text;

        public TestSceneVictoryText()
        {
            Add(text = new VictoryText(OsuFont.TorusAlternate.With(size: 96, weight: FontWeight.Bold))
            {
                Anchor = Anchor.Centre,
                Origin = Anchor.Centre
            });
        }

        [Test]
        public void TestAnimation()
        {
            AddStep("play animation", () => text.PlayAnimation());
        }
    }
}
