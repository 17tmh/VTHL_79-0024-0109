using System;
using System.Collections.Generic;
using System.Text;

namespace VthlLibrary.Hs4
{
    public interface IByteArraySerializableWithFixedLength : IByteArraySerializable
    {
        int FixedLength { get; }
    }
}
