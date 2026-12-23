using AudioBand.Models;
using AudioBand.Settings.Models.V3;
using Mapster;

namespace AudioBand.Settings.MappingProfiles
{
    /// <summary>
    /// Maps from <see cref="UserProfile"/> to the settings profile model.
    /// </summary>
    public class UserProfileToProfileV3Profile : TypeAdapterConfig
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="UserProfileToProfileV3Profile"/> class.
        /// </summary>
        public UserProfileToProfileV3Profile()
        {
            Default.AddDestinationTransform(DestinationTransform.EmptyCollectionIfNull);
            Default.ShallowCopyForSameType(true);
            NewConfig<AudioBand.Models.CustomLabel, AudioBand.Models.CustomLabel>().MapWith(source => source);
            NewConfig<AudioBand.Models.AudioSourceSettings, AudioBand.Models.AudioSourceSettings>().MapWith(source => source);
            NewConfig<AudioBand.Models.AudioSourceSetting, AudioBand.Models.AudioSourceSetting>().MapWith(source => source);
            NewConfig<System.Collections.Generic.List<AudioBand.Models.CustomLabel>, System.Collections.Generic.List<AudioBand.Models.CustomLabel>>().ShallowCopyForSameType(false);
            NewConfig<System.Collections.Generic.List<AudioBand.Models.AudioSourceSettings>, System.Collections.Generic.List<AudioBand.Models.AudioSourceSettings>>().ShallowCopyForSameType(false);
            NewConfig<System.Collections.Generic.List<AudioBand.Models.AudioSourceSetting>, System.Collections.Generic.List<AudioBand.Models.AudioSourceSetting>>().ShallowCopyForSameType(false);
            NewConfig<UserProfile, ProfileV3>()
                .Map(dest => dest.AlbumArtPopupSettings, src => src.AlbumArtPopup)
                .Map(dest => dest.AlbumArtSettings, src => src.AlbumArt)
                .Map(dest => dest.CustomLabelSettings, src => src.CustomLabels)
                .Map(dest => dest.GeneralSettings, src => src.GeneralSettings)
                .Map(dest => dest.NextButtonSettings, src => src.NextButton)
                .Map(dest => dest.PlayPauseButtonSettings, src => src.PlayPauseButton)
                .Map(dest => dest.PreviousButtonSettings, src => src.PreviousButton)
                .Map(dest => dest.ProgressBarSettings, src => src.ProgressBar)
                .Map(dest => dest.RepeatModeButtonSettings, src => src.RepeatModeButton)
                .Map(dest => dest.ShuffleModeButtonSettings, src => src.ShuffleModeButton);
            NewConfig<ProfileV3, UserProfile>()
                .Ignore(dest => dest.Name)
                .Map(dest => dest.AlbumArtPopup, src => src.AlbumArtPopupSettings)
                .Map(dest => dest.AlbumArt, src => src.AlbumArtSettings)
                .Map(dest => dest.CustomLabels, src => src.CustomLabelSettings)
                .Map(dest => dest.GeneralSettings, src => src.GeneralSettings)
                .Map(dest => dest.NextButton, src => src.NextButtonSettings)
                .Map(dest => dest.PlayPauseButton, src => src.PlayPauseButtonSettings)
                .Map(dest => dest.PreviousButton, src => src.PreviousButtonSettings)
                .Map(dest => dest.ProgressBar, src => src.ProgressBarSettings)
                .Map(dest => dest.RepeatModeButton, src => src.RepeatModeButtonSettings)
                .Map(dest => dest.ShuffleModeButton, src => src.ShuffleModeButtonSettings);
        }
    }
}
