#!/bin/sh
# Runs on the RISC-V machine, started by run.sh: unpacks what the PC built and runs every set. Nothing is compiled.
# Usage: device.sh DIR JOBS
cd "$1" || exit 1
rm -f done
started=$(/bin/date +%s)
tar -xzf programs.tar.gz || exit 1
for m in manifest-*.json; do
  python3 run.py $m result-${m#manifest-} $2
done
echo "ALL DONE in $(( $(/bin/date +%s) - started )) s"
touch done
