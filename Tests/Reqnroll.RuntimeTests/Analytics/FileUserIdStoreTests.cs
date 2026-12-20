using System;
using System.IO;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using FluentAssertions;
using Reqnroll.Analytics.UserId;
using Xunit;

namespace Reqnroll.RuntimeTests.Analytics
{
    public class FileUserIdStoreTests
    {
        [SkippableFact]
        public void Should_use_a_rooted_path_when_the_config_folder_does_not_exist_yet()
        {
            Skip.IfNot(RuntimeInformation.IsOSPlatform(OSPlatform.Linux));

            // Initialize the static UserIdFilePath with the real environment first,
            // so that other tests running in parallel cannot pick up the temporary XDG_CONFIG_HOME below.
            RuntimeHelpers.RunClassConstructor(typeof(FileUserIdStore).TypeHandle);

            var originalConfigHome = Environment.GetEnvironmentVariable("XDG_CONFIG_HOME");
            var configHome = Path.Combine(Path.GetTempPath(), "reqnroll-userid-" + Guid.NewGuid().ToString("N"));
            try
            {
                Environment.SetEnvironmentVariable("XDG_CONFIG_HOME", configHome);

                var userIdFilePath = FileUserIdStore.GetUserIdFilePath();

                userIdFilePath.Should().Be(Path.Combine(configHome, "Reqnroll", "userid"));
            }
            finally
            {
                Environment.SetEnvironmentVariable("XDG_CONFIG_HOME", originalConfigHome);
                if (Directory.Exists(configHome))
                {
                    Directory.Delete(configHome, true);
                }
            }
        }
    }
}
