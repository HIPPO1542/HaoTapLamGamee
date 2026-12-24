using MaPhap.Core;
using MaPhap.Elements;
using MaPhap.UI;
using MaPhap.World;
using UnityEditor;
using UnityEngine;

namespace MaPhap.Editor
{
    [InitializeOnLoad]
    public static class AtlasPreview
    {
        private const string Path = "MaPhap/Thử bản đồ từ Thác Bạc đến cuối game";
        static AtlasPreview()
        {
            EditorApplication.playModeStateChanged += state =>
            {
                if (state==PlayModeStateChange.ExitingPlayMode) AtlasStage.Preview=false;
            };
        }

        [MenuItem(Path,true)]
        private static bool CanStart() => Application.isPlaying && Object.FindAnyObjectByType<OriginScreen>();

        [MenuItem(Path)]
        private static void StartPreview()
        {
            var screen=Object.FindAnyObjectByType<OriginScreen>();
            if (!screen) return;
            AtlasStage.Preview=true;
            var profile=new OriginProfile
            {
                Name="Khách", Element=ElementType.Thuy, Step=Lesson.Complete,
                Mq06TurnedIn=true, Map=MapCatalog.Town
            };
            profile.Base.BaseHp=10000000;
            profile.Base.BaseKi=500000;
            screen.StartSession(profile,false);
        }
    }
}
