using System.Collections.Generic;
using System.Globalization;
using UnityEngine;

namespace GameplayPrototype
{
    /// <summary>One rim on the hero while any pet buff is running. Hidden the frame the last buff ends.</summary>
    public class HeroAura : MonoBehaviour
    {
        struct Cell { public Sprite sprite; }

        static readonly Dictionary<string, Cell> _cells = new Dictionary<string, Cell>();
        static bool _loaded;
        SpriteRenderer _body, _rim;
        Transform _bits;
        float _spawn;
        SpriteRenderer[] _bitSr;
        float[] _bitAge;
        Vector2[] _bitFrom, _bitTo;

        void LateUpdate()
        {
            if (!TryGetComponent<PetBuffs>(out var buffs) || !buffs.Any)
            {
                if (_rim != null) _rim.enabled = false;
                StopBits();
                return;
            }
            if (_body == null) _body = GetComponentInChildren<SpriteRenderer>();
            if (_body == null || _body.sprite == null) return;
            EnsureRim();
            Load();
            if (_cells.TryGetValue(_body.sprite.name, out var cell) && cell.sprite != null)
            {
                _rim.sprite = cell.sprite;
                _rim.flipX = _body.flipX;
                float pulse = Mathf.SmoothStep(0f, 1f, Mathf.PingPong(Time.time / 1.2f * 2f, 1f));
                var c = Pets.TierColor(buffs.Rarity);
                c.a = Mathf.Lerp(0.75f, 1f, pulse);
                _rim.color = c;
                _rim.sortingOrder = _body.sortingOrder - 1;
                _rim.enabled = true;
                _rim.transform.position = _body.transform.position;
            }
            else _rim.enabled = false;
            Motes();
        }

        void EnsureRim()
        {
            if (_rim != null) return;
            var go = new GameObject("HeroAura");
            go.transform.SetParent(transform, false);
            _rim = go.AddComponent<SpriteRenderer>();
        }

        void Load()
        {
            if (_loaded) return;
            _loaded = true;
            string[] classes = { "Aren", "Brom", "Lyra", "Selene", "Vex" };
            for (int i = 0; i < classes.Length; i++)
            {
                var tex = Resources.Load<Texture2D>("World/HeroAura/Hero_" + classes[i] + "_Aura");
                var csv = Resources.Load<TextAsset>("World/HeroAura/Hero_" + classes[i] + "_Aura");
                if (tex == null || csv == null) continue;
                var lines = csv.text.Split('\n');
                for (int L = 0; L < lines.Length; L++)
                {
                    var p = lines[L].Trim().Split(',');
                    if (p.Length < 7 || p[0] == "name") continue;
                    var culture = CultureInfo.InvariantCulture;
                    if (!float.TryParse(p[1], NumberStyles.Float, culture, out float x) || !float.TryParse(p[2], NumberStyles.Float, culture, out float y)) continue;
                    if (!float.TryParse(p[3], NumberStyles.Float, culture, out float w) || !float.TryParse(p[4], NumberStyles.Float, culture, out float h)) continue;
                    if (!float.TryParse(p[5], NumberStyles.Float, culture, out float px) || !float.TryParse(p[6], NumberStyles.Float, culture, out float py)) continue;
                    var sprite = Sprite.Create(tex, new Rect(x, y, w, h), new Vector2(px, py), 16f);
                    sprite.name = p[0];
                    _cells[p[0]] = new Cell { sprite = sprite };
                }
            }
        }

        void Motes()
        {
            if (_bitSr == null)
            {
                _bitSr = new SpriteRenderer[4];
                _bitAge = new float[4];
                _bitFrom = new Vector2[4];
                _bitTo = new Vector2[4];
                _bits = new GameObject("HeroMotes").transform;
            }
            _spawn -= Time.deltaTime;
            int alive = 0;
            for (int i = 0; i < 4; i++) if (_bitSr[i] != null && _bitSr[i].enabled) alive++;
            if (_spawn <= 0f && alive < 4)
            {
                _spawn = 0.4f;
                int slot = -1;
                for (int i = 0; i < 4; i++) if (_bitSr[i] == null || !_bitSr[i].enabled) { slot = i; break; }
                if (slot >= 0)
                {
                    if (_bitSr[slot] == null)
                    {
                        var go = new GameObject("Mote");
                        go.transform.SetParent(_bits, false);
                        _bitSr[slot] = go.AddComponent<SpriteRenderer>();
                    }
                    float px = 1f / 16f;
                    Vector2 at = (Vector2)transform.position + new Vector2(Random.Range(-8f, 8f), Random.Range(0f, 10f)) * px;
                    _bitFrom[slot] = at;
                    _bitTo[slot] = at + new Vector2(0f, 10f * px);
                    _bitAge[slot] = 0f;
                    _bitSr[slot].enabled = true;
                    _bitSr[slot].color = Color.white;
                }
            }
            var sheet = FarmArt.Grid("Pet_Aura_Mote_Sheet", 6, 1, 7, 7, new Vector2(0.5f, 0.5f));
            int order = _body != null ? _body.sortingOrder + 1 : 0;
            for (int i = 0; i < 4; i++)
            {
                if (_bitSr[i] == null || !_bitSr[i].enabled) continue;
                _bitAge[i] += Time.deltaTime;
                if (_bitAge[i] >= 0.6f) { _bitSr[i].enabled = false; continue; }
                _bitSr[i].transform.position = Vector2.Lerp(_bitFrom[i], _bitTo[i], _bitAge[i] / 0.6f);
                _bitSr[i].sprite = FarmArt.Cell(sheet, 0, Mathf.Min(5, (int)(_bitAge[i] / 0.1f)));
                _bitSr[i].sortingOrder = order;
            }
        }

        void StopBits()
        {
            if (_bitSr == null) return;
            for (int i = 0; i < _bitSr.Length; i++)
                if (_bitSr[i] != null) _bitSr[i].enabled = false;
        }
    }
}
