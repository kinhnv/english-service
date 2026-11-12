#!/usr/bin/env bash
# Catches Vogen primary-key Id configured with manual ValueConverter instead of
# .HasVogenConversion() — this bypasses Vogen's paired ValueComparer and crashes
# with Vogen.ValueObjectValidationException at AddAsync time (uninitialized
# struct hashed by EF's identity map before the value generator runs).
set -euo pipefail

CONFIG_DIR="$(cd "$(dirname "${BASH_SOURCE[0]}")/.." && pwd)/src/EnglishService.Infrastructure/Data/Config"
fail=0

for file in "$CONFIG_DIR"/*Configuration.cs; do
  # Extract the "Property(e => e.Id)...;" block and check it doesn't use a manual ValueConverter.
  block=$(awk '/Property\(e => e\.Id\)/{flag=1} flag{print; if (/;/){exit}}' "$file")
  if [[ -n "$block" ]] && echo "$block" | grep -q "new ValueConverter<"; then
    echo "FAIL: $file — primary key Id uses manual ValueConverter instead of .HasVogenConversion()"
    fail=1
  fi
done

if [[ $fail -ne 0 ]]; then
  echo ""
  echo "Fix: register the type in VogenEfCoreConverters.cs with [EfCoreConverter<T>]"
  echo "     then use .HasVogenConversion() on the Id property. "
  exit 1
fi

echo "OK: all primary-key Vogen Id configs use .HasVogenConversion()"
