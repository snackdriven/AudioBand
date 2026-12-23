using AudioBand.Models;
using Mapster;
using System.Collections.Generic;
using CurrentSettings = AudioBand.Settings.Models.V4.SettingsV4;

namespace AudioBand.Settings.MappingProfiles
{
    /// <summary>
    /// Maps a settings v3 object to itself and fixes any null settings.
    /// </summary>
    internal class CurrentSettingsProfile : TypeAdapterConfig
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="CurrentSettingsProfile"/> class.
        /// </summary>
        public CurrentSettingsProfile()
        {
            Default.ShallowCopyForSameType(true);
            NewConfig<AudioBand.Models.CustomLabel, AudioBand.Models.CustomLabel>().MapWith(source => source);
            NewConfig<AudioBand.Models.AudioSourceSettings, AudioBand.Models.AudioSourceSettings>().MapWith(source => source);
            NewConfig<AudioBand.Models.AudioSourceSetting, AudioBand.Models.AudioSourceSetting>().MapWith(source => source);
            NewConfig<System.Collections.Generic.List<AudioBand.Models.CustomLabel>, System.Collections.Generic.List<AudioBand.Models.CustomLabel>>().ShallowCopyForSameType(false);
            NewConfig<System.Collections.Generic.List<AudioBand.Models.AudioSourceSettings>, System.Collections.Generic.List<AudioBand.Models.AudioSourceSettings>>().ShallowCopyForSameType(false);
            NewConfig<System.Collections.Generic.List<AudioBand.Models.AudioSourceSetting>, System.Collections.Generic.List<AudioBand.Models.AudioSourceSetting>>().ShallowCopyForSameType(false);
            NewConfig<List<UserProfile>, List<UserProfile>>().ShallowCopyForSameType(false);
            Default.AddDestinationTransform(DestinationTransform.EmptyCollectionIfNull);
            NewConfig<CurrentSettings, CurrentSettings>()
                .ShallowCopyForSameType(false)
                .Map(dest => dest.Profiles, src => src.Profiles ?? new List<UserProfile>());
            NewConfig<UserProfile, UserProfile>()
                .ShallowCopyForSameType(false)
                .Map(dest => dest.AlbumArtPopup, src => src.AlbumArtPopup ?? new AlbumArtPopup())
                .Map(dest => dest.AlbumArt, src => src.AlbumArt ?? new AlbumArt())
                .Map(dest => dest.GeneralSettings, src => src.GeneralSettings ?? new AudioBand.Models.GeneralSettings())
                .Map(dest => dest.CustomLabels, src => src.CustomLabels ?? new List<CustomLabel>())
                .Map(dest => dest.NextButton, src => src.NextButton ?? new NextButton())
                .Map(dest => dest.PlayPauseButton, src => src.PlayPauseButton ?? new PlayPauseButton())
                .Map(dest => dest.PreviousButton, src => src.PreviousButton ?? new PreviousButton())
                .Map(dest => dest.ProgressBar, src => src.ProgressBar ?? new ProgressBar())
                .Map(dest => dest.RepeatModeButton, src => src.RepeatModeButton ?? new RepeatModeButton())
                .Map(dest => dest.ShuffleModeButton, src => src.ShuffleModeButton ?? new ShuffleModeButton())
                .Map(dest => dest.VolumeButton, src => src.VolumeButton ?? new VolumeButton());
        }
    }
}
