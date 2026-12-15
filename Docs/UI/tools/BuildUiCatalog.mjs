// Writes Assets/Resources/UI/UiStyleCatalog.asset (+ .meta) from the .png.meta GUIDs under Assets/Art/UI/Game01.
// Same result as the Editor menu Game01/Rebuild UI Style Catalog, for when the Editor cannot compile.
// Usage (project root): node Docs/UI/tools/BuildUiCatalog.mjs
import fs from "fs";
import path from "path";

const root = process.cwd();
const art = path.join(root, "Assets", "Art", "UI", "Game01");
const scriptMeta = path.join(root, "Assets", "Scripts", "UI", "UiStyleCatalog.cs.meta");
const fontMeta = path.join(root, "Assets", "Resources", "Fonts", "PressStart2P-Regular.ttf.meta");
const outDir = path.join(root, "Assets", "Resources", "UI");
const guidOf = f => (fs.readFileSync(f, "utf8").match(/^guid: ([0-9a-f]{32})/m) || [])[1];

function walk(d, out) {
  for (const e of fs.readdirSync(d, { withFileTypes: true })) {
    const p = path.join(d, e.name);
    if (e.isDirectory()) walk(p, out);
    else if (p.endsWith(".png.meta")) out.push(p);
  }
  return out;
}
const metas = walk(art, []).sort((a, b) => path.basename(a).localeCompare(path.basename(b)));
const rows = [];
for (const m of metas) {
  const text = fs.readFileSync(m, "utf8");
  if (!/spriteMode: 1/.test(text)) { console.log("skip (not single sprite):", path.basename(m)); continue; }
  rows.push({ name: path.basename(m, ".png.meta"), guid: guidOf(m) });
}
const scriptGuid = guidOf(scriptMeta), fontGuid = guidOf(fontMeta);
if (!scriptGuid || !fontGuid) throw new Error("missing script or font meta");

const yaml = [
  "%YAML 1.1", "%TAG !u! tag:unity3d.com,2011:", "--- !u!114 &11400000", "MonoBehaviour:",
  "  m_ObjectHideFlags: 0", "  m_CorrespondingSourceObject: {fileID: 0}", "  m_PrefabInstance: {fileID: 0}",
  "  m_PrefabAsset: {fileID: 0}", "  m_GameObject: {fileID: 0}", "  m_Enabled: 1", "  m_EditorHideFlags: 0",
  `  m_Script: {fileID: 11500000, guid: ${scriptGuid}, type: 3}`, "  m_Name: UiStyleCatalog",
  "  m_EditorClassIdentifier: ", `  font: {fileID: 12800000, guid: ${fontGuid}, type: 3}`, "  sprites:",
  ...rows.flatMap(r => [`  - name: ${r.name}`, `    sprite: {fileID: 21300000, guid: ${r.guid}, type: 3}`]),
  "",
].join("\n");
fs.mkdirSync(outDir, { recursive: true });
fs.writeFileSync(path.join(outDir, "UiStyleCatalog.asset"), yaml);
const assetMeta = path.join(outDir, "UiStyleCatalog.asset.meta");
if (!fs.existsSync(assetMeta))
  fs.writeFileSync(assetMeta, "fileFormatVersion: 2\nguid: 6b2d1e9a4c7f4e0a9d3b5c8e1f2a7d40\nNativeFormatImporter:\n  externalObjects: {}\n  mainObjectFileID: 11400000\n  userData: \n  assetBundleName: \n  assetBundleVariant: \n");
const folderMeta = outDir + ".meta";
if (!fs.existsSync(folderMeta))
  fs.writeFileSync(folderMeta, "fileFormatVersion: 2\nguid: 2c9f6d1b8e3a4f7c9b0d5e6a1c4f8b23\nfolderAsset: yes\nDefaultImporter:\n  externalObjects: {}\n  userData: \n  assetBundleName: \n  assetBundleVariant: \n");
console.log(`UiStyleCatalog.asset: ${rows.length} sprites, font ${fontGuid}`);
