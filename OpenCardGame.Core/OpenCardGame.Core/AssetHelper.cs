using System;
using System.IO;
using System.Reflection;

namespace OpenCardGame.Core;

public static class AssetHelper
{
    // Pobiera strumień z osadzonym plikiem graficznym
    public static Stream? GetAssetStream(string relativePath)
    {
        var assembly = Assembly.GetExecutingAssembly();

        // W .NET zasoby osadzone mają nazwę: NazwaProjektu.Ścieżka.Z.Kropkami
        // Np. OpenCardGame.Core.Assets.Factions.Red.png
        string resourceName = $"OpenCardGame.Core.{relativePath.Replace('/', '.').Replace('\\', '.')}";

        return assembly.GetManifestResourceStream(resourceName);
    }
}