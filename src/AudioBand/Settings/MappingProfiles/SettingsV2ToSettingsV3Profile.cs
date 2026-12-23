using AudioBand.Models;
using AudioBand.Settings.Models.V3;
using Mapster;
using System.Collections.Generic;

namespace AudioBand.Settings.MappingProfiles
{
    /// <summary>
    /// Mapping profile to maps a version 2 settings <see cref="AudioBand.Settings.Models.V2.SettingsV2"/> to a version 3 settings <see cref="SettingsV3"/>.
    /// </summary>
    public class SettingsV2ToSettingsV3Profile : TypeAdapterConfig
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="SettingsV2ToSettingsV3Profile"/> class.
        /// </summary>
        public SettingsV2ToSettingsV3Profile()
        {
            Default.AddDestinationTransform(DestinationTransform.EmptyCollectionIfNull);
            Default.ShallowCopyForSameType(true);
            NewConfig<AudioBand.Models.CustomLabel, AudioBand.Models.CustomLabel>().MapWith(source => source);
            NewConfig<AudioBand.Models.AudioSourceSettings, AudioBand.Models.AudioSourceSettings>().MapWith(source => source);
            NewConfig<AudioBand.Models.AudioSourceSetting, AudioBand.Models.AudioSourceSetting>().MapWith(source => source);
            NewConfig<System.Collections.Generic.List<AudioBand.Models.CustomLabel>, System.Collections.Generic.List<AudioBand.Models.CustomLabel>>().ShallowCopyForSameType(false);
            NewConfig<System.Collections.Generic.List<AudioBand.Models.AudioSourceSettings>, System.Collections.Generic.List<AudioBand.Models.AudioSourceSettings>>().ShallowCopyForSameType(false);
            NewConfig<System.Collections.Generic.List<AudioBand.Models.AudioSourceSetting>, System.Collections.Generic.List<AudioBand.Models.AudioSourceSetting>>().ShallowCopyForSameType(false);
            NewConfig<Models.V2.CustomLabelSettings, CustomLabel>()
                    .Map(dest => dest.Anchor, source => PositionAnchor.TopLeft)
                    .Ignore(dest => dest.ScrollBehavior)
                    .Ignore(dest => dest.TextOverflow)
                    .Ignore(dest => dest.LeftFadeOffset)
                    .Ignore(dest => dest.RightFadeOffset)
                    .Ignore(dest => dest.FadeEffect)
                    .Ignore(dest => dest.BorderColor)
                    .Ignore(dest => dest.BorderThickness)
                    .Ignore(dest => dest.BorderCornerRadius);
            NewConfig<Models.V2.AudioSourceSettings, AudioSourceSettings>();
            NewConfig<Models.V2.NextButtonSettings, NextButton>()
                .Map(dest => dest.Anchor, source => PositionAnchor.TopLeft)
                .Map(dest => dest.Content, source => new ButtonContent { ImagePath = source.ImagePath, HoveredImagePath = source.ImagePath, ClickedImagePath = source.ImagePath, ContentType = ButtonContentType.Image })
                .Ignore(dest => dest.CornerRadius)
                .Ignore(dest => dest.BackgroundColor)
                .Ignore(dest => dest.HoveredBackgroundColor)
                .Ignore(dest => dest.ClickedBackgroundColor);
            NewConfig<Models.V2.PreviousButtonSettings, PreviousButton>()
                .Map(dest => dest.Anchor, source => PositionAnchor.TopLeft)
                .Map(dest => dest.Content, source => new ButtonContent { ImagePath = source.ImagePath, HoveredImagePath = source.ImagePath, ClickedImagePath = source.ImagePath, ContentType = ButtonContentType.Image })
                .Ignore(dest => dest.CornerRadius)
                .Ignore(dest => dest.BackgroundColor)
                .Ignore(dest => dest.HoveredBackgroundColor)
                .Ignore(dest => dest.ClickedBackgroundColor);
            NewConfig<Models.V2.PlayPauseButtonSettings, PlayPauseButton>()
                .Map(dest => dest.Anchor, source => PositionAnchor.TopLeft)
                .Ignore(dest => dest.CornerRadius)
                .Ignore(dest => dest.BackgroundColor)
                .Ignore(dest => dest.HoveredBackgroundColor)
                .Ignore(dest => dest.ClickedBackgroundColor)
                .Map(dest => dest.PlayContent, source => new ButtonContent { ImagePath = source.PlayButtonImagePath, HoveredImagePath = source.PlayButtonImagePath, ClickedImagePath = source.PlayButtonImagePath, ContentType = ButtonContentType.Image })
                .Map(dest => dest.PauseContent, source => new ButtonContent { ImagePath = source.PauseButtonImagePath, HoveredImagePath = source.PauseButtonImagePath, ClickedImagePath = source.PauseButtonImagePath, ContentType = ButtonContentType.Image });
            NewConfig<Models.V2.ProgressBarSettings, ProgressBar>()
                .Map(dest => dest.Anchor, source => PositionAnchor.TopLeft)
                .Ignore(dest => dest.HoverColor)
                .Ignore(dest => dest.ForegroundGradientColor)
                .Ignore(dest => dest.ProgressBarThumbColor)
                .Ignore(dest => dest.ThumbBorderColor);
            NewConfig<Models.V2.AudioBandSettings, AudioBand.Models.GeneralSettings>()
                .Ignore(dest => dest.BackgroundColor);
            NewConfig<Models.V2.AlbumArtSettings, AlbumArt>()
                .Map(dest => dest.Anchor, source => PositionAnchor.TopLeft)
                .Ignore(dest => dest.CornerRadius);
            NewConfig<Models.V2.AlbumArtPopupSettings, AlbumArtPopup>();
            NewConfig<Models.V2.SettingsV2, ProfileV3>()
                .Map(dest => dest.AlbumArtPopupSettings, source => source.AlbumArtPopupSettings)
                .Map(dest => dest.AlbumArtSettings, source => source.AlbumArtSettings)
                .Map(dest => dest.GeneralSettings, source => source.AudioBandSettings)
                .Map(dest => dest.CustomLabelSettings, source => source.CustomLabelSettings)
                .Map(dest => dest.NextButtonSettings, source => source.NextButtonSettings)
                .Map(dest => dest.PlayPauseButtonSettings, source => source.PlayPauseButtonSettings)
                .Map(dest => dest.PreviousButtonSettings, source => source.PreviousButtonSettings)
                .Map(dest => dest.ProgressBarSettings, source => source.ProgressBarSettings)
                .Map(dest => dest.RepeatModeButtonSettings, source => new RepeatModeButton())
                .Map(dest => dest.ShuffleModeButtonSettings, source => new ShuffleModeButton());
            NewConfig<Models.V2.SettingsV2, Dictionary<string, ProfileV3>>().MapWith(source => new Dictionary<string, ProfileV3> { { SettingsV3.DefaultProfileName, source.Adapt<ProfileV3>(this) } });
            NewConfig<Models.V2.AudioSourceSetting, AudioSourceSetting>();
            NewConfig<Models.V2.SettingsV2, SettingsV3>()
                .Ignore(dest => dest.Version)
                .Map(dest => dest.AudioSourceSettings, source => source.AudioSourceSettings)
                .Map(dest => dest.Profiles, source => source)
                .Map(dest => dest.CurrentProfileName, source => SettingsV3.DefaultProfileName);
        }

    }
}
