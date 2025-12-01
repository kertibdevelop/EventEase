class SessionData
{
    private static SessionData currentSession=null;
    

    public static SessionData getCurrent(Microsoft.JSInterop.IJSRuntime jsRuntime)
    {
        if (currentSession == null)
        {
            currentSession = new SessionData();
        }
        return currentSession;
    }

    public Guid? id=null;
    public int eventCounter=0;
    
    private SessionData()
    {
        // Private constructor to prevent external instantiation
        id = Guid.NewGuid();
    }


}