using System.ComponentModel.DataAnnotations;

namespace TwoDCameraPlugin;

/// <summary>AF信号のチャンネル（AFターゲット側）</summary>
public enum AfChannel
{
    [Display(Name = "チャンネル1")] Ch1 = 1,
    [Display(Name = "チャンネル2")] Ch2 = 2,
    [Display(Name = "チャンネル3")] Ch3 = 3,
    [Display(Name = "チャンネル4")] Ch4 = 4,
    [Display(Name = "チャンネル5")] Ch5 = 5,
    [Display(Name = "チャンネル6")] Ch6 = 6,
    [Display(Name = "チャンネル7")] Ch7 = 7,
    [Display(Name = "チャンネル8")] Ch8 = 8,
}

/// <summary>AF信号のチャンネル（2Dカメラ側・無効を含む）。Ch1〜Ch8 の値は <see cref="AfChannel"/> と一致させる</summary>
public enum AfChannelOrOff
{
    [Display(Name = "無効")] Off = 0,
    [Display(Name = "チャンネル1")] Ch1 = 1,
    [Display(Name = "チャンネル2")] Ch2 = 2,
    [Display(Name = "チャンネル3")] Ch3 = 3,
    [Display(Name = "チャンネル4")] Ch4 = 4,
    [Display(Name = "チャンネル5")] Ch5 = 5,
    [Display(Name = "チャンネル6")] Ch6 = 6,
    [Display(Name = "チャンネル7")] Ch7 = 7,
    [Display(Name = "チャンネル8")] Ch8 = 8,
}
