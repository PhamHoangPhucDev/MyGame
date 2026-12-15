using UnityEngine;

namespace GameplayPrototype
{
    /// <summary>
    /// Device only, first launch of this test build: wipe to a new game.
    /// Test stocks stay on the BUFF button. Editor play is not touched.
    /// </summary>
    static class TestFreshBoot
    {
        const string Flag = WorldCatalog.SavePrefix + "boot.fresh3";
        const int Full = 999;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void Boot()
        {
            if (!Application.isEditor) LockLandscape();
            if (Application.isEditor || PlayerPrefs.GetInt(Flag, 0) == 1) return;
            PlayerPrefs.DeleteAll();
            PlayerPrefs.SetInt(Flag, 1);
            PlayerPrefs.Save();
        }

        public static void Fill()
        {
            PlayerPrefs.SetInt(WorldSave.KeyCoins, 9999);
            foreach (var it in WorldContent.Items)
            {
                if (it.kind == ItemKind.Currency) continue;
                int cap = it.stack > 0 ? it.stack : Full;
                PlayerPrefs.SetInt(WorldSave.KeyItem(it.id), Mathf.Min(Full, cap));
            }
            foreach (var d in HomeDecor.Defs)
                HomeDecor.SetStock(d.id, Full);
            PlayerPrefs.SetInt(WorldSave.KeyItem(Pets.EggId), 99);
            PlayerPrefs.Save();
        }

        static void LockLandscape()
        {
            Screen.autorotateToPortrait = false;
            Screen.autorotateToPortraitUpsideDown = false;
            Screen.autorotateToLandscapeLeft = true;
            Screen.autorotateToLandscapeRight = true;
            Screen.orientation = ScreenOrientation.AutoRotation;
        }
    }
}
