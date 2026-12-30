using UnityEngine;

namespace YourProduct.Core
{
    [CreateAssetMenu(fileName = "RootLifetimeScopeData", menuName = "YourProduct/RootLifetimeScopeSettings")]
    public class RootLifetimeScopeSettings : ScriptableObject
    {
        [SerializeField] ProductLifetimeScope productLifetimeScopePrefab;

        public ProductLifetimeScope ProductLifetimeScopePrefab => productLifetimeScopePrefab;
    }
}
