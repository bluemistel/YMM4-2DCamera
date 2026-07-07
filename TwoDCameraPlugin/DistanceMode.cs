using System.ComponentModel.DataAnnotations;

namespace TwoDCameraPlugin;

/// <summary>カメラとアイテムの距離の計算モード</summary>
public enum DistanceMode
{
    [Display(Name = "平面(奥行きのみ)", Description = "カメラ視線方向の奥行き成分だけで距離を計算する")]
    Planar,

    [Display(Name = "球面(直線距離)", Description = "カメラからアイテムまでの直線距離で計算する")]
    Spherical,
}
