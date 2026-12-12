using System.Collections.Generic;
using UnityEngine;

namespace GameplayPrototype
{
    /// <summary>Frozen Field rules. Run from the Editor with FrozenFieldTests.Run().</summary>
    public static class FrozenFieldTests
    {
        public static string Run()
        {
            TropicalUnchanged();
            FrozenRow();
            LockTextPerRegion();
            FrozenMapPaths();
            ParseFrozen();
            SecretArtResolves();
            StatueDecorExists();
            FrozenBossRow();
            FrozenBossDropsOnce();
            string[] flags = { "explore.secret.frost_t1", "explore.done.frost_test", "title.frost_test" };
            string idolKey = WorldCatalog.SavePrefix + "home.stock.trop_idol";
            string statueKey = WorldCatalog.SavePrefix + "home.stock.frost_statue";
            bool hadStatue = PlayerPrefs.HasKey(statueKey);
            int idol = PlayerPrefs.GetInt(idolKey, 0), statue = PlayerPrefs.GetInt(statueKey, 0);
            try
            {
                ClearFlags(flags);
                CompletionPerRegion();
            }
            finally
            {
                ClearFlags(flags);
                PlayerPrefs.SetInt(idolKey, idol);
                if (hadStatue) PlayerPrefs.SetInt(statueKey, statue); else PlayerPrefs.DeleteKey(statueKey);
                PlayerPrefs.Save();
            }
            string[] boss = { "explore.bossdown.region_tropical", "explore.bossgear.region_tropical" };
            var kept = Keep(boss);
            const string charm = "trop_warden_charm";
            int charms = WorldSave.GetQty(charm);
            try
            {
                ClearFlags(boss);
                FrozenLockedUntilWarden();
                ClearFlags(boss);
                FullBagKillStillOpens();
                ClearFlags(boss);
                LegacyCharmOpens();
            }
            finally
            {
                Put(kept);
                int now = WorldSave.GetQty(charm);
                if (now > charms) WorldSave.RemoveItem(charm, now - charms);
                else if (now < charms) WorldSave.AddItem(charm, charms - now);
            }
            return "PASS";
        }

        static void FrozenLockedUntilWarden()
        {
            Check(WorldFoundation.FindFieldRegion("region_frozen").unlock == WorldFoundation.UnlockVineWarden, "frozen unlock rule");
            Check(!WorldFoundation.FieldUnlocked("region_frozen"), "locked before warden");
            ExploreLedger.MarkBossDown("region_tropical");
            Check(WorldFoundation.FieldUnlocked("region_frozen"), "open after warden");
        }

        static void FullBagKillStillOpens()
        {
            const string charm = "trop_warden_charm";
            if (WorldSave.GetQty(charm) < 1) WorldSave.AddItem(charm, 1);
            var data = new ExploreLayoutData();
            data.boss = new ExploreBossSpec { mob = "Vine Warden", lv = 6, gearId = charm, present = true };
            var root = new GameObject("FrozenTestBoss");
            try
            {
                var region = ExploreRegion.Install("region_tropical", data, root.transform);
                Check(!region.BossDefeated(), "no charm when full");
                Check(ExploreLedger.IsBossDown("region_tropical") && !ExploreLedger.IsBossGearClaimed("region_tropical"), "down but not claimed");
                Check(WorldFoundation.FieldUnlocked("region_frozen"), "full-bag kill opens frozen");
            }
            finally { Object.DestroyImmediate(root); }
        }

        static void LegacyCharmOpens()
        {
            ExploreLedger.TryClaimBossGear("region_tropical");
            Check(ExploreLedger.IsBossDown("region_tropical") && WorldFoundation.FieldUnlocked("region_frozen"), "legacy charm opens");
        }

        static (string key, bool had, int value)[] Keep(string[] ids)
        {
            var list = new (string, bool, int)[ids.Length];
            for (int i = 0; i < ids.Length; i++)
            {
                string k = WorldCatalog.SavePrefix + "flag." + ids[i];
                list[i] = (k, PlayerPrefs.HasKey(k), PlayerPrefs.GetInt(k, 0));
            }
            return list;
        }

        static void Put((string key, bool had, int value)[] kept)
        {
            foreach (var k in kept) { if (k.had) PlayerPrefs.SetInt(k.key, k.value); else PlayerPrefs.DeleteKey(k.key); }
            PlayerPrefs.Save();
        }

        static void TropicalUnchanged()
        {
            var t = ExploreRegions.ForMap("Tropical");
            Check(t.regionId == "region_tropical" && t.decorId == "trop_idol" && t.title == "TROPIC EXPLORER", "tropical row");
            Check(ExploreRegion.MobTint("Tropical", "Satyr Lv.3", false) == new Color(1f, 0.88f, 0.7f, 1f), "tropical tint kept");
            Check(OutdoorMaps.Find("Tropical").regionId == "region_tropical" && OutdoorMaps.Find("Camp").regionId == "", "map regions");
            Check(ExploreRegions.Sprite("region_tropical", "Trees/Bush_Leaf") != null, "tropical secret art");
            Check(ExploreRegions.Sprite("region_tropical", "Cliff/Cave_Mouth") != null, "shared fallback art");
        }

        static void FrozenRow()
        {
            var f = ExploreRegions.ForRegion("region_frozen");
            Check(f.mapId == "Frozen" && f.decorId == "frost_statue" && f.title == "FROST EXPLORER", "frozen row");
            Check(ExploreRegion.MobTint("Frozen", "Satyr Lv.3", false) == new Color(0.80f, 0.90f, 1f, 1f), "frozen tint");
            Check(ExploreRegion.MobTint("Frozen", "Elite Gobrider Lv.6", false) == new Color(0.86f, 0.94f, 1f, 1f), "rider tint");
            Check(ExploreRegion.MobTint("Frozen", "Satyr Lv.3", true) == Color.white, "boss untinted");
            Check(string.IsNullOrEmpty(ExploreRegions.ForMap("Nowhere").regionId), "unknown map");
        }

        static void FrozenMapPaths()
        {
            var d = OutdoorMaps.Find("Frozen");
            Check(d.regionId == "region_frozen" && Resources.Load<TextAsset>(d.layoutRes) != null, "frozen layout loads");
            Check(Resources.Load<TextAsset>(d.manifestRes) != null, "frozen manifest loads");
            Check(WorldFoundation.FindField("zone_field_frozen").layoutMap == "Frozen", "field points at layout");
        }

        static void ParseFrozen()
        {
            var d = ExploreLayout.Parse(Resources.Load<TextAsset>(OutdoorMaps.Find("Frozen").layoutRes).text);
            Check(d.secrets.Count == 10 && d.chests.Count == 10, "10 + 10");
            for (int i = 0; i < 10; i++) Check(d.secrets[i].id.StartsWith("frost_s") && d.chests[i].id.StartsWith("frost_c"), "frost ids");
        }

        static void SecretArtResolves()
        {
            foreach (var rel in new[] { "Trees/Bush_Leaf", "Props/Rock_Cracked", "Props/Rock_Rubble", "Trees/Tree_TealDark_Canopy", "Cliff/Waterfall", "Cliff/Cave_Mouth" })
                Check(ExploreRegions.Sprite("region_frozen", rel) != null, "frozen art " + rel);
        }

        static void StatueDecorExists()
        {
            Check(HomeDecor.IndexOf("frost_statue") >= 0, "statue def");
        }

        static void FrozenBossRow()
        {
            var d = ExploreLayout.Parse(Resources.Load<TextAsset>(OutdoorMaps.Find("Frozen").layoutRes).text);
            Check(d.boss.present && d.boss.gearId == "frost_boss_mail" && d.boss.mob == R2CFrozenBossSetup.Label, "boss in layout");
            var roster = Resources.Load<R2CMonsterRoster>("R2C/R2CMonsterRoster");
            var def = System.Array.Find(roster.monsters, m => m != null && m.label == R2CFrozenBossSetup.Label);
            Check(def != null && def.controller != null && def.bossBar && def.telegraph != null && def.telegraph.Length >= 6 && def.crack != null, "boss roster row");
            Check(System.Array.Exists(roster.monsters, m => m != null && m.label == R2CTropicalBossSetup.Label), "warden row kept");
            Check(Gear.SlotOf("frost_boss_mail") == "armor", "mail slot");
            var g = System.Array.Find(Gear.Equipment, e => e.id == "frost_boss_mail");
            Check(g.def == 12 && g.maxHp == 50, "mail stats");
            Check(WorldContent.StackLimit("frost_boss_mail") == 1, "mail stacks to one");
        }

        static void FrozenBossDropsOnce()
        {
            const string mail = "frost_boss_mail";
            string[] flags = { "explore.bossgear.frost_test", "explore.bossdown.frost_test" };
            int had = WorldSave.GetQty(mail);
            if (had > 0) WorldSave.RemoveItem(mail, had);
            var data = new ExploreLayoutData();
            data.boss = new ExploreBossSpec { mob = R2CFrozenBossSetup.Label, lv = 9, gearId = mail, present = true };
            var root = new GameObject("FrozenBossTest");
            try
            {
                ClearFlags(flags);
                var region = ExploreRegion.Install("frost_test", data, root.transform);
                Check(region.BossDefeated() && WorldSave.GetQty(mail) == 1, "first kill drops mail");
                WorldSave.RemoveItem(mail, 1);
                Check(!region.BossDefeated() && WorldSave.GetQty(mail) == 0, "second kill drops nothing");
            }
            finally
            {
                Object.DestroyImmediate(root);
                ClearFlags(flags);
                int now = WorldSave.GetQty(mail);
                if (now > had) WorldSave.RemoveItem(mail, now - had);
                else if (now < had) WorldSave.AddItem(mail, had - now);
            }
        }

        static void LockTextPerRegion()
        {
            bool en = Loc.Current == Lang.EN;
            string trop = en ? "CLEAR GOBLIN CAMP STAGE 5" : Loc.ViAccents ? "CẦN QUA ẢI 5 GOBLIN CAMP" : Loc.Plain("CẦN QUA ẢI 5 GOBLIN CAMP");
            string frost = en ? "DEFEAT THE VINE WARDEN" : Loc.ViAccents ? "CẦN HẠ THẦN GIỮ RỪNG" : Loc.Plain("CẦN HẠ THẦN GIỮ RỪNG");
            Check(ExploreRegion.LockText("region_tropical") == trop, "tropical lock");
            Check(ExploreRegion.LockText("region_frozen") == frost, "frozen lock");
        }

        static void CompletionPerRegion()
        {
            var one = new List<SecretSpec> { new SecretSpec { id = "frost_t1", kind = SecretKind.Bush } };
            ExploreLedger.MarkFound("frost_t1");
            int idol = HomeDecor.Stock("trop_idol");
            int statue = HomeDecor.Stock("frost_statue");
            Check(ExploreRewards.GrantCompletion("frost_test", one) && !ExploreRewards.GrantCompletion("frost_test", one), "frozen grant once");
            Check(HomeDecor.Stock("trop_idol") == idol, "no jungle idol for frozen");
            Check(HomeDecor.Stock("frost_statue") == statue + 1, "frost statue granted");
            Check(WorldFlags.GetText("title.frost_test") == "FROST EXPLORER", "frozen title");
        }

        static void ClearFlags(string[] ids)
        {
            foreach (var id in ids) PlayerPrefs.DeleteKey(WorldCatalog.SavePrefix + "flag." + id);
            PlayerPrefs.Save();
        }

        static void Check(bool ok, string name)
        {
            if (!ok) throw new System.Exception("FrozenFieldTests " + name);
        }
    }
}
