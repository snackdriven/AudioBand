using System.Collections.Generic;
using AudioBand.Models;
using AudioBand.Settings.MappingProfiles;
using AudioBand.Settings.Migrations;
using AudioBand.Settings.Models.V3;
using AudioBand.Settings.Models.V4;
using Mapster;
using Xunit;

namespace AudioBand.Test
{
    public class MappingReplacementTests
    {
        [Fact]
        public void CurrentSettings_RepairsNullsWithoutChangingProfileIdentity()
        {
            var settings = new SettingsV4 { Profiles = new List<UserProfile> { new UserProfile { Name = "Saved", CustomLabels = new List<CustomLabel> { new CustomLabel() } } } };
            var copy = settings.Adapt<SettingsV4>(new CurrentSettingsProfile());
            Assert.Equal("Saved", copy.Profiles[0].Name);
            Assert.NotSame(settings.Profiles[0], copy.Profiles[0]);
            Assert.NotNull(copy.Profiles[0].AlbumArt);
            Assert.NotNull(copy.Profiles[0].CustomLabels);
            Assert.NotSame(settings.Profiles[0].CustomLabels, copy.Profiles[0].CustomLabels);
            Assert.Same(settings.Profiles[0].CustomLabels[0], copy.Profiles[0].CustomLabels[0]);
            Assert.NotNull(copy.Profiles[0].VolumeButton);
            Assert.Empty(new SettingsV4().Adapt<SettingsV4>(new CurrentSettingsProfile()).Profiles);
        }

        [Fact]
        public void LegacyMigration_PreservesSchemaVersionAndSourceSettings()
        {
            var sources = new List<AudioSourceSettings> { new AudioSourceSettings { AudioSourceName = "Saved source" } };
            var source = new SettingsV3 { AudioSourceSettings = sources, Profiles = new Dictionary<string, ProfileV3> { { "Saved", new ProfileV3 { NextButtonSettings = new NextButton() } } } };
            var result = (SettingsV4)new V3ToV4().MigrateSetting(source);
            Assert.Equal(source.Version, result.Version);
            Assert.Equal("Saved", result.Profiles[0].Name);
            Assert.Same(sources[0], result.AudioSourceSettings[0]);
            Assert.NotNull(result.Profiles[0].VolumeButton);
        }

        [Fact]
        public void LegacyV2_ButtonImagesAndAddedDefaultsSurviveMigration()
        {
            var source = new AudioBand.Settings.Models.V2.SettingsV2 { NextButtonSettings = new AudioBand.Settings.Models.V2.NextButtonSettings { ImagePath = "custom.png" } };
            var result = (SettingsV3)new V2ToV3().MigrateSetting(source);
            var profile = result.Profiles[SettingsV3.DefaultProfileName];
            Assert.Equal("custom.png", profile.NextButtonSettings.Content.ImagePath);
            Assert.Equal("custom.png", profile.NextButtonSettings.Content.HoveredImagePath);
            Assert.Equal("custom.png", profile.NextButtonSettings.Content.ClickedImagePath);
            Assert.Equal(PositionAnchor.TopLeft, profile.NextButtonSettings.Anchor);
            Assert.NotNull(profile.RepeatModeButtonSettings);
            Assert.Empty(result.AudioSourceSettings);
            Assert.Empty(profile.CustomLabelSettings);
        }
    }
}
