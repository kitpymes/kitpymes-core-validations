using System;
using System.Threading.Tasks;
using Kitpymes.Core.Shared.Extensions;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Kitpymes.Core.Validations.Tests.Rules;

/// <summary>
/// Las expresiones de Email, Name y Subdomain están copiadas de Kitpymes.Core.Shared: dan lo mismo que Shared.
/// </summary>
[TestClass]
public class PatternsTests
{
    private static readonly string[] Samples =
    {
        "ana@kitpymes.com", "ana.b-c@dominio.es", "ana@dominio", "ana@dominio.comercial", "@dominio.com", "ana@@x.com",
        "José Ñúñez", "Ana1", "ana_b", "mi-sub.dominio_1", "sub dominio", "ÅøØ", "x", "a.b", "a@b.co.uk", "ñ@ñ.es",

        // Los casos de la regla del correo (los mismos en Shared y Entities).
        "ana+facturas@gmail.com",
        "ana@dominio.info",
        "ana@estudio.travel",
        "ana@tienda.online",
        "ana@empresa.com.ar",
        "ana@ayto.gob.es",
        "ana@uni.ac.uk",
        "ana@mail.empresa.com",
        "ana@a.b.c.empresa.es",
        "o'neil@empresa.ie",
        "ana_lopez-g@empresa.es",
        "ANA@EMPRESA.ES",
        "ana@xn--and-6ma2c.com",
        "1234@empresa.es",
        "a@b.co",
        "ana.lopez@empresa.es",
        "josé@empresa.es",
        "ana@ñandú.es",
        "a@b.c",
        "taro.@docomo.ne.jp",
        "ana@-empresa.com",
        "ana@empresa-.com",
        "ana",
        "a@b@c.com",
        "ana@empresa",
        "ana@.com",
        "ana@empresa.",
        "ana@empresa..com",
        ".ana@empresa.com",
        "ana..@empresa.com",
        "an..a@empresa.com",
        "@empresa.com",
        "ana lopez@empresa.com",
        " ana@empresa.com",
        "ana@empresa.com ",
        "<ana@empresa.com>",
        "Ana <ana@empresa.com>",
        "a,b@empresa.com",
        "\"ana\"@empresa.com",
        "ana@[1.2.3.4]",
        "ana;b@empresa.com",
        "ana@empresa.com\n",
        "ana@empresa.com\r\nBcc: otro@empresa.com",
        "ana\t@empresa.com",
        "ana\u0000@empresa.com",
        "ana@empresa.com\u00A0",
        "ana@empresa.com\u2028",
        "ana\u200B@empresa.com",
        "ana@\u202Emoc.asrepme",
        "\uFEFFana@empresa.com",
        "ana\u00AD@empresa.com",
        "ana\uD800@empresa.com",
    };

    // Desde la 4.0.0 se rechaza lo que sólo aceptaba la regla anterior: punto al principio de la parte local o dos
    // seguidos, salto de línea al final, más de 64 caracteres antes de la @ o más de 254 en total.
    [TestMethod]
    public async Task Email_Rejects_What_Only_The_Previous_Rule_Accepted()
    {
        var email = new TestValidator<Order>(v => v.For(x => x.Name).Email());
        var emails = new[]
        {
            ".ana@empresa.com",
            "ana..@empresa.com",
            "an..a@empresa.com",
            "ana@empresa.com\n",
            new string('a', 65) + "@empresa.es",
            new string('a', 64) + "@" + new string('b', 187) + ".co",
        };

        for (var i = 0; i < emails.Length; i++)
        {
            Assert.IsFalse((await email.ValidateAsync(new Order { Name = emails[i] })).IsSuccess, "Caso número " + i);
        }

        Assert.IsTrue((await email.ValidateAsync(new Order { Name = new string('a', 64) + "@" + new string('b', 186) + ".co" })).IsSuccess, "El más largo (64 y 254) no pasa.");
    }

    // La regla de formato del correo de Shared 3.0.0 es la regla simple de la 2.1.2, sin la anterior. Mientras los
    // tests usen Shared 2.1.2, se compara con esa regla simple (privada en la 2.1.2); con Shared 3.0.0, con
    // Regexp.ForEmail y ToIsEmail.
    private static readonly string SharedEmailRule = (string)typeof(Kitpymes.Core.Shared.Util.Regexp)
        .GetField("EmailRule", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static)!
        .GetRawConstantValue()!;

    private static bool SharedIsEmail(string value)
        => value.Length <= 254
            && value.IndexOf('@', StringComparison.Ordinal) <= 64
            && !value.EndsWith('\n')
            && System.Text.RegularExpressions.Regex.IsMatch(value, SharedEmailRule, System.Text.RegularExpressions.RegexOptions.CultureInvariant);

    // La regla del correo es la misma cadena que la de Shared (las muestras son la segunda red).
    [TestMethod]
    public void Email_Is_The_Same_Rule_As_Shared()
    {
        var field = typeof(Validator<>).Assembly.GetType("Kitpymes.Core.Validations.Internal.Patterns")!
            .GetField("Email", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static)!;

        Assert.AreEqual(SharedEmailRule, field.GetRawConstantValue());
    }

    [TestMethod]
    public async Task Same_Result_As_Shared()
    {
        var email = new TestValidator<Order>(v => v.For(x => x.Name).Email());
        var name = new TestValidator<Order>(v => v.For(x => x.Name).Name());
        var subdomain = new TestValidator<Order>(v => v.For(x => x.Name).Subdomain());

        foreach (var sample in Samples)
        {
            var order = new Order { Name = sample };

            Assert.AreEqual(sample.Length == 0 || SharedIsEmail(sample), (await email.ValidateAsync(order)).IsSuccess, "Email: " + sample);
            Assert.AreEqual(sample.ToIsName(), (await name.ValidateAsync(order)).IsSuccess, "Name: " + sample);
            Assert.AreEqual(sample.ToIsSubdomain(), (await subdomain.ValidateAsync(order)).IsSuccess, "Subdomain: " + sample);
        }
    }
}
