using LighthouseExtends.ScreenStack;
using UnityEngine;
using VContainer;
using VContainer.Unity;
using YourProduct.LighthouseGenerated;

namespace YourProduct.View.Scene.ModuleScene.ScreenStack
{
    public sealed class ScreenStackLifetimeScope : ScreenStackLifetimeScopeBase
    {
        [SerializeField] ScreenStackBackgroundInputBlocker backgroundInputBlockerPrefab;

        protected override void Configure(IContainerBuilder builder)
        {
            // Registers the scene, the Canvas controller and the services of ScreenStack.
            base.Configure(builder);

            builder.Register<ScreenStackInstanceFactory>(Lifetime.Singleton).AsImplementedInterfaces();
            builder.Register<ScreenStackEntityFactory>(Lifetime.Singleton).AsImplementedInterfaces();
            builder.RegisterComponentInNewPrefab(backgroundInputBlockerPrefab, Lifetime.Singleton).AsImplementedInterfaces();
        }
    }
}
