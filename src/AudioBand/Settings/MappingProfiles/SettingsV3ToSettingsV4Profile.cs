using AudioBand.Models;
using AudioBand.Settings.Models.V3;
using AudioBand.Settings.Models.V4;
using Mapster;
using System.Collections.Generic;

namespace AudioBand.Settings.MappingProfiles
{
    /// <summary>
    /// Mapping profile that maps from version 3 settings to version 4 settings.
    /// </summary>
    public class SettingsV3ToSettingsV4Profile : TypeAdapterConfig
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="SettingsV3ToSettingsV4Profile"/> class.
        /// </summary>
        public SettingsV3ToSettingsV4Profile()
        {
            Default.AddDestinationTransform(DestinationTransform.EmptyCollectionIfNull);
            Default.ShallowCopyForSameType(true);
            NewConfig<AudioBand.Models.CustomLabel, AudioBand.Models.CustomLabel>().MapWith(source => source);
            NewConfig<AudioBand.Models.AudioSourceSettings, AudioBand.Models.AudioSourceSettings>().MapWith(source => source);
            NewConfig<AudioBand.Models.AudioSourceSetting, AudioBand.Models.AudioSourceSetting>().MapWith(source => source);
            NewConfig<System.Collections.Generic.List<AudioBand.Models.CustomLabel>, System.Collections.Generic.List<AudioBand.Models.CustomLabel>>().ShallowCopyForSameType(false);
            NewConfig<System.Collections.Generic.List<AudioBand.Models.AudioSourceSettings>, System.Collections.Generic.List<AudioBand.Models.AudioSourceSettings>>().ShallowCopyForSameType(false);
            NewConfig<System.Collections.Generic.List<AudioBand.Models.AudioSourceSetting>, System.Collections.Generic.List<AudioBand.Models.AudioSourceSetting>>().ShallowCopyForSameType(false);
            NewConfig<SettingsV3, SettingsV4>()
                .Map(dest => dest.AudioSource, src => src.AudioSource)
                .Map(dest => dest.CurrentProfileName, src => src.CurrentProfileName)
                .Map(dest => dest.AudioSourceSettings, src => src.AudioSourceSettings)
                .Map(dest => dest.AudioBandSettings, src => new AudioBandSettings())
                .Map(dest => dest.Profiles, src => src.Profiles);
            NewConfig<KeyValuePair<string, ProfileV3>, UserProfile>()
                .Map(dest => dest.Version, src => "v0.0.1")
                .Map(dest => dest.Name, src => src.Key)
                .Map(dest => dest.AlbumArtPopup, src => src.Value.AlbumArtPopupSettings)
                .Map(dest => dest.AlbumArt, src => src.Value.AlbumArtSettings)
                .Map(dest => dest.CustomLabels, src => src.Value.CustomLabelSettings)
                .Map(dest => dest.GeneralSettings, src => src.Value.GeneralSettings)
                .Map(dest => dest.NextButton, src => src.Value.NextButtonSettings)
                .Map(dest => dest.PlayPauseButton, src => src.Value.PlayPauseButtonSettings)
                .Map(dest => dest.PreviousButton, src => src.Value.PreviousButtonSettings)
                .Map(dest => dest.ProgressBar, src => src.Value.ProgressBarSettings)
                .Map(dest => dest.RepeatModeButton, src => src.Value.RepeatModeButtonSettings)
                .Map(dest => dest.ShuffleModeButton, src => src.Value.ShuffleModeButtonSettings)
                .Map(dest => dest.VolumeButton, src => new VolumeButton())
                .Map(dest => dest.LikeButton, src => new LikeButton());
        }
    }
}
