using System.ComponentModel.DataAnnotations;
using YukkuriMovieMaker.Commons;
using YukkuriMovieMaker.Controls;
using YukkuriMovieMaker.Exo;
using YukkuriMovieMaker.Player.Video;
using YukkuriMovieMaker.Plugin;
using YukkuriMovieMaker.Plugin.Effects;

namespace TwoDCameraPlugin;

/// <summary>
/// 平面的2DカメラワークにFOV（パース強弱）とDOF（Z被写界深度）を与える映像エフェクト。
/// グループ制御で標準カメラエフェクトの後段に1つ挿して使う。
/// </summary>
[VideoEffect("2Dカメラ", ["描画"], ["2D-Camera", "FOV", "被写界深度", "ぼけ", "パース"], IsAviUtlSupported = false)]
[PluginDetails(AuthorName = "あおもや", ContentId = "sm46761868")]
public class TwoDCameraEffect : VideoEffectBase
{
    public override string Label => "2Dカメラ";

    // --- 基本設定 ---

    [Display(GroupName = "基本設定", Name = "距離計算", Description = "平面=カメラ視線方向の奥行きのみ / 球面=カメラからの直線距離")]
    [EnumComboBox]
    public DistanceMode Mode { get => mode; set => Set(ref mode, value); }
    DistanceMode mode = DistanceMode.Planar;

    [Display(GroupName = "基本設定", Name = "サイズ固定", Description = "ぼかしても画像サイズを変えない（端の透け防止）")]
    [ToggleSlider]
    public bool FixSize { get => fixSize; set => Set(ref fixSize, value); }
    bool fixSize = true;

    // --- ピント設定（DOF） ---

    [Display(GroupName = "ピント設定", Name = "ピント距離", Description = "カメラからピント位置までの距離。YMM4標準のカメラ距離は1000")]
    [AnimationSlider("F0", "px", 0, 5000)]
    public Animation FocusDistance { get; } = new Animation(1000, 0, 100000);

    [Display(GroupName = "ピント設定", Name = "ピント範囲", Description = "ピント距離を中心にボケが発生しない距離の幅")]
    [AnimationSlider("F0", "px", 0, 2000)]
    public Animation FocusRange { get; } = new Animation(0, 0, 100000);

    [Display(GroupName = "ピント設定", Name = "前ボケ係数", Description = "ピントより手前のアイテムのボケの強さ（距離1あたりのぼかし量）")]
    [AnimationSlider("F3", "", 0, 0.1)]
    public Animation NearBlurScale { get; } = new Animation(0.01, 0, 1);

    [Display(GroupName = "ピント設定", Name = "後ボケ係数", Description = "ピントより奥のアイテムのボケの強さ（距離1あたりのぼかし量）")]
    [AnimationSlider("F3", "", 0, 0.1)]
    public Animation FarBlurScale { get; } = new Animation(0.01, 0, 1);

    [Display(GroupName = "ピント設定", Name = "最大ボケ量", Description = "ぼかしの上限値")]
    [AnimationSlider("F0", "px", 0, 100)]
    public Animation MaxBlur { get; } = new Animation(20, 0, 500);

    // --- AF設定 ---

    [Display(GroupName = "AF設定", Name = "AFチャンネル", Description = "「AFターゲット」エフェクトを挿したアイテムに自動でピントを合わせる。無効=手動のピント距離を使用")]
    [EnumComboBox]
    public AfChannelOrOff AfTargetChannel { get => afTargetChannel; set => Set(ref afTargetChannel, value); }
    AfChannelOrOff afTargetChannel = AfChannelOrOff.Off;

    [Display(GroupName = "AF設定", Name = "AF追従速度", Description = "ピントが追いつくまでの時定数（秒）。0=即時追従、大きいほどゆっくり追従")]
    [AnimationSlider("F2", "秒", 0, 2)]
    public Animation AfTrackingSpeed { get; } = new Animation(0.2, 0, 10);

    // --- カメラ設定（FOV） ---

    [Display(GroupName = "カメラ設定", Name = "パース強度", Description = "1=無変化 / 1未満=望遠(奥行き圧縮) / 1超=広角(遠近強調)")]
    [AnimationSlider("F2", "", 0.2, 2.0)]
    public Animation PerspectiveStrength { get; } = new Animation(1.0, 0.1, 3.0);

    public override IEnumerable<string> CreateExoVideoFilters(int keyFrameIndex, ExoOutputDescription exoOutputDescription) => [];

    public override IVideoEffectProcessor CreateVideoEffect(IGraphicsDevicesAndContext devices) => new TwoDCameraProcessor(devices, this);

    protected override IEnumerable<IAnimatable> GetAnimatables() =>
        [FocusDistance, FocusRange, NearBlurScale, FarBlurScale, MaxBlur, AfTrackingSpeed, PerspectiveStrength];
}
