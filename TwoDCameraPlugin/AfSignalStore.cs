using System.Collections.Concurrent;
using System.Numerics;
using YukkuriMovieMaker.Player.Video;

namespace TwoDCameraPlugin;

/// <summary>
/// AFターゲット → 2Dカメラ間でターゲット位置を受け渡す共有ストア。
/// YMM4 プラグイン API には他アイテムの座標を問い合わせる手段が無いため、
/// 対象アイテム側の AFターゲットエフェクトが毎フレーム発信した位置をここに保持する。
///
/// キーはシーンID・チャンネルで分離し、その中で用途（Usage: プレビュー/エクスポート等）別に
/// 最新値を保持する。受信側はまず自分と同じ Usage の値を使い、無ければ同一シーン・同一チャンネルの
/// 最新の発信値へフォールバックする。YMM4 は一時停止時などに別 Usage で再描画することがあり、
/// その Usage でまだ AFターゲットが評価されていないと値が存在しないため、
/// フォールバックが無いとボケ量が一瞬手動ピント距離ベースに変わってしまう。
/// エクスポート時は毎フレーム自 Usage の値が発信されるため、フォールバックが混入することはない。
/// </summary>
internal static class AfSignalStore
{
    static long sequence;

    static readonly ConcurrentDictionary<
        (Guid SceneId, AfChannel Channel),
        ConcurrentDictionary<TimelineSourceUsage, (long Seq, Vector3 Position)>> signals = new();

    public static void Publish(Guid sceneId, TimelineSourceUsage usage, AfChannel channel, Vector3 position)
    {
        var perUsage = signals.GetOrAdd((sceneId, channel), _ => new());
        perUsage[usage] = (Interlocked.Increment(ref sequence), position);
    }

    public static bool TryGet(Guid sceneId, TimelineSourceUsage usage, AfChannel channel, out Vector3 position)
    {
        position = default;
        if (!signals.TryGetValue((sceneId, channel), out var perUsage))
            return false;

        // 自分と同じ用途の値を最優先
        if (perUsage.TryGetValue(usage, out var exact))
        {
            position = exact.Position;
            return true;
        }

        // 無ければ同一シーン・同一チャンネルで最後に発信された値へフォールバック
        var found = false;
        long bestSeq = -1;
        foreach (var entry in perUsage.Values)
        {
            if (entry.Seq > bestSeq)
            {
                bestSeq = entry.Seq;
                position = entry.Position;
                found = true;
            }
        }
        return found;
    }
}
