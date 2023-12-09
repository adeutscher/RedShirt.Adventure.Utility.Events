using System.IO;

namespace RedShirt.Adventure.Utility.Events.UnitTests.Tests;

/// <summary>
///     Test external files that Lambda deployment will depend on.
/// </summary>
public class EnvironmentTests
{
    private const string PathEnvironment = "environment";

    /// <summary>
    ///     Central method for loading and verifying a YAML file.
    /// </summary>
    private static void CheckYamlFile(string filePath)
    {
        var fullPath = Path.Combine(PathEnvironment, filePath);
        Assert.True(File.Exists(fullPath), $"YAML not found: {fullPath}");

        /*
         * TODO: At some point, we would like to implement a basic syntax checker here.
         *          Initial tries with DotNetYaml package didn't work.
         *          For the moment we can at least confirm that the file exists...
         */
    }

    [Fact]
    public void Test_YamlFiles()
    {
        CheckYamlFile("pipeline-build.yaml");
        CheckYamlFile("pipeline-prerelease.yaml");
        CheckYamlFile("pipeline-release.yaml");
        CheckYamlFile("version.yaml");
        CheckYamlFile("cicd-templates/build-template.yaml");
    }
}