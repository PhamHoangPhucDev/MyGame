using UnityEngine;

namespace GameplayPrototype
{
    /// <summary>Using a teleport scroll (Việc 3): opens the travel board in scroll mode, then pays one scroll (VIP: free)
    /// and flies to the village, a map gate, or back to the named last spot. Closing the board costs nothing.
    /// Not in a dungeon, not in the training cave and not while the revive dialog is up.</summary>
    public static class ScrollUse
    {
        public const string Village = "Village", Back = "Back";
        public const string Refused = "KHÔNG DÙNG ĐƯỢC Ở ĐÂY";

        // Where the hero stood when the board opened: becomes the new "last spot" after a flight.
        static bool _hereKnown;
        static string _hereMap;
        static Vector2 _herePos;
        static string _hereName;

        static GameObject Hero() => GameObject.FindGameObjectWithTag("Player");

        static bool Blocked() => DungeonRun.Active || CaveRun.Active || ReviveDialog.IsOpen;

        public static bool TryOpen()
        {
            if (Blocked())
            {
                HudToast.Show(Refused, UiKit.Get(UiKit.ItemIcon(ScrollRules.Id)));
                return false;
            }
            if (!ScrollRules.CanUse()) return false;
            NoteHere();
            TravelDialog.OpenScroll();
            return true;
        }

        static void NoteHere()
        {
            _hereKnown = false;
            var hero = Hero();
            var nav = WorldNavigator.Instance;
            if (hero == null) return;
            Vector2 pos = hero.transform.position;
            if (CampMap.IsOn)
            {
                string id = CampMap.LiveId;
                _hereMap = id;
                _herePos = pos;
                _hereName = ScrollRules.PlaceName(Label(id), pos, CampMap.LivePortal, MapGrounds.For(id));
                _hereKnown = true;
            }
            else if (nav != null && nav.Current == WorldZone.Hub)
            {
                _hereMap = "";
                _herePos = pos;
                _hereName = ScrollRules.PlaceName("", pos, Vector2.zero, null);
                _hereKnown = true;
            }
        }

        static string Label(string id)
        {
            int i = System.Array.FindIndex(TravelDialog.Places, p => p.id == id);
            return i < 0 ? id : TravelDialog.Places[i].label;
        }

        static int PlaceIndex(string id) => System.Array.FindIndex(TravelDialog.Places, p => p.id == id);

        /// <summary>False when the back spot is missing or sits on a map that is locked now.</summary>
        public static bool BackOpen()
        {
            if (!ScrollRules.HasBack) return false;
            string map = ScrollRules.BackMap;
            if (map == "") return true;
            int i = PlaceIndex(map);
            return i >= 0 && !TravelDialog.Locked(i);
        }

        public static bool CanGo(string target)
        {
            if (Blocked() || !ScrollRules.CanUse()) return false;
            if (target == Village) return true;
            if (target == Back) return BackOpen();
            int i = PlaceIndex(target);
            return i >= 0 && !TravelDialog.Locked(i);
        }

        /// <summary>Pays and flies. target: "Village", "Back" or a TravelDialog place id.</summary>
        public static bool Go(string target)
        {
            if (!CanGo(target)) return false;
            string backMap = ScrollRules.BackMap;
            Vector2 backPos = ScrollRules.BackPos;
            if (!ScrollRules.Charge()) return false;
            if (_hereKnown) ScrollRules.SaveBack(_hereMap, _herePos, _hereName);
            _hereKnown = false;
            TravelDialog.Close();
            var nav = WorldNavigator.Instance;
            var hero = Hero();
            if (target == Village || (target == Back && backMap == ""))
            {
                nav.Show(WorldZone.Hub);
                if (target == Village) CampMap.StandBesideNpcMap(hero);
                else Put(hero, backPos);
                return true;
            }
            string id = target == Back ? backMap : target;
            if (!TravelDialog.GoTo(id)) return false;
            if (target == Back) Put(hero, backPos);
            return true;
        }

        static void Put(GameObject hero, Vector2 at)
        {
            if (hero == null) return;
            hero.transform.position = new Vector3(at.x, at.y, hero.transform.position.z);
            var rb = hero.GetComponent<Rigidbody2D>();
            if (rb != null) { rb.position = at; rb.linearVelocity = Vector2.zero; }
        }
    }
}
