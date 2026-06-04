namespace LuisIllescasSem5.Utils
{
    public static class FileAccesHelper
    {
        public static string GetLocalFilePath(string filename)
        {
            return Path.Combine(FileSystem.AppDataDirectory, filename);
        }
    }
}