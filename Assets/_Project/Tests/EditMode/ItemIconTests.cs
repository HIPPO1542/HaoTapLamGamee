using System.Collections.Generic;
using System.IO;
using MaPhap.Player;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace MaPhap.Tests
{
    public sealed class ItemIconTests
    {
        [Test]
        public void ApprovedCatalogLoadsEverySinglePointSprite()
        {
            var catalog = CharacterCatalog.Shared;
            var rows = JsonUtility.FromJson<ItemList>(Resources.Load<TextAsset>("data/items_full_catalog").text);
            Assert.AreEqual(159, rows.items.Length);
            var paths = new HashSet<string>();
            foreach (var row in rows.items)
            {
                Assert.IsTrue(paths.Add(row.iconPath), row.code);
                var item = catalog.Item(row.id);
                Assert.AreSame(item, catalog.Item(row.code));
                Assert.AreEqual(row.iconPath, item.iconPath);
                var sprite = catalog.Icon(item);
                Assert.IsNotNull(sprite, row.code);
                Assert.AreSame(sprite, catalog.Icon(item));
                Assert.AreSame(Resources.Load<Sprite>(Path.ChangeExtension(row.iconPath, null)), sprite);
                Assert.AreEqual(new Vector2(16,16), sprite.pivot);
                Assert.AreEqual(32f, sprite.pixelsPerUnit);
                Assert.AreEqual(FilterMode.Point, sprite.texture.filterMode);
                Assert.AreEqual(1, sprite.texture.mipmapCount);
                var importer = (TextureImporter)AssetImporter.GetAtPath(AssetDatabase.GetAssetPath(sprite));
                Assert.AreEqual(TextureImporterType.Sprite, importer.textureType);
                Assert.AreEqual(SpriteImportMode.Single, importer.spriteImportMode);
                Assert.IsFalse(importer.mipmapEnabled);
                Assert.AreEqual(TextureImporterCompression.Uncompressed, importer.textureCompression);
            }
        }

        [Test]
        public void ModularItemsRemainAvailableAndMissingArtUsesCallerFallback()
        {
            var catalog = CharacterCatalog.Shared;
            foreach (var sample in JsonUtility.FromJson<ItemList>(Resources.Load<TextAsset>("data/items").text).items)
            {
                Assert.AreEqual(sample.partId, catalog.Item(sample.id).partId);
                Assert.IsNotNull(catalog.Icon(catalog.Item(sample.id)), sample.code);
            }
            var missing = new CharacterItem { iconPath = "assets/icons/absent.png" };
            var fallback = catalog.Icon(catalog.Item("vang"));
            Assert.IsNotNull(fallback);
            Assert.AreSame(fallback, catalog.Icon(missing, fallback));
            Assert.IsNull(catalog.Icon(missing));
            Assert.AreSame(fallback, catalog.Icon(null, fallback));
        }
    }
}
