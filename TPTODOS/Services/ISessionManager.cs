namespace TPTODOS.Manager
{
    public interface ISessionManager
    {
        public void Add(string key, Object List, HttpContext context);
        public T Get<T>(string key, HttpContext context);
    }
}
