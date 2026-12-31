// -----------------------------------------------------------------------
// <copyright file="HaveFlag.cs" company="TedToolkit">
// Copyright (c) TedToolkit. All rights reserved.
// Licensed under the MIT license. See LICENSE file in the project root for full license information.
// </copyright>
// -----------------------------------------------------------------------

namespace TedToolkit.Assertions;

/// <summary>
/// Asserts that the enum subject has the specified flag set.
/// </summary>
/// <param name="flag">The flag that must be present.</param>
/// <typeparam name="TEnum">The enum type.</typeparam>
internal readonly struct HaveFlag<TEnum>(TEnum flag) : IAssertionItem<TEnum>
    where TEnum : Enum
{
    /// <inheritdoc/>
    public bool IsPassed(TEnum subject)
    {
        return subject.HasFlag(flag);
    }

    /// <inheritdoc/>
    public string GenerateMessage(scoped in ObjectAssertion<TEnum> assertion)
    {
        return assertion.GetAssertionItemMessage(Localization.ExpectedStatements.HaveFlag(
            AssertionHelpers.GetObjectString(flag)));
    }
}