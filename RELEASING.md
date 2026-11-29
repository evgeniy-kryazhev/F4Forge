# Building and publishing F4Forge

**Build F4Forge** (`.github/workflows/build.yml`) builds the Windows x64 host at `build/dist/F4Forge.dll` and runs the native hosting and managed tests. Use **Actions → Build F4Forge → Run workflow** for a build and test run.

Pushing a new `v*` tag on a commit in `main` runs the same build and tests, then packs `F4Forge.Net` and publishes it directly to nuget.org. The tag must match the SDK package version.

## Configure NuGet once

In GitHub, set the Actions variable `NUGET_USER` to your nuget.org profile name in the `nuget` environment. On nuget.org, configure a Trusted Publishing policy for repository owner `evgeniy-kryazhev`, repository `F4Forge`, workflow file `build.yml`, environment `nuget`, and package ID `F4Forge.Net`. GitHub OIDC supplies the short-lived publishing credential. [NuGet Trusted Publishing](https://learn.microsoft.com/en-us/nuget/nuget-org/trusted-publishing)

## Publish a version

Set `Version` in `sdk/src/F4Forge.Net.csproj` and merge the change to `main`. For example, once version `0.4.2` is on `main`, tag its release commit and push the tag.

```sh
git fetch origin main
git tag v0.4.2 origin/main
git push origin refs/tags/v0.4.2
```
