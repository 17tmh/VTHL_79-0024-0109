using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.Versioning;
using VthlLibrary.Vcon.Messages.Response;

namespace VthlLibrary.Vcon.NUnitTests
{
    public class AssemblyTest
    {
        Assembly _assemblyUnderTest;

        [SetUp]
        public void Setup()
        {
            Console.WriteLine("=== Setup ===");

            _assemblyUnderTest = typeof(ControlAndStatusResponse).Assembly;
        }

        [Test]
        public void VersionTest()
        {
            Assembly _assemblyUnderTest = typeof(ControlAndStatusResponse).Assembly;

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
    }
}
