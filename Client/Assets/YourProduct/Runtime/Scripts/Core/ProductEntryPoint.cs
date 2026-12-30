using System.Linq;
using System.Threading;
using Cysharp.Threading.Tasks;
using Lighthouse.Scene;
using LighthouseExtends.Language;
using UnityEngine;
using VContainer;
using VContainer.Unity;

namespace YourProduct.Core
{
    public class ProductEntryPoint : IAsyncStartable
    {
        readonly ProductLifetimeScope productLifetimeScope;
        readonly IMainSceneManager mainSceneManager;
        readonly IModuleSceneManager moduleSceneManager;
        readonly IApplicationLauncher applicationLauncher;
        readonly ILanguageService languageService;
        readonly ISupportedLanguageService supportedLanguageService;

        [Inject]
        public ProductEntryPoint(
            ProductLifetimeScope productLifetimeScope,
            IMainSceneManager mainSceneManager,
            IModuleSceneManager moduleSceneManager,
            ILanguageService languageService,
            ISupportedLanguageService supportedLanguageService,
            IApplicationLauncher applicationLauncher)
        {
            this.productLifetimeScope = productLifetimeScope;
            this.mainSceneManager = mainSceneManager;
            this.moduleSceneManager = moduleSceneManager;
            this.applicationLauncher = applicationLauncher;
            this.languageService = languageService;
            this.supportedLanguageService = supportedLanguageService;
        }

        // Language: the language of the device, or the default when it is not supported.
        string GetFirstLanguage()
        {
            var language = Application.systemLanguage switch
            {
                SystemLanguage.Japanese => "ja",
                SystemLanguage.ChineseSimplified => "zh",
                SystemLanguage.ChineseTraditional => "zh",
                SystemLanguage.Korean => "ko",
                _ => "en",
            };
            return supportedLanguageService.SupportedLanguages.Contains(language) ? language : supportedLanguageService.DefaultLanguage;
        }

        public async UniTask StartAsync(CancellationToken cancellation)
        {
            // The LifetimeScope of every scene becomes a child of this scope.
            mainSceneManager.SetEnqueueParentLifetimeScope(() => LifetimeScope.EnqueueParent(productLifetimeScope));
            moduleSceneManager.SetEnqueueParentLifetimeScope(() => LifetimeScope.EnqueueParent(productLifetimeScope));

            await languageService.SetLanguage(GetFirstLanguage(), cancellation);

            await applicationLauncher.Launch(cancellation);
        }
    }
}
