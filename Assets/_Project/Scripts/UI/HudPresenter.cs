using MaPhap.Core;
using UnityEngine;

namespace MaPhap.UI
{
    // Projection only. No writes to saves, skills, inventory or combat state.
    public static class HudPresenter
    {
        private static string Span(Color32 c,string text) =>
            $"<color=#{ColorUtility.ToHtmlStringRGB(c)}>{text}</color>";

        public static string Progress(long tl,long tn) =>
            Span(GameUiTheme.Power,"TL  "+NumberFormat.Short(tl))+"      "+
            Span(GameUiTheme.Potential,"TN  "+NumberFormat.Short(tn));

        public static float ChapterProgress(Lesson lesson, Chapter chapter) =>
            Mathf.Clamp01(((int)lesson + (lesson == Lesson.Complete ? (int)chapter : 0)) /
                (float)((int)Lesson.Complete + (int)Chapter.Finished));

        public static Vector2 DamageOffset(int index)
        {
            int lane = (index%12)*5%12;
            return new Vector2((lane%3-1)*1.65f, .35f + lane/3*.55f + lane%3*.08f);
        }
    }
}
