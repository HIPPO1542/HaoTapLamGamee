using System.Linq;
using System.IO;
using UnityEditor;
using MaPhap.Placeholder;
using MaPhap.World;
using NUnit.Framework;
using UnityEngine;

namespace MaPhap.Tests
{
    public class ParallaxAndArtTests
    {
        [Test]
        public void RunKeepsHeadOverBeltAndShoesAboveFloor()
        {
            var tex=new Texture2D(2,2);
            try
            {
                var set=AssetDatabase.LoadAssetAtPath<MaPhap.Player.PlayerAnimationSet>("Assets/_Project/Data/M1Animation.asset");
                var frames=set.Get(MaPhap.Player.PlayerAnim.Run).Frames;
                var pose=set.Get(MaPhap.Player.PlayerAnim.Hover).Frames[0];
                tex.LoadImage(File.ReadAllBytes(AssetDatabase.GetAssetPath(pose)));
                var profile=tex.GetPixels32();
                int profileTop=System.Array.FindLastIndex(profile,p=>p.a>0)/96;
                for(int i=0;i<frames.Length;i++)
                {
                    tex.LoadImage(File.ReadAllBytes(AssetDatabase.GetAssetPath(frames[i])));
                    var pixels=tex.GetPixels32();
                    int top=System.Array.FindLastIndex(pixels,p=>p.a>0)/96;
                    int bottom=System.Array.FindIndex(pixels,p=>p.a>0)/96;
                    Assert.That(top,Is.InRange(53,56),frames[i].name);
                    Assert.GreaterOrEqual(bottom,8,frames[i].name);
                    if(i%8<4) Assert.AreEqual(8,bottom,frames[i].name);
                    // Từ cằm tới cổ áo phải liền nét, không bị tay áo che khi vung tay.
                    for(int x=0;x<=3;x++)
                    for(int y=16;y<=20;y++)
                        Assert.AreEqual(profile[(profileTop-y)*96+48+x],pixels[(top-y)*96+49+x],frames[i].name);
                    var hair=Enumerable.Range(0,96).Where(x=>pixels[(top-5)*96+x].a>0);
                    Assert.That(hair.Average(),Is.InRange(46d,50d),frames[i].name);
                }
            }
            finally { Object.DestroyImmediate(tex); }
        }

        [Test]
        public void MotionKeepsOriginalDurations()
        {
            var set=AssetDatabase.LoadAssetAtPath<MaPhap.Player.PlayerAnimationSet>("Assets/_Project/Data/M1Animation.asset");
            int[] counts={12,16,8,8,10,10,10,10,6,8,6};
            float[] rates={14,28,20,16,52,52,44,32,18,12,20};
            for(int i=0;i<counts.Length;i++)
            {
                var clip=set.Get((MaPhap.Player.PlayerAnim)i);
                Assert.AreEqual(counts[i],clip.Frames.Length);
                Assert.AreEqual(rates[i],clip.Fps);
                Assert.IsTrue(clip.Frames.All(f=>f && f.pixelsPerUnit==32 && f.texture.filterMode==FilterMode.Point));
            }
        }

        [Test]
        public void NpcFramesHaveDistinctPosesAndFixedFeet()
        {
            var book = Resources.Load<NpcPoseBook>("NpcPoses");
            Assert.IsNotNull(book);
            var data = new SerializedObject(book);
            var sheet = (Sprite)data.FindProperty("_sheet").objectReferenceValue;
            int rows = data.FindProperty("_sources").arraySize;
            Assert.AreEqual(14,rows);
            Assert.AreEqual(32,sheet.pixelsPerUnit);
            Assert.AreEqual(FilterMode.Point,sheet.texture.filterMode);
            var pixels = new Texture2D(2,2);
            try
            {
                pixels.LoadImage(File.ReadAllBytes(AssetDatabase.GetAssetPath(sheet)));
                int w = NpcPoseBook.Width, h = NpcPoseBook.Height;
                Assert.AreEqual(w*NpcPoseBook.Poses,pixels.width);
                Assert.AreEqual(h*rows,pixels.height);
                Color32[] all = pixels.GetPixels32();
                for (int row=0;row<rows;row++)
                {
                    int start = row*h*pixels.width;
                    int changed = 0;
                    for (int pose=1;pose<NpcPoseBook.Poses;pose++)
                    {
                        int delta = 0;
                        for (int y=0;y<h;y++)
                        for (int x=0;x<w;x++)
                        {
                            int i = start+y*pixels.width+x;
                            Color32 a = all[i], b = all[i+pose*w];
                            if (a.a==b.a && a.r==b.r && a.g==b.g && a.b==b.b) continue;
                            if (y<9) Assert.Fail($"NPC {rows-row-1} đổi điểm tựa tại khung {pose}");
                            delta++;
                        }
                        if (delta>100) changed++;
                    }
                    Assert.AreEqual(NpcPoseBook.Poses-1,changed,$"NPC {rows-row-1}");
                }
            }
            finally { Object.DestroyImmediate(pixels); }
        }

        [Test]
        public void Parallax_FactorOne_FollowsCamera()
        {
            Vector3 p = ParallaxLayer.ComputePosition(new Vector3(1, 2, 0), Vector3.zero, new Vector3(10, 5, -10), Vector2.one);
            Assert.AreEqual(new Vector3(11, 7, 0), p);
        }

        [Test]
        public void Parallax_FactorZero_StaysInWorld()
        {
            Vector3 p = ParallaxLayer.ComputePosition(new Vector3(1, 2, 0), Vector3.zero, new Vector3(10, 5, -10), Vector2.zero);
            Assert.AreEqual(new Vector3(1, 2, 0), p);
        }

        [Test]
        public void Parallax_HalfFactor_MovesHalf()
        {
            Vector3 p = ParallaxLayer.ComputePosition(Vector3.zero, new Vector3(2, 0, 0), new Vector3(12, 4, 0), new Vector2(0.5f, 0.25f));
            Assert.AreEqual(new Vector3(5, 1, 0), p);
        }

        [Test]
        public void Placeholder_Sizes()
        {
            Assert.AreEqual((32, 48), Size(PlaceholderArt.CharacterM1()));
            Assert.AreEqual((256, 384), Size(PlaceholderArt.Sky()));
            Assert.AreEqual((32, 96), Size(PlaceholderArt.Ground()));
        }

        [Test]
        public void Placeholder_CharacterHasTransparentBackground()
        {
            PixelCanvas c = PlaceholderArt.CharacterM1();
            Assert.AreEqual(0, c.Get(0, 0).a);
            Assert.AreEqual(0, c.Get(31, 47).a);
            Assert.AreEqual(255, c.Get(16, 35).a); // mặt
        }

        [Test]
        public void Placeholder_TilingLayersAreSeamless()
        {
            AssertSeamless(PlaceholderArt.Mountains());
            AssertSeamless(PlaceholderArt.Hills());
        }

        private static (int, int) Size(PixelCanvas c) => (c.Width, c.Height);

        // Cột trái và cột phải khác nhau ít -> lặp ngang không thấy đường nối rõ.
        private static void AssertSeamless(PixelCanvas c)
        {
            int diff = 0;
            for (int y = 0; y < c.Height; y++)
                if ((c.Get(0, y).a > 0) != (c.Get(c.Width - 1, y).a > 0)) diff++;
            Assert.LessOrEqual(diff, 4, "Mép trái/phải lệch quá nhiều");
        }
    }
}
