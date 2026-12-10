// -----------------------------------------------------------------------
// <copyright file="Patterns.cs" company="Kitpymes">
// Copyright (c) Kitpymes. All rights reserved.
// Licensed under the MIT license. See LICENSE file in the project docs folder for full license information.
// </copyright>
// -----------------------------------------------------------------------

namespace Kitpymes.Core.Validations.Internal;

using System;
using System.Text.RegularExpressions;

/// <summary>
/// Expresiones regulares copiadas de Kitpymes.Core.Shared (<c>Regexp</c>; la del email, de la 2.1.2), para no depender de Shared.
/// Los tests comparan con el original.
/// </summary>
internal static class Patterns
{
    /// <summary>
    /// Regla del email, la misma cadena que <c>Regexp.ForEmail</c> de Kitpymes.Core.Shared 2.1.2 (los tests lo
    /// comparan): la anterior (hasta la 4.0.0, para no rechazar correos ya aceptados) o la simple de formato.
    /// </summary>
    internal const string Email = "(?:" + EmailLegacy + ")|(?:" + EmailRule + ")";

    internal const string Name = @"^[a-zA-Z áàäâãÁÀÄÂÃÅéèëêÉÈËÊíìïîÍÌÏÎóòöôõøÓÒÖÔÕúùüûÚÙÜÛçÇħñÑ]*$";

    internal const string Subdomain = @"^[-._a-zA-Z0-9]*$";

    /// <summary>
    /// Regla simple de formato del email (ver <c>Regexp</c> de Shared).
    /// </summary>
    internal const string EmailRule = "^" + EmailPart + @"(?:\." + EmailPart + @")*\.?@" + EmailPart + @"(?:\." + EmailPart + @")+$";

    /// <summary>
    /// Regla del email anterior, tal cual. Se quita en la 4.0.0.
    /// </summary>
    internal const string EmailLegacy = @"^([\w\.\-]+)@([\w\-]+)((\.(\w){2,3})+)$";

    /// <summary>
    /// Un trozo de un email (ver <c>Regexp</c> de Shared).
    /// </summary>
    internal const string EmailPart = @"[^\s\x85\uFEFF\x00-\x1F\x7F-\x9F\u00AD\u0600-\u0605\u061C\u06DD\u070F\u0890\u0891\u08E2\u180E\u200B-\u200F\u202A-\u202E\u2060-\u2064\u2066-\u206F\uFFF9-\uFFFB\uD800-\uDFFF\uE000-\uF8FF@""\(\),:;<>\[\]\\.]+";

    internal static readonly TimeSpan Timeout = TimeSpan.FromSeconds(1);

    /// <summary>
    /// Compila la expresión al configurar la regla: un patrón no válido lanza <see cref="ArgumentException"/> ahí y
    /// no al validar.
    /// </summary>
    /// <param name="pattern">Expresión regular.</param>
    /// <returns>La expresión compilada, con un tiempo máximo de un segundo.</returns>
    internal static Regex Create(string pattern) => new (pattern, RegexOptions.CultureInvariant, Timeout);
}
