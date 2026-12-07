using Android.Runtime;
using VpnHood.AppLogic.Api.App;
using VpnHood.AppLogic.Api.WebHost;
using VpnHood.AppLogic.App;
using VpnHood.AppLogic.App.Android.Constants;
using VpnHood.AppHosting.WebView.Android;
using VpnHood.Core.Client.Abstractions;
using VpnHood.Net.Toolkit.Assets;

namespace AppUiSample.Spa.Android;

// An Android head that shows the SPA: the app on the Android device, and the web UI in the system
// WebView, from the published packages alone. What the main repo's heads do with the Avalonia UI
// this does with a page - the same AppOptions, the same web host, another presentation.
[Application(
    Label = AndroidAppConstants.Label,
    Icon = AndroidAppConstants.Icon,
    Banner = AndroidAppConstants.Banner,
    NetworkSecurityConfig = AndroidAppConstants.NetworkSecurityConfig,
    SupportsRtl = AndroidAppConstants.SupportsRtl,
    AllowBackup = AndroidAppConstants.AllowBackup)]
public class App(IntPtr javaReference, JniHandleOwnership transfer)
    : AndroidWebViewApplication(javaReference, transfer)
{
    // The build's, as in the main repo's heads: a debug app asks no token of its local API and keeps
    // its LAN listener open without a pairing, which a release must not.
#if DEBUG
    private const bool IsDebugMode = true;
#else
    private const bool IsDebugMode = false;
#endif

    // Called by the platform only in the app's own process: never in the VPN service's or the tile's.
    protected override AppInitParams CreateInitParams()
    {
        return new AppInitParams {
            AppId = PackageName ?? throw new InvalidOperationException("The application has no package name."),
            AppName = "VpnHood! SPA Sample",
            AppVersion = typeof(App).Assembly.GetName().Version
                         ?? throw new InvalidOperationException("The sample's assembly has no version."),
            StorageFolderName = "VpnHoodSpaSample",
            AppOptionsFactory = CreateAppOptions
        };
    }

    private static AppOptions CreateAppOptions(AppOptionsContext context)
    {
        // The files this build packed into the APK: the IP-location database from its package, the
        // UI's store and the page from the SPA's build (SpaAssets.targets). The app extracts the store
        // once, for its web host, which serves the same entries at /assets/ to the page.
        var assets = context.PackagedAssetProvider;

        return new AppOptions(context, IsDebugMode) {
            // the base of this sample's IDs, the same on every platform
            AppIdBase = "com.vpnhood.sample.spa",
            PackageTitle = "VpnHoodSpaSample",
            CompanyName = "VpnHood",
            UiTheme = "blue",
            // VpnHood's test server, so the sample has a server profile and a location to show; its sessions end after a few minutes
            AccessKeys = [ClientOptions.TestAccessKey],
            IsAddAccessKeySupported = true,
            Links = new AppLinks {
                PrivacyPolicy = new Uri("https://www.vpnhood.com/legal/vpnhood-client/privacy-policy/"),
                TermsOfUse = new Uri("https://www.vpnhood.com/legal/vpnhood-client/terms-of-use/")
            },
            LogoAssetPath = "images/logo-client.png",
            PrivacyConsentAssetName = "privacy-consent-client",
            IpLocationZipAsset = new Asset(assets, "iplocations/IpLocations.zip"),
            UiZipAssets = [new Asset(assets, "assets/ui.zip")],
            WebRootZipAsset = new Asset(assets, "assets/web-root.zip"),
            WebHostFactory = new VpnHoodAppWebHostFactory()
        };
    }
}
