using Fundoo_BusinessLogicLayer.Interfaces;
using Fundoo_DataAccessLayer.Interfaces;
using Fundoo_ModelLayer.Entity;
using Microsoft.Extensions.Caching.Distributed;
using System.Text.Json;

namespace Fundoo_BusinessLogicLayer.Services
{
    public class NoteService : INoteService
    {
        private readonly INoteRepository _repo;
        private readonly IDistributedCache _cache;

        public NoteService(INoteRepository repo, IDistributedCache cache)
        {
            _repo = repo;
            _cache = cache;
        }

        public Note Create(Note note)
        {
            var created = _repo.CreateNote(note);

            //  Clear cache after write
            _cache.Remove($"notes_{note.UserId}");

            return created;
        }

        //  REDIS CACHED METHOD
        public IEnumerable<Note> GetAll(Guid userId)
        {
            string cacheKey = $"notes_{userId}";

            var cachedNotes = _cache.GetString(cacheKey);

            if (cachedNotes != null)
            {
                //  Return from Redis
                return JsonSerializer.Deserialize<IEnumerable<Note>>(cachedNotes);
            }

            //  Fetch from DB
            var notes = _repo.GetAllNotes(userId);

            //  Store in Redis
            var options = new DistributedCacheEntryOptions
            {
                AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(10)
            };

            _cache.SetString(
                cacheKey,
                JsonSerializer.Serialize(notes),
                options
            );

            if (cachedNotes != null)
            {
                Console.WriteLine(" DATA FROM REDIS CACHE");
                return JsonSerializer.Deserialize<IEnumerable<Note>>(cachedNotes);
            }

            Console.WriteLine(" DATA FROM DATABASE");



            return notes;
        }

        public Note Update(Note note)
        {
            var updated = _repo.UpdateNote(note);

            if (updated != null)
            {
                //  Clear cache
                _cache.Remove($"notes_{note.UserId}");
            }

            return updated;
        }

        public bool Delete(Guid noteId, Guid userId)
        {
            bool deleted = _repo.DeleteNote(noteId, userId);

            if (deleted)
            {
                //  Clear cache
                _cache.Remove($"notes_{userId}");
            }

            return deleted;
        }

        public bool PermanentDelete(Guid noteId, Guid userId)
        {
            bool deleted = _repo.PermanentDelete(noteId, userId);

            if (deleted)
            {
                //  Clear cache
                _cache.Remove($"notes_{userId}");
            }

            return deleted;
        }
    }
}
