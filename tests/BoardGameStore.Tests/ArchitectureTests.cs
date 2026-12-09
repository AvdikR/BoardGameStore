using System.Reflection;
using System.Xml.Linq;
using BoardGameStore.Domain.ValueObjects;

namespace BoardGameStore.Tests;

[TestClass]
public sealed class ArchitectureTests
{
    [TestMethod]
    public void DomainAndApplicationDoNotReferenceForbiddenFrameworks()
    {
        var domainAssembly = typeof(Price).Assembly;
        var applicationAssembly = typeof(BoardGameStore.Application.Common.ApplicationResult<>).Assembly;

        AssertForbiddenReferences(domainAssembly, "EntityFrameworkCore", "Microsoft.AspNetCore");
        AssertForbiddenReferences(applicationAssembly, "EntityFrameworkCore", "Microsoft.AspNetCore", "BoardGameStore.Infrastructure", "BoardGameStore.API");
    }

    [TestMethod]
    public void ProjectDependencyDirectionMatchesArchitecture()
    {
        var root = FindRepositoryRoot();
        AssertProjectReferences(root, "BoardGameStore.Application", "BoardGameStore.Domain");
        AssertProjectReferences(root, "BoardGameStore.Infrastructure", "BoardGameStore.Application", "BoardGameStore.Domain");
        AssertProjectReferences(root, "BoardGameStore.API", "BoardGameStore.Application", "BoardGameStore.Infrastructure");

        var domainProject = XDocument.Load(Path.Combine(root, "BoardGameStore.Domain", "BoardGameStore.Domain.csproj"));
        Assert.IsFalse(domainProject.Descendants("ProjectReference").Any(), "Domain must not reference other projects.");
    }

    [TestMethod]
    public void ControllersDependOnUseCasesRatherThanDbContextOrRepositories()
    {
        var root = FindRepositoryRoot();
        var controllers = Directory.GetFiles(Path.Combine(root, "BoardGameStore.API", "Controllers"), "*Controller.cs");
        Assert.IsTrue(controllers.Length > 0);

        foreach (var file in controllers)
        {
            var source = File.ReadAllText(file);
            Assert.IsFalse(source.Contains("DbContext", StringComparison.Ordinal), file);
            Assert.IsFalse(source.Contains("IProductRepository", StringComparison.Ordinal), file);
            Assert.IsFalse(source.Contains("ICategoryRepository", StringComparison.Ordinal), file);
            Assert.IsFalse(source.Contains("ICartRepository", StringComparison.Ordinal), file);
            Assert.IsFalse(source.Contains("IOrderRepository", StringComparison.Ordinal), file);
        }
    }

    [TestMethod]
    public void DomainAndApplicationSourceDoNotUseFrameworkNamespaces()
    {
        var root = FindRepositoryRoot();
        foreach (var directoryName in new[] { "BoardGameStore.Domain", "BoardGameStore.Application" })
        {
            foreach (var file in Directory.GetFiles(Path.Combine(root, directoryName), "*.cs", SearchOption.AllDirectories)
                         .Where(file => file.Contains("\\obj\\") == false))
            {
                var source = File.ReadAllText(file);
                Assert.IsFalse(source.Contains("Microsoft.EntityFrameworkCore", StringComparison.Ordinal), file);
                Assert.IsFalse(source.Contains("Microsoft.AspNetCore", StringComparison.Ordinal), file);
            }
        }
    }

    private static void AssertForbiddenReferences(Assembly assembly, params string[] forbiddenPrefixes)
    {
        var references = assembly.GetReferencedAssemblies().Select(reference => reference.Name ?? string.Empty);
        foreach (var reference in references)
        {
            Assert.IsFalse(forbiddenPrefixes.Any(prefix => reference.StartsWith(prefix, StringComparison.OrdinalIgnoreCase)),
                $"{assembly.GetName().Name} references {reference}.");
        }
    }

    private static void AssertProjectReferences(string root, string projectName, params string[] expectedReferences)
    {
        var path = Path.Combine(root, projectName, $"{projectName}.csproj");
        var document = XDocument.Load(path);
        var references = document.Descendants("ProjectReference")
            .Select(element => Path.GetFileNameWithoutExtension((string?)element.Attribute("Include")))
            .ToHashSet(StringComparer.OrdinalIgnoreCase);

        foreach (var expected in expectedReferences)
        {
            Assert.IsTrue(references.Contains(expected), $"{projectName} must reference {expected}.");
        }
    }

    private static string FindRepositoryRoot()
    {
        var directory = new DirectoryInfo(AppContext.BaseDirectory);
        while (directory is not null)
        {
            if (File.Exists(Path.Combine(directory.FullName, "BoardGameStore.sln")))
            {
                return directory.FullName;
            }

            directory = directory.Parent;
        }

        Assert.Fail("Could not locate the BoardGameStore solution root.");
        return string.Empty;
    }
}
