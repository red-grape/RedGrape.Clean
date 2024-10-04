namespace RedGrape.Domain.ProjectName.Exceptions
{
    public class LogErrorData : ResponseErrorData
    {
        public required Exception Exception { get; set;}
    }
}
