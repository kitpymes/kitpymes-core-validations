using System.Linq;
using System.Reflection;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Kitpymes.Core.Validations.Tests.Rules;

/// <summary>
/// Los códigos de error van en inglés (Sebastián, 05/12): "Validations." más el nombre de su constante.
/// </summary>
[TestClass]
public class ErrorCodesTests
{
    [TestMethod]
    public void Cada_Codigo_Es_Validations_Mas_El_Nombre_De_Su_Constante()
    {
        var constantes = typeof(ValidationErrorCodes)
            .GetFields(BindingFlags.Public | BindingFlags.Static)
            .Where(x => x.IsLiteral && x.FieldType == typeof(string))
            .ToList();

        Assert.IsTrue(constantes.Count >= 18, "No encuentra las constantes.");

        var malos = constantes
            .Where(x => (string?)x.GetRawConstantValue() != $"Validations.{x.Name}")
            .Select(x => $"{x.Name} = {x.GetRawConstantValue()}")
            .ToList();

        Assert.AreEqual(0, malos.Count, $"Códigos que no son Validations.<Constante>: {string.Join(", ", malos)}");
    }
}
