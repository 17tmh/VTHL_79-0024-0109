namespace VthlLibrary.Hs4
{
    public interface IByteArraySerializableWithVariableLength : IByteArraySerializable
    {
        int VariableLength { get; }
    }
}
