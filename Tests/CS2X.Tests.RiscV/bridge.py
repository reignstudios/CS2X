#!/usr/bin/env python3
# Runs one command on the RISC-V machine and prints what it prints: bridge.py URL 'command'
# URL is the HTTP bridge of an AgentSSH client that is connected to the machine (run.sh takes it from
# CS2X_RV_BRIDGE). Exit code 0: the command succeeded. 2: it failed there. 3: the bridge did not answer.
import json, sys, urllib.error, urllib.request

url, command = sys.argv[1].rstrip("/"), sys.argv[2]
request = urllib.request.Request(url + "/stream", data=json.dumps({"command": command}).encode(), headers={"Content-Type": "application/json"})
ok = True
try:
    with urllib.request.urlopen(request, timeout=7000) as reply:
        for line in reply:
            line = line.strip()
            if not line:
                continue
            part = json.loads(line)
            sys.stdout.write(part.get("output", ""))
            if "ok" in part:
                ok = part["ok"]
                if not part.get("output", "").endswith("\n"):
                    sys.stdout.write("\n")
except urllib.error.HTTPError as error:
    sys.stdout.write("The bridge answered HTTP %d: %s\n" % (error.code, error.read().decode(errors="replace")))
    sys.exit(3)
except OSError as error:
    sys.stdout.write("The bridge did not answer: %s\n" % error)
    sys.exit(3)
sys.exit(0 if ok else 2)
