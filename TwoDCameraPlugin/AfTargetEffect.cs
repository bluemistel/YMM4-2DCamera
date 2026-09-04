using System.ComponentModel.DataAnnotations;
using YukkuriMovieMaker.Commons;
using YukkuriMovieMaker.Controls;
using YukkuriMovieMaker.Exo;
using YukkuriMovieMaker.Player.Video;
using YukkuriMovieMaker.Plugin;
using YukkuriMovieMaker.Plugin.Effects;

namespace TwoDCameraPlugin;

/// <summary>
/// ピントを合わせたいアイテムに挿す発信役のマーカーエフェクト。
/// 映像には一切手を加えず、自アイテムのワールド座標を毎フレーム共有ストアへ発信する。
/// 同じチャンネルを指定した「2Dカメラ」エフェクトがこの位置に自動でピントを合わせる。
/// </summary>
[VideoEffect("AFターゲット", ["描画"], ["AF", "オートフォーカス", "2D-Camera", "被写界深度"], IsAviUtlSupported = false)]
[PluginDetails(AuthorName = "あおもや", ContentId = "sm46761868")]
public class AfTargetEffect : VideoEffectBase
{
    public override string Label => "AFターゲット";

    [Display(GroupName = "AF設定", Name = "AFチャンネル", Description = "同じチャンネルを指定した「2Dカメラ」がこのアイテムにピントを合わせる")]
    [EnumComboBox]
    public AfChannel Channel { get => channel; set => Set(ref channel, value); }
    AfChannel channel = AfChannel.Ch1;

    public override IEnumerable<string> CreateExoVideoFilters(int keyFrameIndex, ExoOutputDescription exoOutputDescription) => [];

    public override IVideoEffectProcessor CreateVideoEffect(IGraphicsDevicesAndContext devices) => new AfTargetProcessor(this);

    protected override IEnumerable<IAnimatable> GetAnimatables() => [];
}
