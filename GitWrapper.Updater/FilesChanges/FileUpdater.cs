namespace Chris82111.GitManager.GitWrapper.Updater.FilesChanges
{
    internal class FileUpdater
    {
        private FileInfo _file;

        public string[] Lines;

        public FileUpdater(string file)
        {
            _file = new FileInfo(file);

            if (false == _file.Exists)
            {
                throw new Exception($"File '{_file.FullName}' does not exist.");
            }

            Lines = File.ReadAllLines(_file.FullName);
        }

        public void Save(bool dryRun = false)
        {
            if (false == dryRun)
            {
                File.WriteAllLines(_file.FullName, Lines);
            }
        }
    }
}
