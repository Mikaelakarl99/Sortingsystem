using System.Globalization;
using System.Reflection;

namespace Tester
{
    internal static class Runner
    {
        private static readonly Func<string[], int> invokeMain = ResolveMain();
        private static readonly CultureInfo culture = new("sv-SE");

        static readonly object locker = new();
        const string settingsPath = "Inställningar.xml";

        public static int InvokeMain(params string[] args) => invokeMain(args);

        public static int Run(string? settings, int seconds = 0)
        {
            lock (locker)
            {
                if (File.Exists(settingsPath)) File.Delete(settingsPath);
                if (settings != null) File.WriteAllText(settingsPath, settings);

                var originalCultureInfo = CultureInfo.DefaultThreadCurrentCulture;
                var originalUICultureInfo = CultureInfo.DefaultThreadCurrentUICulture;

                CultureInfo.DefaultThreadCurrentCulture = culture;
                CultureInfo.DefaultThreadCurrentUICulture = culture;
                try
                {
                    if (seconds <= 0)
                    {
                        return invokeMain([]);
                    }
                    else
                    {
                        int code = 0;
                        var task = Task.Run(() => code = invokeMain([]));
                        _ = task.Wait(seconds * 1000);
                        return code;
                    }
                }
                catch (Exception e)
                {
                    Assert.Fail("\nProgrammet kraschade med följande fel:\n" + e);
                    return 1;
                }
                finally
                {
                    CultureInfo.DefaultThreadCurrentCulture = originalCultureInfo;
                    CultureInfo.DefaultThreadCurrentUICulture = originalUICultureInfo;
                }
            }
        }


        private static Func<string[], int> ResolveMain()
        {
            var assembly = Assembly.Load("Laboration");
            var entryPoint = assembly.EntryPoint ?? throw new Exception("\nDet gick inte att hitta någon programkod att köra i laborationen");
            if (entryPoint.ReturnType != typeof(void) && entryPoint.ReturnType != typeof(int))
            {
                Assert.Fail($"\n{entryPoint.ReturnType.FullName} är inte en giltig returtyp för programmet");
            }

            if (entryPoint.GetParameters().Length == 0)
            {
                if (entryPoint.ReturnType == typeof(void))
                {
                    return _ =>
                    {
                        entryPoint.Invoke(null, null);
                        return 0;
                    };
                }
                else
                {
                    return _ =>
                    {
                        return (int)entryPoint.Invoke(null, null)!;
                    };
                }
            }
            else if (entryPoint.GetParameters().Length == 1)
            {
                var args = entryPoint.GetParameters()[0];
                if (args.ParameterType != typeof(string[]))
                {
                    throw new Exception("\nMain()-metoden får bara ta emot string[] args");
                }
                if (entryPoint.ReturnType == typeof(void))
                {
                    return testArgs =>
                    {
                        entryPoint.Invoke(null, [testArgs]);
                        return 0;
                    };
                }
                else
                {
                    return testArgs =>
                    {
                        return (int)entryPoint.Invoke(null, [testArgs])!;
                    };
                }
            }
            else
            {
                throw new Exception("\nMain()-metoden får bara ta emot string[] args");
            }
        }
    }
}
