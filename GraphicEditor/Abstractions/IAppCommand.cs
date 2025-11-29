namespace GraphicEditor.Abstractions
{
    public interface IAppCommand
    {
        void Execute();
        void UnExecute();
    }
}