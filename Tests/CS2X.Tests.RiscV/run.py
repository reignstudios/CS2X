#!/usr/bin/env python3
# Runs on the RISC-V machine: runs the programs that a PC built with a cross compiler (Program.cs) and
# compares what they print with the expected files of the tests. Nothing is compiled here. run.sh starts it.
# Usage: run.py MANIFEST.json RESULTS.json [JOBS]      The programs are beside the manifest.
import json, os, subprocess, sys, time
from concurrent.futures import ThreadPoolExecutor

manifest = json.load(open(sys.argv[1]))
ROOT = os.path.dirname(os.path.abspath(sys.argv[1]))
results_file = sys.argv[2]
jobs = int(sys.argv[3]) if len(sys.argv) > 3 else 8
told = os.path.join(ROOT, manifest["told"]) if manifest.get("told") else None


def run(command, timeout=120, env=None):
    started = time.time()
    try:
        done = subprocess.run(command, env=env, stdin=subprocess.DEVNULL, stdout=subprocess.PIPE, stderr=subprocess.PIPE, timeout=timeout)
        return done.returncode, done.stdout.decode("utf-8", "replace"), done.stderr.decode("utf-8", "replace"), time.time() - started, False
    except subprocess.TimeoutExpired as expired:
        return -1, (expired.stdout or b"").decode("utf-8", "replace"), (expired.stderr or b"").decode("utf-8", "replace"), time.time() - started, True


def normal(text):
    return text.replace("\r\n", "\n").replace("\r", "\n")


def first_difference(expected, actual):
    a, b = expected.split("\n"), actual.split("\n")
    found = []
    for i in range(max(len(a), len(b))):
        x = a[i] if i < len(a) else "<nothing>"
        y = b[i] if i < len(b) else "<nothing>"
        if x != y:
            found.append("line %d: expected %r, got %r" % (i + 1, x[:200], y[:200]))
    return "same" if not found else "%d lines: " % len(found) + "\n  ".join(found[:12])


def unfused(case, out, result):
    """The lines a compiler that fuses a multiply and an add prints with other digits, as C# prints them (SimdTests.Printed)."""
    rules = case.get("fused") or []
    if not rules:
        return out
    lines = out.split("\n")
    count = 0
    for i, line in enumerate(lines):
        for rule in rules:
            if line.startswith(rule["line"]) and rule["fused"] in line:
                lines[i] = line.replace(rule["fused"], rule["exact"])
                count += 1
    result["fused_lines"] = count
    return "\n".join(lines)


def start_check(case, exe, result):
    """LinuxStartTests: the program is told what uname says by a library loaded before the C library."""
    checks = []
    built = "64-bit RISC-V"
    wrong = lambda has: ("CS2X: this program was built for %s processors and this machine has %s processor. A CS2X program runs only on the kind of processor it was built for. "
                         "Build it for this machine (cs2x --arch), or run it on a machine with %s processors.\n" % (built, has, built))
    rows = [
        ("Linux", "riscv64", None),
        ("Linux", "riscv", None),
        ("Linux", "x86_64", wrong("an x64")),
        ("Linux", "aarch64", wrong("an ARM64")),
        ("Linux", "i686", wrong("an x86")),
        ("Linux", "ppc64le", wrong("another kind of")),
        ("Linux", "armv8l", wrong("another kind of")),
        ("Linux", "riscv32", wrong("another kind of")),
        ("FreeBSD", "riscv64", "CS2X: this program was built for Linux and this system is FreeBSD. A CS2X program runs only on the system it was built for. "
                               "Build it for this system (cs2x --platform), or run it on Linux.\n"),
    ]
    for system, machine, said in rows:
        env = dict(os.environ, LD_PRELOAD=told, CS2X_TEST_UNAME_SYSTEM=system, CS2X_TEST_UNAME_MACHINE=machine)
        code, out, err, _, timed_out = run([exe], env=env)
        if said is None:
            ok = not timed_out and code == 0 and err == "" and normal(out) == case["expected"]
        else:
            ok = not timed_out and code == 70 and out == "" and normal(err) == said
        checks.append({"what": "%s %s" % (system, machine), "ok": ok, "detail": "" if ok else "exit %d, stdout %r, stderr %r" % (code, out[:200], err[:300])})
    # The kernel itself, asked for the 32-bit name of its processor.
    code, out, err, _, timed_out = run(["setarch", "linux32", exe])
    ok = not timed_out and code == 0 and normal(out) == case["expected"]
    checks.append({"what": "setarch linux32 (the kernel says riscv)", "ok": ok, "detail": "" if ok else "exit %d, stderr %r" % (code, err[:300])})
    result["start"] = checks
    return all(check["ok"] for check in checks)


def one(case):
    result = {"kind": case["kind"], "name": case["name"], "gc": case["gc"], "compiler": case["compiler"], "ok": False, "stage": "build",
              "detail": case["buildDetail"], "build_seconds": case["buildSeconds"], "warnings": case["warnings"]}
    if not case["built"]:
        return result
    if case.get("onlyBuilt"):
        # A build that shows the compiler and the linker take it (a dynamic library): nothing of it runs here.
        result["ok"] = True
        result["stage"] = "done"
        return result
    exe = os.path.join(ROOT, case["exe"])
    result["stage"] = "run"
    if not os.path.exists(exe):
        result["detail"] = "the program is not here"
        return result
    started = time.time()
    for i in range(case["runs"]):
        code, out, err, seconds, timed_out = run([exe])
        out = normal(out)
        if timed_out:
            result["detail"] = "run %d: did not finish in 120 s\n%s" % (i + 1, (out + err)[-1500:])
            return result
        if case["kind"] == "collections":
            lines = [line for line in out.split("\n") if line]
            least, most = case["extra"]["least"], case["extra"]["most"]
            fine = code == 0 and len(lines) == 2 and lines[0] == "131072" and lines[1].isdigit() and least <= int(lines[1]) <= most
            result["collections"] = lines[1] if len(lines) == 2 else None
            if not fine:
                result["detail"] = "exit %d, printed %r, expected 131072 and %d to %d collections" % (code, lines[:3], least, most)
                return result
            continue
        out = unfused(case, out, result)
        if out != case["expected"]:
            result["detail"] = "run %d: output differs: %s\nexit %d\nstderr: %s" % (i + 1, first_difference(case["expected"], out), code, err[-1200:])
            return result
        if code != case["exitCode"]:
            result["detail"] = "run %d: exit code %d, expected %d\nstderr: %s" % (i + 1, code, case["exitCode"], err[-1200:])
            return result
        if case.get("stderr") is not None and normal(err) != case["stderr"]:
            result["detail"] = "run %d: standard error differs: %s" % (i + 1, first_difference(case["stderr"], normal(err)))
            return result
    result["run_seconds"] = round(time.time() - started, 1)

    if case["kind"] == "app" and case["name"] == "HelloWorld":
        result["stage"] = "start check"
        if not case.get("checksAtStart"):
            result["detail"] = "the program was generated without the check"
            return result
        if not start_check(case, exe, result):
            result["detail"] = "; ".join("%s: %s" % (check["what"], check["detail"]) for check in result["start"] if not check["ok"])
            return result
    result["ok"] = True
    result["stage"] = "done"
    return result


started = time.time()
label = "%s %s %s" % (manifest["gc"], manifest["set"], manifest["compiler"])
print("%s (%s): %d programs, %d at a time" % (label, manifest["version"], len(manifest["cases"]), jobs), flush=True)
results = []
with ThreadPoolExecutor(max_workers=jobs) as pool:
    for result in pool.map(one, manifest["cases"]):
        results.append(result)
        if not result["ok"]:
            print("FAIL %s %s %s %s at %s: %s" % (result["kind"], result["name"], result["compiler"], result["gc"], result["stage"], result["detail"][:1500]), flush=True)
seconds = time.time() - started
json.dump({"gc": manifest["gc"], "set": manifest["set"], "compiler": manifest["compiler"], "version": manifest["version"], "platform": manifest["platform"],
           "build_seconds": manifest["buildSeconds"], "run_seconds": round(seconds, 1), "results": results}, open(results_file, "w"), indent=1)
failed = [r for r in results if not r["ok"]]
print("SUMMARY %s: %d programs, %d passed, %d failed, %.0f s" % (label, len(results), len(results) - len(failed), len(failed), seconds), flush=True)
for kind in sorted(set(r["kind"] for r in results)):
    rows = [r for r in results if r["kind"] == kind]
    print("  %-14s passed %3d of %3d" % (kind, sum(1 for r in rows if r["ok"]), len(rows)), flush=True)
print("DONE", flush=True)
