namespace MojiSafe_Converter.Services;

internal static class AtomicFileHelper
{
    public static void CommitTempFile(string tempPath, string destinationPath)
    {
        for (var attempt = 0; attempt < 3; attempt++)
        {
            try
            {
                File.Move(tempPath, destinationPath, overwrite: true);
                return;
            }
            catch (Exception ex) when (ex is UnauthorizedAccessException or IOException)
            {
                if (attempt < 2)
                {
                    Thread.Sleep(25 * (attempt + 1));
                }
            }
        }

        File.Copy(tempPath, destinationPath, overwrite: true);
        File.Delete(tempPath);
    }
}
