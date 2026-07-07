using System.Numerics;
using Vortice.Direct2D1;
using Vortice.Direct2D1.Effects;
using YukkuriMovieMaker.Commons;
using YukkuriMovieMaker.Player.Video;

namespace TwoDCameraPlugin;

/// <summary>
/// DOF: カメラ距離とピント設定から Gaussian ぼかし量を算出して入力画像に適用する。
/// FOV: DrawDescription の Zoom（見かけサイズ）と Draw（視軸からの横位置）を書き換えて
///      YMM4 本体の投影にパース強度変化を反映させる（Phase 2b 方式）。
/// 距離計算ロジックは Z_DepthofField (c) Panko200, MIT License を参考にしている。
/// </summary>
internal class TwoDCameraProcessor : IVideoEffectProcessor
{
    readonly TwoDCameraEffect item;
    readonly GaussianBlur blur;

    ID2D1Image? input;

    public ID2D1Image Output { get; }

    public TwoDCameraProcessor(IGraphicsDevicesAndContext devices, TwoDCameraEffect item)
    {
        this.item = item;

        blur = new GaussianBlur(devices.DeviceContext)
        {
            StandardDeviation = 0f,
            BorderMode = BorderMode.Hard,
            Optimization = GaussianBlurOptimization.Quality,
        };
        Output = blur.Output;
    }

    public void SetInput(ID2D1Image? input)
    {
        this.input = input;
        blur.SetInput(0, input, true);
    }

    public void ClearInput()
    {
        input = null;
        blur.SetInput(0, null, true);
    }

    public DrawDescription Update(EffectDescription desc)
    {
        var drawDesc = desc.DrawDescription;
        if (input is null)
            return drawDesc;

        long frame = desc.ItemPosition.Frame;
        long length = desc.ItemDuration.Frame;
        int fps = desc.FPS;

        // --- (1) カメラとアイテムの距離（Z_DepthofField 準拠） ---
        if (!Matrix4x4.Invert(drawDesc.Camera, out var invView))
            invView = Matrix4x4.Identity;

        // YMM4 標準のカメラ距離 1000 を基準にワールド上の視点位置を求める
        var eye = Vector3.Transform(new Vector3(0, 0, 1000), invView);
        var viewDir = Vector3.Normalize(new Vector3(-invView.M31, -invView.M32, -invView.M33));

        var itemPos = drawDesc.Draw;
        var rel = itemPos - eye;
        float axialDistance = Vector3.Dot(rel, viewDir);
        float distance = item.Mode == DistanceMode.Planar
            ? MathF.Abs(axialDistance)
            : rel.Length();

        // --- (2) DOF: 距離とピント設定からぼかし量σを算出 ---
        float focus = (float)item.FocusDistance.GetValue(frame, length, fps);
        float range = (float)item.FocusRange.GetValue(frame, length, fps);
        float maxBlur = (float)item.MaxBlur.GetValue(frame, length, fps);

        float near = focus - range / 2f;
        float far = focus + range / 2f;
        float sigma = 0f;
        if (distance < near)
            sigma = (near - distance) * (float)item.NearBlurScale.GetValue(frame, length, fps);
        else if (distance > far)
            sigma = (distance - far) * (float)item.FarBlurScale.GetValue(frame, length, fps);
        sigma = Math.Clamp(sigma, 0f, maxBlur);

        blur.StandardDeviation = sigma < 0.1f ? 0f : sigma;
        blur.BorderMode = item.FixSize ? BorderMode.Hard : BorderMode.Soft;

        // --- (3) FOV: パース強度を DrawDescription 書き換えで反映（Phase 2b） ---
        // ピンホール投影では見かけサイズ ∝ 1/distance。YMM4 既定の投影に追加倍率
        // s = (d0/distance)^(p-1) を掛けると実効的な遠近の指数を p にできる。
        // Zoom に s を掛けて見かけサイズを変え、視軸に直交する位置成分にも s を掛けて
        // オフアクシス方向（画面外周へのズレ＝真の画角変化）も一致させる。
        float p = (float)item.PerspectiveStrength.GetValue(frame, length, fps);
        if (MathF.Abs(p - 1f) < 1e-4f)
            return drawDesc;

        float d0 = focus > 1e-3f ? focus : 1000f;
        float s = MathF.Pow(d0 / MathF.Max(distance, 1e-3f), p - 1f);
        if (!float.IsFinite(s))
            return drawDesc;
        s = Math.Clamp(s, 0.01f, 100f);

        var axial = viewDir * axialDistance;
        var lateral = rel - axial;
        var newPos = eye + axial + lateral * s;

        return drawDesc with
        {
            Draw = newPos,
            Zoom = drawDesc.Zoom * s,
        };
    }

    public void Dispose()
    {
        Output.Dispose();
        blur.SetInput(0, null, true);
        blur.Dispose();
    }
}
