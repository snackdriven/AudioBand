using AudioBand.Settings.Models.V1;
using Mapster;

namespace AudioBand.Settings.MappingProfiles
{
    /// <summary>
    /// Mapping profile from settings version 1 <see cref="AudioBandSettings"/> to settings version 2 <see cref="AudioBand.Settings.Models.V2"/>.
    /// </summary>
    public class SettingsV1ToSettingsV2Profile : TypeAdapterConfig
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="SettingsV1ToSettingsV2Profile"/> class.
        /// </summary>
        public SettingsV1ToSettingsV2Profile()
        {
            Default.AddDestinationTransform(DestinationTransform.EmptyCollectionIfNull);
            Default.ShallowCopyForSameType(true);
            NewConfig<AudioBand.Models.CustomLabel, AudioBand.Models.CustomLabel>().MapWith(source => source);
            NewConfig<AudioBand.Models.AudioSourceSettings, AudioBand.Models.AudioSourceSettings>().MapWith(source => source);
            NewConfig<AudioBand.Models.AudioSourceSetting, AudioBand.Models.AudioSourceSetting>().MapWith(source => source);
            NewConfig<System.Collections.Generic.List<AudioBand.Models.CustomLabel>, System.Collections.Generic.List<AudioBand.Models.CustomLabel>>().ShallowCopyForSameType(false);
            NewConfig<System.Collections.Generic.List<AudioBand.Models.AudioSourceSettings>, System.Collections.Generic.List<AudioBand.Models.AudioSourceSettings>>().ShallowCopyForSameType(false);
            NewConfig<System.Collections.Generic.List<AudioBand.Models.AudioSourceSetting>, System.Collections.Generic.List<AudioBand.Models.AudioSourceSetting>>().ShallowCopyForSameType(false);
            NewConfig<Models.V1.AudioSourceSetting, Models.V2.AudioSourceSetting>();
            NewConfig<Models.V1.AlbumArtAppearance, Models.V2.AlbumArtSettings>();
            NewConfig<Models.V1.AudioBandAppearance, Models.V2.AudioBandSettings>();
            NewConfig<Models.V1.NextSongButtonAppearance, Models.V2.NextButtonSettings>();
            NewConfig<Models.V1.PlayPauseButtonAppearance, Models.V2.PlayPauseButtonSettings>();
            NewConfig<Models.V1.PreviousSongButtonAppearance, Models.V2.PreviousButtonSettings>();
            NewConfig<Models.V1.ProgressBarAppearance, Models.V2.ProgressBarSettings>();
            NewConfig<Models.V1.AlbumArtPopupAppearance, Models.V2.AlbumArtPopupSettings>()
                .Map(dest => dest.XPosition, source => source.XOffset);
            NewConfig<Models.V1.TextAppearance, Models.V2.CustomLabelSettings>();
            NewConfig<Models.V1.AudioSourceSettingsCollection, Models.V2.AudioSourceSettings>()
                .Map(dest => dest.AudioSourceName, source => source.Name);
            NewConfig<AudioBandSettings, Models.V2.SettingsV2>()
                .Map(dest => dest.AlbumArtPopupSettings, source => source.AlbumArtPopupAppearance)
                .Map(dest => dest.AlbumArtSettings, source => source.AlbumArtAppearance)
                .Map(dest => dest.AudioBandSettings, source => source.AudioBandAppearance)
                .Map(dest => dest.NextButtonSettings, source => source.NextSongButtonAppearance)
                .Map(dest => dest.PlayPauseButtonSettings, source => source.PlayPauseButtonAppearance)
                .Map(dest => dest.PreviousButtonSettings, source => source.PreviousSongButtonAppearance)
                .Map(dest => dest.ProgressBarSettings, source => source.ProgressBarAppearance)
                .Map(dest => dest.CustomLabelSettings, source => source.TextAppearances)
                .Ignore(dest => dest.Version);
        }
    }
}
