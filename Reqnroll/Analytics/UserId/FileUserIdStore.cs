using System;
using System.IO;

namespace Reqnroll.Analytics.UserId
{
    public class FileUserIdStore : IUserUniqueIdStore
    {
        public static readonly string UserIdFilePath = GetUserIdFilePath();

        private readonly Lazy<string> _lazyUniqueUserId;
        private readonly IFileService _fileService;
        private readonly IDirectoryService _directoryService;

        public FileUserIdStore(IFileService fileService, IDirectoryService directoryService)
        {
            _fileService = fileService;
            _directoryService = directoryService;
            _lazyUniqueUserId = new Lazy<string>(FetchAndPersistUserId);
        }

        internal static string GetUserIdFilePath()
        {
            // On Linux the ApplicationData folder ($XDG_CONFIG_HOME or ~/.config) is returned as an empty string
            // if it does not exist yet, and the path would become relative to the current directory.
            var appDataFolder = Environment.GetFolderPath(
                Environment.SpecialFolder.ApplicationData,
                Environment.SpecialFolderOption.Create);
            return Path.Combine(appDataFolder, "Reqnroll", "userid");
        }

        public string GetUserId()
        {
            return _lazyUniqueUserId.Value;
        }

        private string FetchAndPersistUserId()
        {
            if (_fileService.Exists(UserIdFilePath))
            {
                var userIdStringFromFile = _fileService.ReadAllText(UserIdFilePath);
                if (IsValidGuid(userIdStringFromFile))
                {
                    return userIdStringFromFile;
                }
            }

            return GenerateAndPersistUserId();
        }

        private void PersistUserId(string userId)
        {
            var directoryName = Path.GetDirectoryName(UserIdFilePath);
            if (!_directoryService.Exists(directoryName))
            {
                _directoryService.CreateDirectory(directoryName);
            }

            _fileService.WriteAllText(UserIdFilePath, userId);
        }

        private bool IsValidGuid(string guid)
        {
            return Guid.TryParse(guid, out _);
        }

        private string GenerateAndPersistUserId()
        {
            var newUserId = Guid.NewGuid().ToString();

            PersistUserId(newUserId);

            return newUserId;
        }
    }
}
