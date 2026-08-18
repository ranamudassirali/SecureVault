using SecureVault.Models;

namespace SecureVault.Services
{
    // Static in-memory store — tumhara tried and tested pattern!
    public static class DocumentStore
    {
        private static List<Document> _documents = new();
        private static int _nextId = 1;

        public static List<Document> GetAll() => _documents;

        public static Document? GetById(int id) =>
            _documents.FirstOrDefault(d => d.Id == id);

        public static void Add(Document doc) => _documents.Add(doc);

        public static int NextId() => _nextId++;

        public static void Delete(int id)
        {
            var doc = GetById(id);
            if (doc != null) _documents.Remove(doc);
        }
    }
}