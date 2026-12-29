#!/bin/bash
# Tests CS2X's C target for Linux on 64-bit RISC-V (--platform linux-standard-6 --arch riscv64). RISC-V programs are
# never built on the RISC-V machine: this PC generates the C and builds it with cross compilers, and the
# RISC-V machine only runs the programs and compares what they print (run.py). It needs Python 3 and
# nothing else: no compiler, no .NET.
#
#   CS2X_RV_BRIDGE=<URL> CS2X_RV_CROSS=<folder> bash Tests/CS2X.Tests.RiscV/run.sh
#
# CS2X_RV_BRIDGE  The URL of the HTTP bridge of an AgentSSH client on this PC that is connected to the RISC-V
#                 machine. No address or port is written in these files: the caller gives it.
# CS2X_RV_CROSS   The folder of the cross compilers: bin/<compiler> for each compiler named in CS2X_RV_SETS,
#                 a GCC or Clang that runs here and builds for Linux on 64-bit RISC-V (with the C library and
#                 headers of the RISC-V machine). CS2X gets it as CS2X_GCC or CS2X_CLANG.
# CS2X_RV_SETS    What is built, as set:compiler. Sets: apps (AppTests, ThreadAppTests with real threads, two
#                 rows of LeastAllocationTests, LinuxStartTests), options (OptionAppTests), simd (SimdTests),
#                 emu (the builds with emulated threads, for linux-embedded-6 on riscv64; not in the default),
#                 libraries (LibraryTests: the hosts in C with their libraries linked in; not in the default).
#                 Default: every set but emu with clang-18 and gcc-13, and simd with gcc-15 as well.
# CS2X_RV_GC      The collectors, default "portable boehm". BoehmGC needs ThirdParty/bdwgc (its fetch script).
# CS2X_RV_JOBS    Builds at a time here, default 8. CS2X_RV_RUNS: programs at a time there, default 8.
# CS2X_RV_REMOTE  The work folder on the RISC-V machine, default /tmp/cs2x-riscv-run. It is made again by every run.
#
# Results: artifacts/riscv-run/results (all.log and one result-*.json for each collector, compiler and set).
set -u
here=$(cd "$(dirname "$0")" && pwd)
repo=$(cd "$here/../.." && pwd)
bridge=${CS2X_RV_BRIDGE:?the URL of the local AgentSSH HTTP bridge to the RISC-V machine}
cross=${CS2X_RV_CROSS:?the folder of the cross compilers (bin/gcc-13, bin/clang-18, ...)}
jobs=${CS2X_RV_JOBS:-8}
runs=${CS2X_RV_RUNS:-8}
collectors=${CS2X_RV_GC:-portable boehm}
sets=${CS2X_RV_SETS:-apps:clang-18 apps:gcc-13 options:clang-18 options:gcc-13 simd:clang-18 simd:gcc-13 simd:gcc-15}
remote=${CS2X_RV_REMOTE:-/tmp/cs2x-riscv-run}
top=$repo/artifacts/riscv-run
device() { python3 "$here/bridge.py" "$bridge" "$1"; }

for item in $sets; do
  [ -x "$cross/bin/${item##*:}" ] || { echo "No cross compiler $cross/bin/${item##*:} (CS2X_RV_CROSS, CS2X_RV_SETS)."; exit 1; }
done
device "uname -m" | grep -q riscv64 || { echo "The bridge (CS2X_RV_BRIDGE) does not lead to a 64-bit RISC-V machine."; exit 1; }

t0=$(date +%s)
echo "== $(date '+%H:%M:%S') CS2X at $(git -C "$repo" log --oneline -1)"
dotnet build "$here" -c Release 2>&1 | grep -E " error |Build succeeded" | sort -u | head -20
generate=$here/bin/Release/net10.0/CS2X.Tests.RiscV
[ -x "$generate" ] || { echo "The generator was not built."; exit 1; }
mkdir -p "$top"
rm -f "$top"/manifest-*.json "$top/programs.tar.gz"
for gc in $collectors; do rm -rf "${top:?}/${gc:?}"; done
for gc in $collectors; do
  for item in $sets; do
    set=${item%%:*}; id=${item##*:}
    case $id in
      gcc-*) CS2X_GCC=$cross/bin/$id CS2X_TEST_GC=$gc "$generate" "$set" "$id" "$jobs" | grep -E "^(BUILT|BUILD FAILED)|Exception" ;;
      clang-*) CS2X_CLANG=$cross/bin/$id CS2X_TEST_GC=$gc "$generate" "$set" "$id" "$jobs" | grep -E "^(BUILT|BUILD FAILED)|Exception" ;;
      *) echo "Compiler '$id' is neither gcc-<version> nor clang-<version>."; exit 1 ;;
    esac
  done
done
t1=$(date +%s)
ls "$top"/manifest-*.json > /dev/null 2>&1 || { echo "Nothing was built."; exit 1; }
cp "$here/run.py" "$here/device.sh" "$top/"
(cd "$top" && tar -czf programs.tar.gz manifest-*.json $collectors) || exit 1
echo "== $(date '+%H:%M:%S') built here in $((t1 - t0)) s; $(du -h "$top/programs.tar.gz" | cut -f1) go to the RISC-V machine"
device "rm -rf $remote && mkdir -p $remote" > /dev/null || { echo "The work folder $remote could not be made on the RISC-V machine."; exit 1; }
for f in programs.tar.gz run.py device.sh; do device "push -f $top/$f $remote/$f" > /dev/null || { echo "Sending $f failed."; exit 1; }; done
t2=$(date +%s)
device "(nohup setsid sh $remote/device.sh $remote $runs > $remote/all.log 2>&1 < /dev/null &)" > /dev/null || exit 1
silent=0
while :; do
  sleep 10
  if state=$(device "if test -f $remote/done; then echo finished; else echo running; fi"); then
    silent=0
    [ "$state" = finished ] && break
  else
    # The programs run on without this PC. A bridge that stays silent for a minute ends the wait.
    silent=$((silent + 1))
    [ $silent -ge 6 ] && { echo "The run on the RISC-V machine was started, and the bridge no longer answers: $state"; exit 1; }
  fi
done
t3=$(date +%s)
rm -rf "$top/results" && mkdir -p "$top/results"
device "cd $remote && tar -czf results.tar.gz all.log result-*.json" > /dev/null || exit 1
device "pull -f $remote/results.tar.gz $top/results/results.tar.gz" > /dev/null || exit 1
tar -C "$top/results" -xzf "$top/results/results.tar.gz"
t4=$(date +%s)
grep -E "^(FAIL|SUMMARY|ALL DONE)" "$top/results/all.log"
echo "== $(date '+%H:%M:%S') built here $((t1 - t0)) s, sent $((t2 - t1)) s, run on the RISC-V machine $((t3 - t2)) s, results back $((t4 - t3)) s, whole run $((t4 - t0)) s"
grep -q "^ALL DONE" "$top/results/all.log" && ! grep -q "^FAIL" "$top/results/all.log"
