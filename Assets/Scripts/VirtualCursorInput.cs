using UnityEngine;
using UnityEngine.EventSystems;

namespace OnlyPuzzle
{
    /// <summary>
    /// UI(EventSystem)에게 "마우스는 지금 여기 있다"고 알려주는 입력.
    /// 진짜 마우스 위치 대신 VirtualCursor가 계산한 가짜 커서 위치를 돌려준다.
    /// </summary>
    public class VirtualCursorInput : BaseInput
    {
        public Vector2 Position;

        public override Vector2 mousePosition => Position;
    }
}
