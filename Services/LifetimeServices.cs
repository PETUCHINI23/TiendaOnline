namespace TiendaOnlineAPI.Services;
public class RequestTraceService { public string Id {get;} = Guid.NewGuid().ToString(); }
public class AppInfoService { public string Name => "TiendaOnlineAPI"; public DateTime StartedAt {get;} = DateTime.UtcNow; }
