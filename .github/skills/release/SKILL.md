---
name: release
description: |
  Cut a 10 Trees release: bump the versions of the Oqtane modules that changed,
  create a release branch named after the new release version
  (release/v9.9.9) where every bumped module jumps ahead of the highest version of any module, deploy manually from that branch, then merge it into main
  and tag main v9.9.9. Use when the user says "roll the version", "make a
  release branch", "cut a release", "we deployed", "tag the release", or asks
  what is in the next release.
author: Skiller
version: 1.2.0
date: 2026-12-02
---

# Release

## Problem

Releases are deployed by hand from a branch, and main is protected. Without a
fixed routine, module versions get skipped, branches get ad hoc names, and
nothing on main records what was deployed.

## Context / Trigger Conditions

- PRs have merged into main and the user wants to deploy them.
- The user asks to bump or "roll" module versions.
- The user reports that a manual deploy is done and wants the release closed.

## Solution

The release has two phases with a manual deploy between them. Never start
phase 2 until the user says the deploy is done.

### Phase 1: version bump and release branch

1. **Find the baseline.** The last release is the highest `v*` tag:
   `git tag --list "v*" --sort=-v:refname | head -1`. Fetch first so tags and
   main are current.

2. **Check open PRs into main** before anything else:

   ```bash
   gh pr list --base main --state open --json number,title,author,updatedAt,mergeable,isDraft
   ```

   List each one for the user with its age, whether it conflicts with main,
   and whether it is a draft, then ask which, if any, belong in this release.
   Stop until they answer. A PR they want included must be reviewed and merged
   into main first; the release then starts again from step 1. A PR they leave
   out stays open and is not mentioned again in this release. If there are no
   open PRs, say so and carry on.

3. **Find the modules that changed** since that tag. A module changed when any
   of its files changed: `Client/Modules/<Module>/`,
   `Client/Resources/OpenEug.TenTrees.Module.<Module>/`,
   `Server/wwwroot/Modules/OpenEug.TenTrees.Module.<Module>/`, or its
   server controller, service or repository. A change to a file shared by all
   modules (for example `Shared/`) counts only for the modules that use what
   changed. Also check each changed module's `ModuleInfo.cs`: a feature PR may
   already have bumped it since the tag.

   ```bash
   git diff --stat <last-tag> origin/main -- Client Server Shared
   git log --oneline <last-tag>..origin/main -- Client/Modules/<Module>/ModuleInfo.cs
   ```

4. **Work out the release version.** Every bumped module jumps ahead of the
   highest version of *any* module, and all bumped modules in one release get
   the same version. Start from the highest `Version` across all
   `ModuleInfo.cs` files on main, before any bump:

   ```bash
   grep -ho 'Version = "[0-9.]*"' Client/Modules/*/ModuleInfo.cs \
     | grep -o '[0-9][0-9.]*' | sort -V | tail -1
   ```

   - Any changed module has a new feature or behavior: bump the minor of that
     highest version (`2.11.1` → `2.12.0`).
   - Only fixes or display-only changes: bump the patch (`2.11.1` → `2.11.2`).

   A version a feature PR set on its own module since the last tag does not
   count as the release version; it is replaced by the release version.

5. **Bump each changed module** in `Client/Modules/<Module>/ModuleInfo.cs`:
   - Set `Version` to the release version, even if the module was far behind
     (Village `2.3.0` → `2.12.0`).
   - Append the release version to the end of `ReleaseVersions`, after any
     versions a PR already added. Never remove or reorder existing entries;
     Oqtane runs upgrades by that list.
   - Do not bump modules that did not change.

   The release branch is `release/v<release version>` and the tag will be
   `v<release version>`. Because the release version is always above every
   existing module version, the name is always new.

6. **Create the branch from main**, commit only the `ModuleInfo.cs` changes,
   push it, and open a PR into main. The PR body lists each module, old →
   new version and the PRs it carries, plus any post-deploy steps.

   ```bash
   git switch -c release/v<highest> origin/main
   # edit ModuleInfo.cs files
   dotnet build Client/OpenEug.TenTrees.Client.csproj
   git commit -m "chore: release v<highest>"
   git push -u origin release/v<highest>
   gh pr create --base main --head release/v<highest> --title "Release v<highest>" --body "..."
   ```

7. **Hand over.** Tell the user the branch is ready to deploy from, and list
   any schema changes in `Sql/` since the last tag so they can sync the
   database first. Do not merge the PR yet.

### Phase 2: after the manual deploy

Only when the user confirms the deploy is done:

1. Check the PR is still mergeable and its head is the commit that was
   deployed. If commits were added after the deploy, ask before merging.
2. Merge with a merge commit and **keep the release branch**:

   ```bash
   gh pr merge <pr> --merge --match-head-commit <full-sha>
   ```

   Never pass `--delete-branch`.
3. Tag the merge commit on main with an annotated tag and push it:

   ```bash
   git fetch origin
   git tag -a v<highest> origin/main -m "Release v<highest>"
   git push origin v<highest>
   ```

4. Optionally create a GitHub release from the tag if the user asks
   (`gh release create v<highest> --notes-from-tag` or with the PR body).

## Verification

- `git ls-remote --heads origin release/v<highest>` still lists the branch.
- `git ls-remote --tags origin v<highest>` lists the tag, and
  `git rev-parse v<highest>^{commit}` equals the PR's merge commit.
- The deployed site's module list (Admin → Modules) shows the new versions.

## Example

Grower changed in #196, #200, #201 and #208 (features); Assessment changed in
#196 (display fix). The highest version on main is Assessment 2.11.1. The
release has features, so the release version is 2.12.0: Grower 2.10.0 → 2.12.0
and Assessment 2.11.1 → 2.12.0. The branch is `release/v2.12.0`, and after the
deploy main is tagged `v2.12.0`.

## Notes

- Main is protected: every change reaches main through a PR, including the
  version bump.
- Tags `v2.1.0` and `v2.2.0` predate this skill and are lightweight; new tags
  are annotated.
- The branch name and tag differ (`release/v2.11.2` vs `v2.11.2`), so git refs
  are never ambiguous.
- Do not commit `Server/Data/TenTrees.mdf` or its log file.

## Activation History
- 2026-12-02: Created while cutting the Grower 2.11.0 / Assessment 2.11.2 release.
- 2026-12-02: Bump rule changed: all bumped modules share one release version above the highest version of any module.
- 2026-12-02: Added the open-PR check before cutting a release (stale PRs #163 and #164 went unmentioned in v2.12.0).
