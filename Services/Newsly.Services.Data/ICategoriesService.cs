namespace Newsly.Services.Data
{
    using System.Collections.Generic;

    public interface ICategoriesService
    {
        int GetCount();

        IEnumerable<KeyValuePair<string, string>> GetAllAsKeyValuePairs();
    }
}
