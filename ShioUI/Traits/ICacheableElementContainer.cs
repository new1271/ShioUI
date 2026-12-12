using ShioUI.Caching;

namespace ShioUI.Traits;

public interface ICacheableElementContainer : IElementContainer
{
    CacheStore<UIElement?>.Scope EnterActiveElementsCacheScope();

    CacheStore<UIElement?>.Scope EnterAllElementsCacheScope();
}