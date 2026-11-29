# Publishing F4Forge

The **Publish F4Forge** workflow builds the Windows x64 host and the managed SDK on one runner. After the native hosting and .NET tests pass, it uploads each file directly from that runner.

| Destination | File |
| --- | --- |
| GitHub Release | `F4Forge.dll` |
| NuGet.org | `F4Forge.Net.<version>.nupkg` |
| Nexus Mods | `F4Forge-<version>.zip` containing `F4SE/Plugins/F4Forge.dll` |

## Configure the publishers once

| GitHub settings scope | Actions setting | Value |
| --- | --- | --- |
| `nuget` | Actions variable `NUGET_USER` | nuget.org profile name that owns or can publish `F4Forge.Net` |
| `nuget` | Actions variable `NEXUSMODS_FILE_ID` | File ID from **API Info** for the F4Forge main file on the Fallout 4 mod page |
| Repository | Actions secret `NEXUSMODS_API_KEY` | Nexus Mods API key for an account with upload access to that file |

Create `NEXUSMODS_API_KEY` under **Settings → Secrets and variables → Actions → Repository secrets**. If migrating from an environment secret, remove the same-named entry from the `nuget` environment after saving the repository secret. GitHub gives an environment secret precedence when the names match.

On nuget.org, add a **Trusted Publishing** policy for owner `evgeniy-kryazhev`, repository `F4Forge`, workflow file `publish.yml` and environment `nuget`. Grant publishing access for `F4Forge.Net`. The workflow exchanges its GitHub OIDC token for a short-lived NuGet credential. [NuGet Trusted Publishing](https://learn.microsoft.com/en-us/nuget/nuget-org/trusted-publishing)

For the first Nexus release, create the Fallout 4 mod page and upload the first main file to obtain its File ID. The workflow publishes subsequent versions of that file. [Nexus Mods upload action](https://github.com/Nexus-Mods/upload-action#how-to-find-the-file-id)

## Prepare and publish a version

1. Set the release version in `sdk/src/F4Forge.Net.csproj` and the matching numeric host version in `xmake.lua`.
2. To preview, use **Actions → Publish F4Forge → Run workflow** on the intended ref. This runs the build, tests and packaging with read-only repository access. The temporary files expire with the runner.
3. Push the version change and this workflow to `main`. Create a new tag `v<SDK version>` on the release commit and push that tag to GitHub. For example, after updating both versions to 0.4.1 and merging the changes:

   ```sh
   git fetch origin main
   git tag v0.4.1 origin/main
   git push origin refs/tags/v0.4.1
   ```

The tag push starts the workflow. Before the Windows build, it checks that the tagged commit is reachable from `origin/main`. After testing, it creates the GitHub Release with the DLL, pushes the SDK to NuGet using Trusted Publishing, and uploads the ZIP to the configured Nexus file.

On a retry, the workflow replaces the DLL attachment and skips a package version already published to NuGet. If Nexus reported a timeout during upload, check the file's version history before retrying.
