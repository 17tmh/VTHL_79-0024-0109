namespace VthlLibrary.Hs4
{
    public interface IByteArraySerializableWithFixedLength : IByteArraySerializable
    {
        int FixedLength { get; }
    }
}
