using UnityEngine;

namespace GameplayPrototype
{
    /// <summary>Tropical Field rules. Run from the Editor with TropicalFieldTests.Run().</summary>
    public static class TropicalFieldTests
    {
        public static string Run()
        {
            OutdoorMapPaths();
            ParseExplore();
            BossGearRow();
            BossRosterRow();
            MobTints();
            LockedFieldRefused();
            CliffFence();
            NoLiveMapBounds();
            string[] flags = { "explore.secret.trop_t1", "explore.secret.trop_t2", "explore.done.trop_test", "explore.done.trop_empty", "explore.bossgear.trop_test",
                "title.trop_test", WorldFoundation.FieldChestFlag("trop_tc"), WorldFoundation.FieldChestFlag("trop_tc2") };
            string stockKey = WorldCatalog.SavePrefix + "home.stock.trop_idol";
            int stock = PlayerPrefs.GetInt(stockKey, 0);
            int ruby = WorldSave.GetQty("gem_ruby");
            var banners = new System.Collections.Generic.HashSet<RewardBanner>(Object.FindObjectsByType<RewardBanner>(FindObjectsSortMode.None));
            try
            {
                ClearFlags(flags);
                LedgerRules();
                ClearFlags(flags);
                SecretRevealOnce();
                ClearFlags(flags);
                ChestFullBagNoFlag();
                ClearFlags(flags);
                CompletionGrantsOnce();
                ClearFlags(flags);
                ChestCountsSecret();
                ClearFlags(flags);
                BossDropsCharmOnce();
            }
            finally
            {
                ClearFlags(flags);
                PlayerPrefs.SetInt(stockKey, stock);
                // An opened chest shows a RewardBanner; never leave that canvas in the open scene.
                foreach (var b in Object.FindObjectsByType<RewardBanner>(FindObjectsSortMode.None))
                    if (!banners.Contains(b)) Object.DestroyImmediate(b.gameObject);
                int now = WorldSave.GetQty("gem_ruby");
                if (now > ruby) WorldSave.RemoveItem("gem_ruby", now - ruby);
                else if (now < ruby) WorldSave.AddItem("gem_ruby", ruby - now);
            }
            return "PASS";
        }

        static void ChestFullBagNoFlag()
        {
            var go = new GameObject("trop_tc");
            try
            {
                WorldSave.AddItem("gem_ruby", WorldContent.StackLimit("gem_ruby"));
                var chest = go.AddComponent<FieldChest>();
                chest.Init("trop_tc", "gem_ruby", 1, 0);
                chest.Open();
                Check(chest.Status == "INVENTORY FULL" && WorldFlags.Get(WorldFoundation.FieldChestFlag("trop_tc")) == 0, "full bag keeps chest");
                WorldSave.RemoveItem("gem_ruby", 1);
                chest.Open();
                Check(chest.Status == "OPENED" && WorldFlags.Get(WorldFoundation.FieldChestFlag("trop_tc")) == 1, "room in bag opens chest");
            }
            finally { Object.DestroyImmediate(go); }
        }

        static void BossGearRow()
        {
            Check(Gear.SlotOf("trop_warden_charm") == "accessory", "gear slot");
            var g = System.Array.Find(Gear.Equipment, e => e.id == "trop_warden_charm");
            Check(g.power == 6 && g.maxHp == 30, "gear stats");
            Check(WorldContent.StackLimit("trop_warden_charm") == 1, "charm stacks to one");
        }

        static void BossRosterRow()
        {
            var roster = Resources.Load<R2CMonsterRoster>("R2C/R2CMonsterRoster");
            var def = System.Array.Find(roster.monsters, m => m != null && m.label == R2CTropicalBossSetup.Label);
            Check(def != null && def.controller != null && def.bossBar, "boss row");
            Check(def.telegraph != null && def.telegraph.Length == 6 && def.crack != null && def.slamDamage > 0, "boss slam art");
            var goblin = System.Array.Find(roster.monsters, m => m != null && m.label != null && m.label.StartsWith("Goblin Lv"));
            Check(goblin != null, "goblin row kept");
        }

        static void NoLiveMapBounds()
        {
            Check(!CampMap.IsOn, "no outdoor map in edit mode");
            Check(!CampMap.TryLiveBounds(out _, out _), "no camera bounds without a live map");
        }

        static void CliffFence()
        {
            var foot = new int[40];
            for (int i = 0; i < foot.Length; i++) foot[i] = 80 + i;
            var pts = CampMap.CliffPoints(foot, foot.Length);
            Check(pts.Length >= 2 && pts[0] == new Vector2(0f, -5f), "fence starts at the left cliff foot");
            var last = pts[pts.Length - 1];
            Check(Mathf.Approximately(last.x, 40f / 16f) && Mathf.Approximately(last.y, -119f / 16f), "fence ends at the right edge");
            for (int i = 1; i < pts.Length; i++) Check(pts[i].x > pts[i - 1].x, "fence runs left to right");
        }

        static void LockedFieldRefused()
        {
            int was = DungeonProgress.Cleared(WorldFoundation.GoblinCampDungeon);
            try
            {
                Check(DungeonCatalog.Dungeons[WorldFoundation.GoblinCampDungeon].id == "goblin_camp", "goblin camp index");
                DungeonProgress.SetCleared(WorldFoundation.GoblinCampDungeon, 4);
                Check(!WorldFoundation.FieldUnlocked("region_tropical"), "locked at 4");
                Check(!WorldFoundation.FieldUnlocked("region_nope"), "unknown stays shut");
                DungeonProgress.SetCleared(WorldFoundation.GoblinCampDungeon, 5);
                Check(WorldFoundation.FieldUnlocked("region_tropical"), "open at 5");
                Check(!WorldFoundation.FieldUnlocked("region_nowhere"), "unknown region stays shut");
                Check(ExploreRegion.CounterFor("Tropical").EndsWith("/10") && ExploreRegion.CounterFor("Camp") == "", "map page counter");
            }
            finally { DungeonProgress.SetCleared(WorldFoundation.GoblinCampDungeon, was); }
        }

        static void MobTints()
        {
            Check(ExploreRegion.MobTint("Tropical", "Dryad", false) != Color.white, "tropical dryad tinted");
            Check(ExploreRegion.MobTint("Tropical", "Satyr", false) != Color.white, "tropical satyr tinted");
            Check(ExploreRegion.MobTint("Camp", "Dryad", false) == Color.white, "camp untouched");
            Check(ExploreRegion.MobTint("Tropical", "Vine Warden", true) == Color.white, "boss keeps its art");
        }

        static void BossDropsCharmOnce()
        {
            const string charm = "trop_warden_charm";
            int had = WorldSave.GetQty(charm);
            if (had > 0) WorldSave.RemoveItem(charm, had);
            var data = new ExploreLayoutData();
            data.boss = new ExploreBossSpec { mob = "Vine Warden", lv = 6, gearId = charm, present = true };
            var root = new GameObject("ExploreTest4");
            try
            {
                var region = ExploreRegion.Install("trop_test", data, root.transform);
                Check(region.BossDefeated() && WorldSave.GetQty(charm) == 1, "first kill drops charm");
                WorldSave.RemoveItem(charm, 1);
                Check(!region.BossDefeated() && WorldSave.GetQty(charm) == 0, "second kill drops nothing");
            }
            finally
            {
                Object.DestroyImmediate(root);
                int now = WorldSave.GetQty(charm);
                if (now > had) WorldSave.RemoveItem(charm, now - had);
                else if (now < had) WorldSave.AddItem(charm, had - now);
            }
        }

        static void ChestCountsSecret()
        {
            var data = new ExploreLayoutData();
            data.secrets.AddRange(TwoSecrets());
            var spec = data.secrets[0];
            spec.chestId = "trop_tc2";
            data.secrets[0] = spec;
            data.chests.Add(new ExploreChestSpec { id = "trop_tc2", itemId = "pet_egg_shard", amount = 1, coins = 0 });
            var root = new GameObject("ExploreTest3");
            int shard = WorldSave.GetQty("pet_egg_shard");
            try
            {
                var region = ExploreRegion.Install("trop_test", data, root.transform);
                var chest = root.GetComponentInChildren<ExploreChest>();
                Check(chest != null && !chest.Opened && region.Found == 0, "chest spawned closed");
                chest.Use();
                Check(chest.Opened && region.Found == 1 && ExploreLedger.IsFound("trop_t1"), "chest counts its secret");
                Check(WorldSave.GetQty("pet_egg_shard") == shard + 1, "chest gave its item");
            }
            finally
            {
                Object.DestroyImmediate(root);
                int now = WorldSave.GetQty("pet_egg_shard");
                if (now > shard) WorldSave.RemoveItem("pet_egg_shard", now - shard);
            }
        }

        static void CompletionGrantsOnce()
        {
            var two = TwoSecrets();
            Check(!ExploreRewards.GrantCompletion("trop_test", two), "nothing found, no reward");
            ExploreLedger.MarkFound("trop_t1");
            ExploreLedger.MarkFound("trop_t2");
            int before = HomeDecor.Stock("trop_idol");
            Check(ExploreRewards.GrantCompletion("trop_test", two) && !ExploreRewards.GrantCompletion("trop_test", two), "grant once");
            Check(HomeDecor.Stock("trop_idol") == before + 1, "idol +1");
            Check(WorldFlags.GetText("title.trop_test") == ExploreRewards.Title, "title saved");
            Check(HomeDecor.IndexOf("trop_idol") >= 0, "idol is a home decor piece");
            Check(HomeDistrict.PieceSprite("trop_idol") != null, "idol has art");
        }

        static void SecretRevealOnce()
        {
            Check(OutdoorMaps.Find("Tropical").regionId == "region_tropical" && OutdoorMaps.Find("Camp").regionId == "", "region ids");
            var data = new ExploreLayoutData();
            data.secrets.AddRange(TwoSecrets());
            var root = new GameObject("ExploreTest");
            try
            {
                var region = ExploreRegion.Install("trop_test", data, root.transform);
                Check(ExploreRegion.Live == region && region.Total == 2 && region.Found == 0, "installed");
                int changed = 0;
                region.Changed += () => changed++;
                var secrets = root.GetComponentsInChildren<ExploreSecret>();
                Check(secrets.Length == 2 && !secrets[0].Revealed, "two closed secrets");
                secrets[0].Reveal();
                secrets[0].Reveal();
                Check(secrets[0].Revealed && region.Found == 1 && changed == 1, "reveal counts once");
                var solid = secrets[1].GetComponent<Collider2D>();
                Check(solid != null && solid.enabled, "crack blocks the way");
                secrets[1].Reveal();
                Check(!solid.enabled && region.Found == 2 && changed == 2, "crack opens");
                Object.DestroyImmediate(root);
                root = new GameObject("ExploreTest2");
                var again = ExploreRegion.Install("trop_test", data, root.transform);
                var reopened = root.GetComponentsInChildren<ExploreSecret>();
                Check(again.Found == 2 && reopened[0].Revealed && reopened[1].Revealed, "found secrets start open");
                Check(!reopened[1].GetComponent<Collider2D>().enabled, "opened crack stays open");
            }
            finally { Object.DestroyImmediate(root); }
            Check(ExploreRegion.Live == null, "live cleared on destroy");
            Check(Object.FindObjectsByType<ExploreHud>(FindObjectsSortMode.None).Length == 0, "no HUD in edit mode");
        }

        static void ClearFlags(string[] ids)
        {
            foreach (var id in ids) PlayerPrefs.DeleteKey(WorldCatalog.SavePrefix + "flag." + id);
            PlayerPrefs.Save();
        }

        static System.Collections.Generic.List<SecretSpec> TwoSecrets() => new System.Collections.Generic.List<SecretSpec>
        {
            new SecretSpec { id = "trop_t1", kind = SecretKind.Bush },
            new SecretSpec { id = "trop_t2", kind = SecretKind.Crack }
        };

        static void LedgerRules()
        {
            var two = TwoSecrets();
            // MarkFoundOnce
            Check(ExploreLedger.MarkFound("trop_t1") && !ExploreLedger.MarkFound("trop_t1"), "found once");
            // RevisitKeepsProgress: read back from the saved flag
            Check(ExploreLedger.IsFound("trop_t1") && !ExploreLedger.IsFound("trop_t2"), "revisit keeps");
            Check(PlayerPrefs.GetInt(WorldCatalog.SavePrefix + "flag.explore.secret.trop_t1", 0) == 1, "saved flag");
            // CompletionOnce
            Check(ExploreLedger.FoundCount(two) == 1 && !ExploreLedger.TryClaimCompletion("trop_test", two), "not done yet");
            ExploreLedger.MarkFound("trop_t2");
            Check(ExploreLedger.TryClaimCompletion("trop_test", two) && !ExploreLedger.TryClaimCompletion("trop_test", two), "done once");
            Check(ExploreLedger.CompletionClaimed("trop_test"), "claimed");
            // BossGearOnce
            Check(ExploreLedger.TryClaimBossGear("trop_test") && !ExploreLedger.TryClaimBossGear("trop_test"), "gear once");
            Check(!ExploreLedger.TryClaimCompletion("trop_empty", new System.Collections.Generic.List<SecretSpec>()), "empty list never completes");
        }

        static void ParseExplore()
        {
            const string json = "{\"size\":[1600,1120],"
                + "\"secrets\":["
                + "{\"id\":\"trop_s01\",\"kind\":\"bush\",\"x\":300,\"y\":220,\"w\":48,\"h\":32,\"chest\":\"trop_c01\"},"
                + "{\"id\":\"trop_s02\",\"kind\":\"Crack\",\"x\":500,\"y\":400,\"w\":32,\"h\":32,\"chest\":\"trop_c02\"},"
                + "{\"id\":\"trop_s03\",\"kind\":\"lava\",\"x\":1,\"y\":1,\"w\":1,\"h\":1,\"chest\":\"\"}],"
                + "\"chests\":["
                + "{\"id\":\"trop_c01\",\"item\":\"pet_egg_shard\",\"amount\":2,\"coins\":0,\"x\":330,\"y\":190},"
                + "{\"id\":\"trop_c02\",\"item\":\"gem_ruby\",\"amount\":1,\"coins\":5,\"x\":520,\"y\":380}],"
                + "\"boss\":{\"mob\":\"Warden\",\"x\":1400,\"y\":300,\"lv\":6,\"gear\":\"trop_warden_charm\"}}";
            var d = ExploreLayout.Parse(json);
            Check(d.secrets.Count == 2 && d.secrets[1].kind == SecretKind.Crack, "secrets");
            Check(d.secrets[0].chestId == "trop_c01" && d.secrets[0].px == new Vector2(300, 220) && d.secrets[0].sizePx == new Vector2(48, 32), "secret fields");
            Check(d.chests.Count == 2 && d.chests[0].itemId == "pet_egg_shard" && d.chests[0].amount == 2 && d.chests[1].coins == 5, "chests");
            Check(d.boss.present && d.boss.mob == "Warden" && d.boss.gearId == "trop_warden_charm" && d.boss.lv == 6 && d.boss.px == new Vector2(1400, 300), "boss");
            Check(!ExploreLayout.Parse("{}").boss.present && ExploreLayout.Parse("").secrets.Count == 0 && ExploreLayout.Parse(null).chests.Count == 0, "empty");
        }

        static void OutdoorMapPaths()
        {
            var camp = OutdoorMaps.Find("Camp");
            Check(camp.layoutRes == "World/OutdoorMaps/Camp_Layout", "camp layout path");
            Check(camp.manifestRes == "World/OutdoorMaps/Camp_ArtKit_Manifest", "camp manifest path");
            Check(camp.artRoot == "World/OutdoorMaps/", "camp art root");
            Check(OutdoorMaps.Find("Tropical").layoutRes == "World/OutdoorMaps/Tropical_Layout", "tropical path");
            Check(string.IsNullOrEmpty(OutdoorMaps.Find("Nope").id), "unknown map");
        }

        static void Check(bool ok, string name)
        {
            if (!ok) throw new System.Exception("TropicalFieldTests " + name);
        }
    }
}
