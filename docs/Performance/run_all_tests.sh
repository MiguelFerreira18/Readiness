#!/usr/bin/env bash
# Runs every JMeter test found in <Category>/TestSpecification/*.jmx
# For each test, creates <Category>/<TEST_NAME>/ with results.jtl, jmeter.log and report/
#
# Usage (from the folder that contains Books/ and Reviews/):
#   ./run_all_tests.sh              run everything
#   ./run_all_tests.sh LOAD         run only tests whose name contains "LOAD"
#   ./run_all_tests.sh REVIEWS      run only the Reviews tests
#   REST_SECONDS=30 ./run_all_tests.sh
#
# Optional: TEST_EMAIL / TEST_PASSWORD env vars are passed through to JMeter automatically.
# INFO: THIS WAS COMPLETELY VIBE CODED.
set -u

ROOT="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"
FILTER="${1:-}"

# Rest time between tests, capped at 60 seconds
REST_SECONDS="${REST_SECONDS:-45}"
if [ "$REST_SECONDS" -gt 60 ]; then REST_SECONDS=60; fi

# Heap: normal tests vs soak tests (soak runs for hours)
HEAP_DEFAULT="-Xms1g -Xmx2g"
HEAP_SOAK="-Xms2g -Xmx4g"

if ! command -v jmeter >/dev/null 2>&1; then
  echo "ERROR: 'jmeter' not found in PATH. Add JMETER_HOME/bin to your PATH." >&2
  exit 1
fi

# Warn if the API does not answer (any HTTP code counts as "up")
if ! curl -s -o /dev/null --max-time 5 http://127.0.0.1:5000/; then
  echo "WARNING: nothing is answering on http://127.0.0.1:5000. Is the API running?"
  read -r -p "Continue anyway? [y/N] " ans
  [[ "$ans" =~ ^[Yy]$ ]] || exit 1
fi

# Collect tests. Order within each category: LOAD, SPIKE, STRESS, SOAK (soak last, it is the longest)
mapfile -t ALL < <(find "$ROOT" -type f -path "*/TestSpecification/*.jmx" | sort)

ordered=()
for kind in LOAD SPIKE STRESS SOAK; do
  for f in "${ALL[@]}"; do
    [[ "$(basename "$f")" == *"_${kind}.jmx" ]] && ordered+=("$f")
  done
done
# Anything that doesn't match the four names still runs, at the end
for f in "${ALL[@]}"; do
  found=0
  for o in "${ordered[@]}"; do [ "$o" = "$f" ] && found=1 && break; done
  [ $found -eq 0 ] && ordered+=("$f")
done

# Apply filter
tests=()
for f in "${ordered[@]}"; do
  if [ -z "$FILTER" ] || [[ "$f" == *"$FILTER"* ]]; then tests+=("$f"); fi
done

if [ ${#tests[@]} -eq 0 ]; then
  echo "No .jmx files found (filter: '${FILTER}')."
  exit 1
fi

echo "Tests to run (${#tests[@]}):"
for f in "${tests[@]}"; do echo "  - ${f#$ROOT/}"; done
echo

SUMMARY=()
total=${#tests[@]}
i=0

for jmx in "${tests[@]}"; do
  i=$((i + 1))
  name="$(basename "$jmx" .jmx)"                  # e.g. GET_BOOKS_LOAD
  category_dir="$(dirname "$(dirname "$jmx")")"   # e.g. .../Books
  out="$category_dir/$name"                       # e.g. .../Books/GET_BOOKS_LOAD

  # Clean previous run so JMeter doesn't append to the .jtl or refuse the report folder
  rm -rf "$out/report" "$out/results.jtl" "$out/jmeter.log"
  mkdir -p "$out"

  heap="$HEAP_DEFAULT"
  [[ "$name" == *SOAK* ]] && heap="$HEAP_SOAK"

  echo "=============================================================="
  echo "[$i/$total] $name   ($(date '+%H:%M:%S'))"
  echo "Output: ${out#$ROOT/}"
  echo "=============================================================="

  start=$(date +%s)

  # Run the test. Report is generated afterwards from the .jtl (safer for long runs).
  JVM_ARGS="$heap" jmeter -n -t "$jmx" -l "$out/results.jtl" -j "$out/jmeter.log" \
    -Jsummariser.interval=30
  jm_status=$?

  if [ -s "$out/results.jtl" ]; then
    jmeter -g "$out/results.jtl" -o "$out/report" -j "$out/jmeter-report.log"
    rp_status=$?
  else
    echo "No results file produced, skipping report."
    rp_status=1
  fi

  elapsed=$(( $(date +%s) - start ))
  if [ $jm_status -eq 0 ] && [ $rp_status -eq 0 ]; then
    SUMMARY+=("OK      $name  (${elapsed}s)")
  else
    SUMMARY+=("FAILED  $name  (jmeter=$jm_status, report=$rp_status)")
  fi

  # Rest between tests (not after the last one)
  if [ $i -lt $total ]; then
    echo
    echo "Resting ${REST_SECONDS}s before the next test..."
    sleep "$REST_SECONDS"
  fi
done

echo
echo "================== SUMMARY =================="
for line in "${SUMMARY[@]}"; do echo "$line"; done
echo "============================================="
