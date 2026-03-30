namespace Stacker.Core.Exceptions;

public class ProjectAlreadyStartedException : Exception
{
    public ProjectAlreadyStartedException() : base("Projeto já foi iniciado") { }
}