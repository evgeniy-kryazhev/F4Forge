# Rich Merchants

This F4Forge example tops up 76 persistent merchant containers defined in
`Fallout4.esm` when a new game starts or a save loads successfully. It adds only
the difference between the existing balance and the configured minimum.
Containers already above the minimum are left alone. Normal trading and restocks
continue; the minimum is applied again on the next game or save load.
The example uses F4Forge's native inventory operations and does not call Papyrus.

## Build and install

From the repository root:

```powershell
dotnet build examplers/RichMerchants/RichMerchants.csproj -c Release
```

Copy `examplers/RichMerchants/bin/Release/net10.0/RichMerchants.dll` to
`Data/F4ForgeNet/RichMerchants/` in an installation with a F4Forge build that
includes the native inventory operations. The host
provides `F4Forge.Net.dll`; only the plugin DLL needs to be copied.

In Dear Modding UI, open **RichMerchants/RichMerchants → Settings** and set
**[Merchants] MinimumCaps**. Without the UI, edit the same key in the
`RichMerchants-*.cfg` file generated under `Data/F4ForgeNet/Config/`.
The default is `5000`; use `0` to disable future top-ups. The chosen value takes
effect the next time a game or save is loaded.

The example targets the base game's fixed vendor containers. It does not cover
DLC merchants, mod-added merchants, or settlement vendor containers created
dynamically. Caps already added to a save are not removed when the plugin is disabled.
