using NUnit.Framework;
using System;
using System.Linq;
using System.Reflection;
using System.Runtime.Versioning;
using VconClient.Presenters;

namespace VconClient.NUnitTests
{
    public class UnitTests
    {
        Assembly _assemblyUnderTest;

        [SetUp]
        public void Setup()
        {
            Console.WriteLine("=== Setup ===");

            _assemblyUnderTest = typeof(MainPresenter).Assembly;
        }

        [Test]
        public void VersionTest()
        {
            var targetFramework = _assemblyUnderTest.GetCustomAttributes(typeof(TargetFrameworkAttribute), false).SingleOrDefault();
            string assemblyInformationalVersion = _assemblyUnderTest.GetCustomAttribute<AssemblyInformationalVersionAttribute>().InformationalVersion;
            string assemblyFileVersion = _assemblyUnderTest.GetCustomAttribute<AssemblyFileVersionAttribute>().Version;
            string assemblyVersion = _assemblyUnderTest.GetName().Version.ToString();

            Console.WriteLine($"Assembly Full Name: {_assemblyUnderTest.FullName}");
            Console.WriteLine($"Assembly Target Framework: {((TargetFrameworkAttribute)targetFramework).FrameworkName}");
            Console.WriteLine($"Assembly Informational Version = NuGet Packet Version: {assemblyInformationalVersion}");
            Console.WriteLine($"Assembly File Version: {assemblyFileVersion}");
            Console.WriteLine($"Assembly Version: {assemblyVersion}");

            Assert.AreEqual($"{assemblyInformationalVersion}.0", assemblyFileVersion, "InformationalVersion and FileVersion are not equal.");
            Assert.AreEqual(assemblyFileVersion, assemblyVersion, "FileVersion and AssemblyVersion are not equal.");
        }

        [TearDown]
        public void TearDown()
        {
            Console.WriteLine("=== TearDown ===");
        }
    }
}