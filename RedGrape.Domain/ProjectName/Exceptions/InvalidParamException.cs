namespace RedGrape.Domain.ProjectName.Exceptions
{
    public class InvalidParamException : DomainBaseExeption
    {
        public InvalidParamException() : base((int)DomainErrorCode.invalid_param)
        {
        }
    }

}
