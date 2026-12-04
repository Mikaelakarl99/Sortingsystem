using System.Reflection;
using System.Runtime.CompilerServices;

namespace Förbjudet
{
    [TestClass]
    public sealed class PubliktFält
    {
        [TestMethod("Används inte")]
        public void NoPublicFields()
        {
            var assembly = Assembly.Load("Laboration");
            var publicFields = assembly
                .GetTypes()
                .Where(type => !type.IsDefined(typeof(CompilerGeneratedAttribute), false))
                .SelectMany(type => type.GetFields(
                    BindingFlags.Public |
                    BindingFlags.Instance |
                    BindingFlags.Static |
                    BindingFlags.DeclaredOnly))
                .Where(field => !field.IsSpecialName && !field.IsDefined(typeof(CompilerGeneratedAttribute), false))
                .ToArray();

            Assert.IsTrue(
                publicFields.Length == 0,
                "Publika fält är inte längre tillåtet. Använd properties!\n" +
                "Följande publika fält hittades:\n" +
                " - " +
                string.Join("\n - ", publicFields.Select(field => $"{field.DeclaringType?.Name}.{field.Name}"))
            );
        }
    }
}