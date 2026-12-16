
namespace DO;

[Serializable]
public class DalExistsIdExceptions:Exception
{
    public DalExistsIdExceptions(string message) : base(message) { }
    public DalExistsIdExceptions(string message,Exception innerException) : base(message, innerException) { }
}

[Serializable]
public class DalNotExistsExceptions : Exception
{
    public DalNotExistsExceptions(string message) : base(message) { }
    public DalNotExistsExceptions(string message, Exception innerException) : base(message, innerException) { }
}
[Serializable]
public class DalDeletionImpossibleException : Exception
{
    public DalDeletionImpossibleException(string message) : base(message) { }
    public DalDeletionImpossibleException(string message, Exception innerException)
        : base(message, innerException) { }
}
