namespace Cthangover.TerrainPureTests
{
    using Cthangover.Mods.Terrain;
    using System;
    using System.Text.Json;
    using Xunit;
    /// <summary>Tier contracts bound interaction bodies, density, range and update rate.</summary>
    public sealed class TerrainVegetationQualityTests
    {
        [Theory]
        [InlineData("low",.35f,.55f,false,16,.125)]
        [InlineData("medium",.65f,.8f,false,32,.1)]
        [InlineData("high",1f,1f,true,64,.067)]
        public void TierBudgetsAreExplicit(string name,float density,float range,bool shadows,int bodies,double interval)
        {var tier=TerrainVegetationQuality.Resolve(name);Assert.Equal(name,tier.Name);Assert.Equal(density,tier.Density);Assert.Equal(range,tier.Range);Assert.Equal(shadows,tier.Shadows);Assert.Equal(bodies,tier.Bodies);Assert.Equal(interval,tier.Interval);}

        [Theory]
        [InlineData("low", .45f, 40f)]
        [InlineData("medium", .60f, 95f)]
        [InlineData("high", .70f, 200f)]
        public void GrassPigmentFollowsVegetationQuality(string name, float strength, float range)
        {
            var tier = TerrainVegetationQuality.Resolve(name);
            Assert.Equal(strength, tier.GrassRootPigment);
            Assert.Equal(range, tier.GrassPigmentRange);
        }

        [Fact]
        public void AuthoredGrassBandRoundTripsAndRejectsShadowsPastNearBand()
        {
            var source = new TerrainGrassBand { ID = "terrain_base/high", FadeStart = 17, FadeEnd = 29, ShadowEnd = 11 };
            var restored = JsonSerializer.Deserialize<TerrainGrassBand>(JsonSerializer.Serialize(source));
            Assert.Equal(source.ID, restored.ID);
            Assert.Equal(source.Resolve(), restored.Resolve());
            restored.ShadowEnd = 18;
            Assert.Throws<ArgumentException>(() => restored.Resolve());
        }
    }
}
