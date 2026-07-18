using Vortice.Direct2D1;
using YukkuriMovieMaker.Player.Video;

namespace TwoDCameraPlugin;

/// <summary>
/// AFターゲットのプロセッサ。自アイテムのワールド座標を共有ストアへ発信するだけで、
/// 映像は入力をそのままパススルーする（D2D エフェクトは生成しない）。
/// </summary>
internal class AfTargetProcessor(AfTargetEffect item) : IVideoEffectProcessor
{
    ID2D1Image? input;

    public ID2D1Image Output => input!;

    public void SetInput(ID2D1Image? input) => this.input = input;

    public void ClearInput() => input = null;

    public DrawDescription Update(EffectDescription desc)
    {
        var drawDesc = desc.DrawDescription;
        AfSignalStore.Publish(desc.SceneId, desc.Usage, item.Channel, drawDesc.Draw);
        return drawDesc;
    }

    public void Dispose()
    {
    }
}
