// Static C# compile of Assets/Scripts (Assembly-CSharp) with the .NET SDK's Roslyn csc,
// using the reference list Unity wrote into Assembly-CSharp.csproj. No Unity build tools run.
// Usage: node Docs/UI/tools/StaticCompile.mjs [editor|player]
// "player" drops UNITY_EDITOR defines and every UnityEditor reference, so editor-only API use fails.
import fs from "fs";
import path from "path";
import { execFileSync } from "child_process";

const root = process.cwd();
const mode = process.argv[2] || "editor";
const csproj = fs.readFileSync(path.join(root, "Assembly-CSharp.csproj"), "utf8");
let defines = (csproj.match(/<DefineConstants>([^<]*)/) || [, ""])[1].split(";").filter(Boolean);
let refs = [...csproj.matchAll(/<HintPath>([^<]*)/g)].map(m => m[1]);
refs = [...new Set(refs)].filter(r => !/Assembly-CSharp\.dll$/i.test(r));
if (mode === "player") {
  defines = defines.filter(d => !d.startsWith("UNITY_EDITOR") && d !== "DEBUG" && d !== "TRACE");
  refs = refs.filter(r => !/(\\|\/)UnityEditor[^\\\/]*\.dll$/i.test(r) && !/\.Editor\.dll$/i.test(r) && !/(\\|\/)Editor(\\|\/)[^\\\/]*Editor[^\\\/]*\.dll$/i.test(r) && !/nunit/i.test(r));
}
refs = refs.map(r => path.isAbsolute(r) ? r : path.join(root, r)).filter(r => fs.existsSync(r));

function walk(d, out) {
  for (const e of fs.readdirSync(d, { withFileTypes: true })) {
    const p = path.join(d, e.name);
    if (e.isDirectory()) { if (e.name !== "Editor") walk(p, out); }
    else if (p.endsWith(".cs")) out.push(p);
  }
  return out;
}
// Extra files (e.g. one Editor tool) can be checked on top: node StaticCompile.mjs editor Assets/Editor/X.cs
const sources = walk(path.join(root, "Assets", "Scripts"), []).concat(process.argv.slice(3).map(p => path.resolve(root, p)));

const tmp = process.env.TEMP || "/tmp";
const outDll = path.join(tmp, "Game01_StaticCheck_" + mode + ".dll");
const rsp = [
  "/noconfig", "/nostdlib+", "/target:library", "/langversion:9.0", "/nologo", "/unsafe-",
  "/nowarn:0169,0414,0649,0618,0067,0219,0168,CS8632",
  "/out:" + JSON.stringify(outDll),
  "/define:" + defines.join(";"),
  ...refs.map(r => "/reference:" + JSON.stringify(r)),
  ...sources.map(s => JSON.stringify(s)),
].join("\n");
const rspPath = path.join(tmp, "Game01_StaticCheck_" + mode + ".rsp");
fs.writeFileSync(rspPath, rsp);

const sdk = execFileSync("dotnet", ["--list-sdks"]).toString().trim().split(/\r?\n/).pop().match(/^(\S+) \[(.*)\]/);
const csc = path.join(sdk[2], sdk[1], "Roslyn", "bincore", "csc.dll");
try {
  const out = execFileSync("dotnet", [csc, "@" + rspPath], { encoding: "utf8", maxBuffer: 64 << 20 });
  const warn = (out.match(/warning CS/g) || []).length;
  console.log(`STATIC_CHECK ${mode}: PASS  files=${sources.length} refs=${refs.length} warnings=${warn}`);
} catch (e) {
  const text = (e.stdout || "") + (e.stderr || "");
  const errs = text.split(/\r?\n/).filter(l => / error /.test(l));
  console.log(`STATIC_CHECK ${mode}: FAIL  errors=${errs.length}`);
  console.log(errs.slice(0, 40).map(l => l.replace(root, "")).join("\n"));
  process.exitCode = 1;
}
