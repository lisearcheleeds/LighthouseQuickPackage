using Lighthouse.Input;
using Lighthouse.Scene;
using Lighthouse.Scene.SceneCamera;
using LighthouseExtends.Addressable;
using LighthouseExtends.Font;
using LighthouseExtends.InputLayer;
using LighthouseExtends.Language;
using LighthouseExtends.ScreenStack;
using LighthouseExtends.TextTable;
using LighthouseExtends.UIComponent.CanvasSceneObject;
using LighthouseExtends.UIComponent.ExclusiveInput;
using LighthouseExtends.UIComponent.InputBlocker;
using UnityEngine;
using VContainer;
using VContainer.Unity;
using YourProduct.Infrastructure;
using YourProduct.Input;

namespace YourProduct.Core
{
    public class ProductLifetimeScope : LifetimeScope
    {
        [SerializeField] ProductLifetimeScopeSettings productLifetimeScopeSettings;
        [SerializeField] LHCanvasSceneObject canvasSceneObjectPrefab;
        [SerializeField] LHInputBlocker inputBlockerPrefab;
        [SerializeField] SupportedLanguageSettings supportedLanguageSettings;
        [SerializeField] LanguageFontSettings languageFontSettings;

        protected override void Configure(IContainerBuilder builder)
        {
            builder.RegisterEntryPoint<ProductEntryPoint>();
            builder.RegisterInstance(productLifetimeScopeSettings);

            // The scene system. All of these are required.
            builder.Register<SceneManager>(Lifetime.Singleton).AsImplementedInterfaces();
            builder.Register<SceneTransitionController>(Lifetime.Singleton).AsImplementedInterfaces();
            builder.Register<DefaultSceneTransitionContextFactory>(Lifetime.Singleton).AsImplementedInterfaces();
            builder.Register<DefaultSceneTransitionSequenceProvider>(Lifetime.Singleton).AsImplementedInterfaces();
            builder.Register<MainSceneManager>(Lifetime.Singleton).AsImplementedInterfaces();
            builder.Register<ModuleSceneManager>(Lifetime.Singleton).AsImplementedInterfaces();
            builder.Register<SceneCameraManager>(Lifetime.Singleton).AsImplementedInterfaces();
            builder.Register<ApplicationLauncher>(Lifetime.Singleton).AsImplementedInterfaces();

            // Required as well. These two classes name the scenes of your product.
            builder.Register<SceneGroupProvider>(Lifetime.Singleton).AsImplementedInterfaces();
            builder.Register<LaunchProcess>(Lifetime.Singleton).AsImplementedInterfaces();

            // Reboots after a transition that has failed.
            builder.Register<YourProductSceneManager>(Lifetime.Singleton).AsImplementedInterfaces();

            // The UI camera (ICanvasSceneObject) and the input blocker (IInputBlocker). The scene system requires both.
            builder.RegisterComponentInNewPrefab(canvasSceneObjectPrefab, Lifetime.Singleton)
                .DontDestroyOnLoad().AsImplementedInterfaces();
            builder.RegisterComponentInNewPrefab(inputBlockerPrefab, Lifetime.Singleton)
                .DontDestroyOnLoad().AsImplementedInterfaces();

            // Makes LHButton ignore a second finger.
            builder.RegisterExclusiveInput();

            // Addressable
            builder.Register<AssetManager>(Lifetime.Singleton).AsImplementedInterfaces();

            // InputLayer
            var inputActions = new InputActions();
            builder.RegisterInstance(inputActions);
            builder.RegisterDisposeCallback(_ => inputActions.Dispose());
            builder.Register<IInputLayerController>(container =>
            {
                // The layers receive no input while it is blocked, for example during a scene transition.
                var inputBlocker = container.Resolve<IInputBlocker>();
                return new InputLayerController(inputActions.asset, () => inputBlocker.IsBlocked);
            }, Lifetime.Singleton);

            // Language
            builder.RegisterInstance(supportedLanguageSettings);
            builder.Register<SupportedLanguageService>(Lifetime.Singleton).AsImplementedInterfaces();
            builder.Register<LanguageService>(Lifetime.Singleton).AsImplementedInterfaces();

            // Font
            builder.RegisterInstance(languageFontSettings);
            builder.Register<FontService>(Lifetime.Singleton).AsImplementedInterfaces();
            builder.RegisterBuildCallback(container => container.Resolve<IFontService>());

            // TextTable
            builder.Register<TextTableLoader>(Lifetime.Singleton).AsImplementedInterfaces();
            builder.Register<TextTableService>(Lifetime.Singleton).AsImplementedInterfaces();
            builder.RegisterBuildCallback(container => container.Resolve<ITextTableService>());

            // ScreenStack
            builder.Register<ScreenStackModuleProxy>(Lifetime.Singleton).AsImplementedInterfaces();
        }
    }
}
