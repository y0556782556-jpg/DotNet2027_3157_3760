namespace BO;
[Serializable]
public class BlExistsIdExceptions : Exception
{
    public BlExistsIdExceptions(string message) : base(message) { }
    public BlExistsIdExceptions(string message, Exception innerException) : base(message, innerException) { }
}
[Serializable]
public class BlNotExistsExceptions : Exception
{
    public BlNotExistsExceptions(string message) : base(message) { }
    public BlNotExistsExceptions(string message, Exception innerException) : base(message, innerException) { }
}

[Serializable]
public class BlDeletionImpossibleException : Exception
{
    public BlDeletionImpossibleException(string message) : base(message) { }
    public BlDeletionImpossibleException(string message, Exception innerException)
        : base(message, innerException) { }
}

[Serializable]
public class BlInvalidDataException : Exception
{
    public BlInvalidDataException(string message) : base(message) { }
    public BlInvalidDataException(string message, Exception innerException)
        : base(message, innerException) { }
}


