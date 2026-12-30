using UnityEngine;
using VContainer;
using VContainer.Unity;

namespace YourProduct.View.Scene.MainScene.First
{
    public class FirstLifetimeScope : LifetimeScope
    {
        [SerializeField] FirstScene firstScene;
        [SerializeField] FirstView firstView;

        protected override void Configure(IContainerBuilder builder)
        {
            builder.RegisterComponent(firstScene);
            builder.Register<FirstPresenter>(Lifetime.Singleton).AsImplementedInterfaces();
            builder.RegisterComponent(firstView).AsImplementedInterfaces();
        }
    }
}
