#!/usr/bin/env bash
# Usage: bump-gitops-tag.sh <app-name> <version>
# Sets applications[name=app].containers[name=app].tag in shared/services-values.yaml of the gitops
# repo and pushes. Runs on the org self-hosted runner: GITOPS_URL comes from the runner env
# (Vault secret/system/github-runner) and git uses the node's read-only SSH key.
set -euo pipefail
export APP_NAME="$1" VERSION="$2"
VALUES=shared/services-values.yaml
export GIT_SSH_COMMAND="ssh -o StrictHostKeyChecking=accept-new -o UserKnownHostsFile=/dev/null"

if [ -z "${GITOPS_URL:-}" ]; then echo "::error::GITOPS_URL missing on runner — set it in Vault secret/system/github-runner"; exit 1; fi
YQ="${RUNNER_TEMP:-/tmp}/yq"
[ -x "$YQ" ] || { curl -fsSL https://github.com/mikefarah/yq/releases/download/v4.44.3/yq_linux_amd64 -o "$YQ" && chmod +x "$YQ"; }

WORK="$(mktemp -d)"
trap 'rm -rf "$WORK"' EXIT
git clone --depth 1 "$GITOPS_URL" "$WORK/gitops"
cd "$WORK/gitops"
# Double-quoted so an all-digit run id stays a string.
"$YQ" -i '(.applications[] | select(.name == strenv(APP_NAME)).containers[] | select(.name == strenv(APP_NAME)).tag) = strenv(VERSION)
     | (.applications[] | select(.name == strenv(APP_NAME)).containers[] | select(.name == strenv(APP_NAME)).tag) style="double"' "$VALUES"
if [ -z "$(git status --porcelain "$VALUES")" ]; then echo "No changes"; exit 0; fi
git config user.name "github-actions[bot]"
git config user.email "github-actions[bot]@users.noreply.github.com"
git commit -am "$APP_NAME: to version $VERSION"
git pull --rebase
git push
