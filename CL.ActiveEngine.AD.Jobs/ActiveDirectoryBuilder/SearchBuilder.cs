using System.DirectoryServices;

namespace CL.ActiveEngine.AD.Jobs.ActiveDirectoryBuilder
{
    public class SearchBuilder
    {
        public static DirectoryEntry FindUser(string adPath, string commanName)
        {
            using (DirectoryEntry entry = new DirectoryEntry(adPath))
            {
                using (DirectorySearcher searcher = new DirectorySearcher(entry))
                {
                    searcher.Filter = $"(&(objectCategory=person)(objectClass=user)(cn={commanName}))";
                    var result = searcher.FindOne();
                    if (result != null)
                        return result.GetDirectoryEntry();
                    return null;
                }
            }

        }
    }
}
