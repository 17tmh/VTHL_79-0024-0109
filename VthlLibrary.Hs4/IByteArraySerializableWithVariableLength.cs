using System;
using System.Collections.Generic;
using System.Text;

namespace VthlLibrary.Hs4
{
    public interface IByteArraySerializableWithVariableLength : IByteArraySerializable
    {
        int VariableLength { get; }
    }
}
