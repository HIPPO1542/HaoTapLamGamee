using UnityEngine;

namespace MaPhap.Player
{
    public static class CharPoseController
    {
        public static PoseFrame Sample(CharPose pose, float seconds)
        {
            var clip = CharacterCatalog.Shared.Clip(pose);
            int index = Mathf.FloorToInt(Mathf.Max(0, seconds) * clip.fps);
            return clip.frames[index % clip.frames.Length];
        }

        internal static PoseFrame Live(PlayerAnimator animator, out CharPose pose)
        {
            int air = animator.Current == PlayerAnim.Air ? animator.AirPoseIndex : 0;
            pose = animator.Current switch
            {
                PlayerAnim.Run => CharPose.WALK,
                PlayerAnim.Air => air < 4 ? CharPose.JUMP : air < 6 ? CharPose.FALL : CharPose.LAND,
                PlayerAnim.Fly => CharPose.FLY,
                PlayerAnim.Hover => CharPose.HOVER,
                PlayerAnim.Rise => CharPose.RISE,
                PlayerAnim.Punch => CharPose.ATTACK,
                PlayerAnim.Kick => CharPose.KICK,
                PlayerAnim.Finisher => CharPose.FINISHER,
                PlayerAnim.Cast => CharPose.CAST,
                PlayerAnim.Hurt => CharPose.HURT,
                _ => CharPose.IDLE
            };
            if (!animator.Acting && animator.Current != PlayerAnim.Air)
                return Sample(pose, animator.PoseTime);

            var frames = CharacterCatalog.Shared.Clip(pose).frames;
            // Keep jump milestones and strike contact synchronized with the original controller.
            int index = animator.Acting ? (int)(animator.ActionProgress * frames.Length)
                : air < 4 ? air : air % 2;
            return frames[Mathf.Min(index, frames.Length - 1)];
        }
    }
}
