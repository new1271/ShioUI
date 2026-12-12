using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Threading;

using InlineMethod;

using RiceTea.Core.Helpers;

namespace ShioUI;

partial class UIElement
{
    private sealed record class OverrideState(bool OnLocationChanged, bool OnSizeChanged);

    private static readonly Lock _overrideStateTableLock = new();
    private static readonly ConditionalWeakTable<Type, OverrideState> _overrideStateTable = new();
    private static readonly MethodInfo
        _onLocationChangedMethodInfo = NullSafetyHelper.ThrowIfNull(GetMethodInfoForOverridableMethod(nameof(OnLocationChanged), null, typeof(void))),
        _onSizeChangedMethodInfo = NullSafetyHelper.ThrowIfNull(GetMethodInfoForOverridableMethod(nameof(OnSizeChanged), null, typeof(void)));

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static OverrideState QueryOverrideState(UIElement obj)
    {
        lock (_overrideStateTableLock)
        {
            ConditionalWeakTable<Type, OverrideState> table = _overrideStateTable;
            Type type = obj.GetType();
            if (table.TryGetValue(type, out OverrideState? state))
                return state;

            state = GenerateOverrideState(type);
            table.Add(type, state);
            return state;
        }
    }

    private static OverrideState GenerateOverrideState(Type type)
    {
        MethodInfo? onLocationChangedMethodInfo = GetMethodInfoForOverridableMethod(type, nameof(OnLocationChanged), null, typeof(void));
        MethodInfo? onSizeChangedMethodInfo = GetMethodInfoForOverridableMethod(type, nameof(OnSizeChanged), null, typeof(void));

        DebugHelper.ThrowIf(onLocationChangedMethodInfo is null);
        DebugHelper.ThrowIf(onSizeChangedMethodInfo is null);

        return new OverrideState(
            OnLocationChanged: !CheckMethodInfoEquality(onLocationChangedMethodInfo, _onLocationChangedMethodInfo),
            OnSizeChanged: !CheckMethodInfoEquality(onSizeChangedMethodInfo, _onSizeChangedMethodInfo)
            );

        static bool CheckMethodInfoEquality(MethodInfo a, MethodInfo b)
        {
            if (ReferenceEquals(a, b))
                return true;

            try
            {
                return a.MethodHandle == b.MethodHandle;
            }
            catch (Exception)
            {
                return false;
            }
        }
    }

    private static MethodInfo? GetMethodInfoForOverridableMethod(string methodName, Type[]? parameterTypes, Type returnType)
        => GetMethodInfoForOverridableMethod(typeof(UIElement), methodName, parameterTypes, returnType);

    private static MethodInfo? GetMethodInfoForOverridableMethod(Type type, string methodName, Type[]? parameterTypes, Type returnType)
        => ReflectionHelper.GetMethod(type, methodName, parameterTypes, returnType, BindingFlags.Instance | BindingFlags.NonPublic);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void OnLocationAndSizeChanged_Internal()
    {
        if (_isOnLocationChangedOverrrided)
            OnLocationAndSizeChanged_Overrided();
        else if (LocationChanged is not null)
            OnLocationAndSizeChanged_JustDispatch();
        else if (_isOnSizeChangedOverrrided)
            OnSizeChanged_Overrided();
        else if (SizeChanged is not null)
            OnSizeChanged_JustDispatch();
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private void OnLocationAndSizeChanged_Overrided()
    {
        using (EnterSyncScope())
        {
            OnLocationChanged();
            if (_isOnSizeChangedOverrrided)
                OnSizeChanged();
            else
                OnSizeChanged_Core();
        }
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private void OnLocationAndSizeChanged_JustDispatch()
    {
        using (EnterSyncScope())
        {
            OnLocationChanged_Core();
            if (_isOnSizeChangedOverrrided)
                OnSizeChanged();
            else
                OnSizeChanged_Core();
        }
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void OnLocationChanged_Internal()
    {
        if (_isOnLocationChangedOverrrided)
            OnLocationChanged_Overrided();
        else if (LocationChanged is not null)
            OnLocationChanged_JustDispatch();
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private void OnLocationChanged_Overrided()
    {
        using (EnterSyncScope())
            OnLocationChanged();
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private void OnLocationChanged_JustDispatch()
    {
        using (EnterSyncScope())
            OnLocationChanged_Core();
    }
    private void OnSizeChanged_Internal()
    {
        if (_isOnSizeChangedOverrrided)
            OnSizeChanged_Overrided();
        else if (SizeChanged is not null)
            OnSizeChanged_JustDispatch();
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private void OnSizeChanged_Overrided()
    {
        using (EnterSyncScope())
            OnSizeChanged();
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private void OnSizeChanged_JustDispatch()
    {
        using (EnterSyncScope())
            OnSizeChanged_Core();
    }
}
