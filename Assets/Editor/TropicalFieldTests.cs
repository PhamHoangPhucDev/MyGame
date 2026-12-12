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
            string[] flags = { "explore.secret.trop_t1", "explore.secret.trop_t2", "explore.done.trop_test", "explore.done.trop_empty", "explore.bossgear.trop_test" };
            try
            {
                ClearFlags(flags);
                LedgerRules();
                ClearFlags(flags);
                SecretRevealOnce();
            }
            finally { ClearFlags(flags); }
            return "PASS";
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
