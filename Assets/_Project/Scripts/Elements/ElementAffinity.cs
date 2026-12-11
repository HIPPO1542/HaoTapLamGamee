using UnityEngine;

namespace MaPhap.Elements
{
    /// <summary>Hệ cố định của quái/cọc tập (nhân vật dùng PlayerElement). Không gắn = không có hệ.</summary>
    public class ElementAffinity : MonoBehaviour
    {
        [SerializeField] private ElementType _type = ElementType.Kim;

        public ElementType Type => _type;

        public void Set(ElementType type) => _type = type;

        /// <summary>Hệ của mục tiêu: PlayerElement nếu là nhân vật, ElementAffinity nếu là quái; false nếu không có hệ.</summary>
        public static bool TryGet(Component target, out ElementType type)
        {
            PlayerElement pe = target.GetComponentInParent<PlayerElement>();
            if (pe != null && pe.Current != null) { type = pe.Current.Type; return true; }
            ElementAffinity a = target.GetComponentInParent<ElementAffinity>();
            if (a != null) { type = a.Type; return true; }
            type = default;
            return false;
        }
    }
}