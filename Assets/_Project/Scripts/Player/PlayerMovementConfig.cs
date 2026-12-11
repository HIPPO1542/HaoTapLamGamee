using UnityEngine;

namespace MaPhap.Player
{
    /// <summary>Dữ liệu di chuyển của nhân vật, chỉnh trong Inspector (asset trong Data/).</summary>
    [CreateAssetMenu(menuName = "MaPhap/Player Movement Config", fileName = "PlayerMovementConfig")]
    public class PlayerMovementConfig : ScriptableObject
    {
        [SerializeField] private MovementSettings _settings = MovementSettings.Default;

        public MovementSettings Settings => _settings;
    }
}
