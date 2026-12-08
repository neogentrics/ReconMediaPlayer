#!/usr/bin/env bash
# Can the version in Directory.Build.props be released from here? Only asks; changes nothing.
# Needs GITHUB_REF, GITHUB_REPOSITORY and a gh that is signed in, as the release workflow has.
set -euo pipefail

refuse() { echo "::error::$1"; exit 1; }

version=$(sed -n 's:.*<Version>\(.*\)</Version>.*:\1:p' Directory.Build.props | tr -d '\r')
[ -n "$version" ] || refuse "No <Version> in Directory.Build.props."
tag="v$version"

[ "$GITHUB_REF" = "refs/heads/main" ] || refuse "Releases are made from main only, not $GITHUB_REF."
[ -f "docs/release-notes/$tag.md" ] || refuse "No release notes at docs/release-notes/$tag.md."

# 0: the tag is there. 2: it is not. Anything else: we couldn't ask, so don't carry on.
status=0
git ls-remote --exit-code --tags origin "refs/tags/$tag" > /dev/null || status=$?
case $status in
  0) refuse "The tag $tag already exists. Raise the version first." ;;
  2) ;;
  *) refuse "Couldn't look for the tag $tag." ;;
esac

# The whole list, which for someone who can publish includes drafts.
releases=$(gh api "repos/$GITHUB_REPOSITORY/releases" --paginate --jq '.[].tag_name' | tr -d '\r')
if grep -qxF "$tag" <<< "$releases"; then
  refuse "A release for $tag already exists. Delete it or raise the version first."
fi

echo "$tag can be released."
if [ -n "${GITHUB_OUTPUT:-}" ]; then echo "version=$version" >> "$GITHUB_OUTPUT"; fi
